using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hytale.Modding.API;
using TechnicalMod.Core;
using TechnicalMod.Systems;
using TechnicalMod.Configuration;
using TechnicalMod.Events;

namespace TechnicalMod
{
    /// <summary>
    /// Главная точка входа для технического мода
    /// </summary>
    public class ModEntryPoint : IModEntryPoint
    {
        private IServiceProvider _serviceProvider;
        private ILogger<ModEntryPoint> _logger;
        private ModConfiguration _config;
        private EventManager _eventManager;
        private List<IModSystem> _systems;

        public string ModId => "technical_mod";
        public string ModName => "Technical Mod";
        public string Version => "1.0.0";

        /// <summary>
        /// Инициализация мода при загрузке
        /// </summary>
        public void OnModLoad(IModContext context)
        {
            try
            {
                // Настройка логирования
                SetupLogging(context);
                _logger.LogInformation("Загрузка Technical Mod v{Version}", Version);

                // Загрузка конфигурации
                LoadConfiguration(context);

                // Настройка сервисов
                SetupServices(context);

                // Инициализация систем
                InitializeSystems(context);

                // Регистрация событий
                RegisterEvents(context);

                // Регистрация команд
                RegisterCommands(context);

                _logger.LogInformation("Technical Mod успешно загружен!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке мода");
                throw;
            }
        }

        /// <summary>
        /// Выгрузка мода
        /// </summary>
        public void OnModUnload(IModContext context)
        {
            try
            {
                _logger.LogInformation("Выгрузка Technical Mod...");

                // Выгрузка систем
                foreach (var system in _systems)
                {
                    system?.Dispose();
                }

                // Очистка сервисов
                if (_serviceProvider is IDisposable disposable)
                {
                    disposable.Dispose();
                }

                _logger.LogInformation("Technical Mod успешно выгружен");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выгрузке мода");
            }
        }

        /// <summary>
        /// Настройка логирования
        /// </summary>
        private void SetupLogging(IModContext context)
        {
            var services = new ServiceCollection();
            
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.AddDebug();
                builder.SetMinimumLevel(_config?.DebugMode == true ? 
                    LogLevel.Debug : LogLevel.Information);
            });

            _serviceProvider = services.BuildServiceProvider();
            _logger = _serviceProvider.GetRequiredService<ILogger<ModEntryPoint>>();
        }

        /// <summary>
        /// Загрузка конфигурации
        /// </summary>
        private void LoadConfiguration(IModContext context)
        {
            var configPath = Path.Combine(context.ModDirectory, "config.json");
            
            if (File.Exists(configPath))
            {
                var configJson = File.ReadAllText(configPath);
                _config = Newtonsoft.Json.JsonConvert.DeserializeObject<ModConfiguration>(configJson);
            }
            else
            {
                _config = new ModConfiguration();
                var configJson = Newtonsoft.Json.JsonConvert.SerializeObject(_config, Formatting.Indented);
                File.WriteAllText(configPath, configJson);
            }
        }

        /// <summary>
        /// Настройка сервисов
        /// </summary>
        private void SetupServices(IModContext context)
        {
            var services = new ServiceCollection();

            // Добавляем существующие сервисы
            if (_serviceProvider != null)
            {
                foreach (var service in _serviceProvider.GetServices<object>())
                {
                    var serviceType = service.GetType();
                    services.AddSingleton(serviceType, service);
                }
            }

            // Добавляем контекст мода
            services.AddSingleton(context);

            // Добавляем конфигурацию
            services.AddSingleton(_config);

            // Добавляем менеджер событий
            services.AddSingleton<EventManager>();

            // Добавляем системы
            services.AddSingleton<EnergySystem>();
            services.AddSingleton<InventorySystem>();
            services.AddSingleton<CraftingSystem>();
            services.AddSingleton<WorldGenSystem>();
            services.AddSingleton<EntitySystem>();

            _serviceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// Инициализация систем
        /// </summary>
        private void InitializeSystems(IModContext context)
        {
            _systems = new List<IModSystem>
            {
                _serviceProvider.GetRequiredService<EnergySystem>(),
                _serviceProvider.GetRequiredService<InventorySystem>(),
                _serviceProvider.GetRequiredService<CraftingSystem>(),
                _serviceProvider.GetRequiredService<WorldGenSystem>(),
                _serviceProvider.GetRequiredService<EntitySystem>()
            };

            foreach (var system in _systems)
            {
                system.Initialize(context, _serviceProvider);
                _logger.LogDebug("Система {SystemName} инициализирована", system.GetType().Name);
            }
        }

        /// <summary>
        /// Регистрация событий
        /// </summary>
        private void RegisterEvents(IModContext context)
        {
            _eventManager = _serviceProvider.GetRequiredService<EventManager>();

            // Регистрация обработчиков событий
            _eventManager.Subscribe<EntitySpawnEvent>(OnEntitySpawn);
            _eventManager.Subscribe<BlockBreakEvent>(OnBlockBreak);
            _eventManager.Subscribe<ItemCraftEvent>(OnItemCraft);
            _eventManager.Subscribe<PlayerJoinEvent>(OnPlayerJoin);

            _logger.LogDebug("События зарегистрированы");
        }

        /// <summary>
        /// Регистрация команд
        /// </summary>
        private void RegisterCommands(IModContext context)
        {
            var commandManager = context.CommandManager;

            commandManager.RegisterCommand(new TechnicalModCommands(_serviceProvider));
            
            _logger.LogDebug("Команды зарегистрированы");
        }

        // Обработчики событий
        private void OnEntitySpawn(EntitySpawnEvent e) => _eventManager.Publish(e);
        private void OnBlockBreak(BlockBreakEvent e) => _eventManager.Publish(e);
        private void OnItemCraft(ItemCraftEvent e) => _eventManager.Publish(e);
        private void OnPlayerJoin(PlayerJoinEvent e) => _eventManager.Publish(e);
    }
}
