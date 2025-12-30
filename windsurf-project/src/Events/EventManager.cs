using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace TechnicalMod.Events
{
    /// <summary>
    /// Менеджер событий для мода
    /// </summary>
    public class EventManager
    {
        private readonly ConcurrentDictionary<Type, List<Delegate>> _eventHandlers;
        private readonly ILogger<EventManager> _logger;

        public EventManager(ILogger<EventManager> logger = null)
        {
            _eventHandlers = new ConcurrentDictionary<Type, List<Delegate>>();
            _logger = logger;
        }

        /// <summary>
        /// Подписаться на событие
        /// </summary>
        public void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            var eventType = typeof(T);
            var handlers = _eventHandlers.GetOrAdd(eventType, _ => new List<Delegate>());
            
            lock (handlers)
            {
                handlers.Add(handler);
            }

            _logger?.LogDebug("Подписан на событие {EventType}", eventType.Name);
        }

        /// <summary>
        /// Отписаться от события
        /// </summary>
        public void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            var eventType = typeof(T);
            if (_eventHandlers.TryGetValue(eventType, out var handlers))
            {
                lock (handlers)
                {
                    handlers.Remove(handler);
                    if (handlers.Count == 0)
                    {
                        _eventHandlers.TryRemove(eventType, out _);
                    }
                }
            }

            _logger?.LogDebug("Отписан от события {EventType}", eventType.Name);
        }

        /// <summary>
        /// Публикация события
        /// </summary>
        public void Publish<T>(T eventData) where T : IEvent
        {
            var eventType = typeof(T);
            if (!_eventHandlers.TryGetValue(eventType, out var handlers))
                return;

            List<Delegate> handlersToExecute;
            lock (handlers)
            {
                handlersToExecute = handlers.ToList();
            }

            foreach (var handler in handlersToExecute)
            {
                try
                {
                    ((Action<T>)handler)(eventData);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Ошибка при обработке события {EventType}", eventType.Name);
                }
            }

            _logger?.LogDebug("Событие {EventType} опубликовано для {HandlerCount} обработчиков", 
                eventType.Name, handlersToExecute.Count);
        }

        /// <summary>
        /// Публикация события асинхронно
        /// </summary>
        public async void PublishAsync<T>(T eventData) where T : IEvent
        {
            await System.Threading.Tasks.Task.Run(() => Publish(eventData));
        }

        /// <summary>
        /// Регистрация всех событий из объекта
        /// </summary>
        public void RegisterEventsFromObject(object target)
        {
            var methods = target.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            
            foreach (var method in methods)
            {
                var parameters = method.GetParameters();
                if (parameters.Length == 1 && typeof(IEvent).IsAssignableFrom(parameters[0].ParameterType))
                {
                    var eventType = parameters[0].ParameterType;
                    var delegateType = typeof(Action<>).MakeGenericType(eventType);
                    var handler = Delegate.CreateDelegate(delegateType, target, method);
                    
                    var handlers = _eventHandlers.GetOrAdd(eventType, _ => new List<Delegate>());
                    lock (handlers)
                    {
                        handlers.Add(handler);
                    }

                    _logger?.LogDebug("Зарегистрирован обработчик события {EventType} из метода {MethodName}", 
                        eventType.Name, method.Name);
                }
            }
        }

        /// <summary>
        /// Получить количество подписчиков на событие
        /// </summary>
        public int GetSubscriberCount<T>() where T : IEvent
        {
            var eventType = typeof(T);
            if (_eventHandlers.TryGetValue(eventType, out var handlers))
            {
                lock (handlers)
                {
                    return handlers.Count;
                }
            }
            return 0;
        }

        /// <summary>
        /// Очистка всех подписчиков
        /// </summary>
        public void Clear()
        {
            _eventHandlers.Clear();
            _logger?.LogDebug("Все подписчики событий очищены");
        }
    }

    /// <summary>
    /// Базовый интерфейс для всех событий
    /// </summary>
    public interface IEvent
    {
        DateTime Timestamp { get; }
        bool IsCancelled { get; set; }
    }

    /// <summary>
    /// Базовый класс для событий
    /// </summary>
    public abstract class EventBase : IEvent
    {
        public DateTime Timestamp { get; } = DateTime.UtcNow;
        public bool IsCancelled { get; set; }
    }

    /// <summary>
    /// Атрибут для отменяемых событий
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class CancelableEventAttribute : Attribute
    {
    }
}
