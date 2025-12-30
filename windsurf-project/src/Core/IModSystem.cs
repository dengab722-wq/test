using System;
using Hytale.Modding.API;
using Microsoft.Extensions.DependencyInjection;

namespace TechnicalMod.Core
{
    /// <summary>
    /// Базовый интерфейс для всех систем мода
    /// </summary>
    public interface IModSystem : IDisposable
    {
        /// <summary>
        /// Имя системы
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Версия системы
        /// </summary>
        string Version { get; }

        /// <summary>
        /// Инициализация системы
        /// </summary>
        void Initialize(IModContext context, IServiceProvider serviceProvider);

        /// <summary>
        /// Обновление системы (вызывается каждый тик)
        /// </summary>
        void Update(float deltaTime);

        /// <summary>
        /// Проверка, инициализирована ли система
        /// </summary>
        bool IsInitialized { get; }
    }

    /// <summary>
    /// Базовый абстрактный класс для систем
    /// </summary>
    public abstract class ModSystemBase : IModSystem
    {
        protected IModContext _context;
        protected IServiceProvider _serviceProvider;
        protected bool _isInitialized;
        protected bool _disposed;

        public abstract string Name { get; }
        public virtual string Version => "1.0.0";
        public bool IsInitialized => _isInitialized;

        public virtual void Initialize(IModContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            _isInitialized = true;
            OnInitialize();
        }

        public virtual void Update(float deltaTime)
        {
            if (!_isInitialized || _disposed)
                return;

            OnUpdate(deltaTime);
        }

        protected virtual void OnInitialize() { }
        protected virtual void OnUpdate(float deltaTime) { }

        public virtual void Dispose()
        {
            if (_disposed)
                return;

            OnDispose();
            _disposed = true;
            _isInitialized = false;
        }

        protected virtual void OnDispose() { }
    }
}
