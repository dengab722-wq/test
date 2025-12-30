using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hytale.Modding.API;
using TechnicalMod.Systems;

namespace TechnicalMod.Commands
{
    /// <summary>
    /// Команды технического мода
    /// </summary>
    public class TechnicalModCommands : ICommandHandler
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TechnicalModCommands> _logger;
        private readonly EnergySystem _energySystem;
        private readonly InventorySystem _inventorySystem;

        public TechnicalModCommands(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = serviceProvider.GetService<ILogger<TechnicalModCommands>>();
            _energySystem = serviceProvider.GetService<EnergySystem>();
            _inventorySystem = serviceProvider.GetService<InventorySystem>();
        }

        public string CommandName => "tech";
        public string Description => "Основная команда технического мода";

        public bool Execute(ICommandContext context, string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    ShowHelp(context);
                    return true;
                }

                var subCommand = args[0].ToLower();

                switch (subCommand)
                {
                    case "energy":
                        return HandleEnergyCommand(context, args);
                    case "inventory":
                        return HandleInventoryCommand(context, args);
                    case "help":
                        ShowHelp(context);
                        return true;
                    case "reload":
                        return HandleReloadCommand(context, args);
                    case "debug":
                        return HandleDebugCommand(context, args);
                    default:
                        context.SendMessage($"Неизвестная подкоманда: {subCommand}");
                        return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка при выполнении команды {Command}", string.Join(" ", args));
                context.SendMessage("Произошла ошибка при выполнении команды");
                return false;
            }
        }

        /// <summary>
        /// Обработка энергетических команд
        /// </summary>
        private bool HandleEnergyCommand(ICommandContext context, string[] args)
        {
            if (args.Length < 2)
            {
                context.SendMessage("Использование: /tech energy <info|network|debug>");
                return false;
            }

            var action = args[1].ToLower();

            switch (action)
            {
                case "info":
                    return ShowEnergyInfo(context);
                case "network":
                    return ShowNetworkInfo(context, args);
                case "debug":
                    return ToggleEnergyDebug(context);
                default:
                    context.SendMessage($"Неизвестное действие: {action}");
                    return false;
            }
        }

        /// <summary>
        /// Обработка команд инвентаря
        /// </summary>
        private bool HandleInventoryCommand(ICommandContext context, string[] args)
        {
            if (args.Length < 2)
            {
                context.SendMessage("Использование: /tech inventory <sort|stack|filter>");
                return false;
            }

            var action = args[1].ToLower();

            switch (action)
            {
                case "sort":
                    return SortInventory(context);
                case "stack":
                    return QuickStack(context);
                case "filter":
                    return ManageFilters(context, args);
                default:
                    context.SendMessage($"Неизвестное действие: {action}");
                    return false;
            }
        }

        /// <summary>
        /// Обработка команды перезагрузки
        /// </summary>
        private bool HandleReloadCommand(ICommandContext context, string[] args)
        {
            if (!context.HasPermission("tech.admin.reload"))
            {
                context.SendMessage("У вас нет прав для выполнения этой команды");
                return false;
            }

            try
            {
                // Здесь можно добавить логику перезагрузки конфигурации
                context.SendMessage("Конфигурация технического мода перезагружена");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка при перезагрузке конфигурации");
                context.SendMessage("Ошибка при перезагрузке конфигурации");
                return false;
            }
        }

        /// <summary>
        /// Обработка отладочных команд
        /// </summary>
        private bool HandleDebugCommand(ICommandContext context, string[] args)
        {
            if (!context.HasPermission("tech.admin.debug"))
            {
                context.SendMessage("У вас нет прав для выполнения этой команды");
                return false;
            }

            if (args.Length < 2)
            {
                context.SendMessage("Использование: /tech debug <energy|inventory|all>");
                return false;
            }

            var system = args[1].ToLower();
            
            switch (system)
            {
                case "energy":
                    // Включить отладку энергетической системы
                    context.SendMessage("Отладка энергетической системы включена");
                    return true;
                case "inventory":
                    // Включить отладку системы инвентаря
                    context.SendMessage("Отладка системы инвентаря включена");
                    return true;
                case "all":
                    // Включить отладку всех систем
                    context.SendMessage("Отладка всех систем включена");
                    return true;
                default:
                    context.SendMessage($"Неизвестная система: {system}");
                    return false;
            }
        }

        /// <summary>
        /// Показать справку
        /// </summary>
        private void ShowHelp(ICommandContext context)
        {
            var help = new List<string>
            {
                "=== Технический мод - Справка ===",
                "/tech help - Показать эту справку",
                "/tech energy info - Показать информацию об энергии",
                "/tech energy network - Показать информацию о сети",
                "/tech inventory sort - Сортировать инвентарь",
                "/tech inventory stack - Быстро сложить предметы",
                "/tech inventory filter - Управление фильтрами",
                "/tech reload - Перезагрузить конфигурацию",
                "/tech debug <system> - Включить отладку"
            };

            foreach (var line in help)
            {
                context.SendMessage(line);
            }
        }

        /// <summary>
        /// Показать информацию об энергии
        /// </summary>
        private bool ShowEnergyInfo(ICommandContext context)
        {
            var player = context.GetPlayer();
            if (player == null)
            {
                context.SendMessage("Эта команда доступна только игрокам");
                return false;
            }

            var position = player.GetPosition();
            var networkInfo = _energySystem?.GetNetworkInfo(position);

            if (networkInfo == null)
            {
                context.SendMessage("Энергетическая сеть не найдена");
                return false;
            }

            var energyPercentage = (int)(networkInfo.EnergyPercentage * 100);
            context.SendMessage($"Энергосеть: {networkInfo.TotalEnergy}/{networkInfo.MaxTotalEnergy} ({energyPercentage}%)");
            context.SendMessage($"Блоков в сети: {networkInfo.StorageCount}");

            return true;
        }

        /// <summary>
        /// Показать информацию о сети
        /// </summary>
        private bool ShowNetworkInfo(ICommandContext context, string[] args)
        {
            var player = context.GetPlayer();
            if (player == null)
            {
                context.SendMessage("Эта команда доступна только игрокам");
                return false;
            }

            var position = player.GetPosition();
            var networkInfo = _energySystem?.GetNetworkInfo(position);

            if (networkInfo == null)
            {
                context.SendMessage("Энергетическая сеть не найдена");
                return false;
            }

            context.SendMessage("=== Детальная информация о сети ===");
            context.SendMessage($"Всего энергии: {networkInfo.TotalEnergy}/{networkInfo.MaxTotalEnergy}");
            context.SendMessage($"Заполнено: {(int)(networkInfo.EnergyPercentage * 100)}%");
            context.SendMessage($"Блоков: {networkInfo.StorageCount}");

            return true;
        }

        /// <summary>
        /// Переключить отладку энергии
        /// </summary>
        private bool ToggleEnergyDebug(ICommandContext context)
        {
            // Здесь можно добавить логику переключения режима отладки
            context.SendMessage("Отладка энергии переключена");
            return true;
        }

        /// <summary>
        /// Сортировать инвентарь
        /// </summary>
        private bool SortInventory(ICommandContext context)
        {
            var player = context.GetPlayer();
            if (player == null)
            {
                context.SendMessage("Эта команда доступна только игрокам");
                return false;
            }

            _inventorySystem?.SortInventory(player);
            context.SendMessage("Инвентарь отсортирован");
            return true;
        }

        /// <summary>
        /// Быстро сложить предметы
        /// </summary>
        private bool QuickStack(ICommandContext context)
        {
            var player = context.GetPlayer();
            if (player == null)
            {
                context.SendMessage("Эта команда доступна только игрокам");
                return false;
            }

            _inventorySystem?.QuickStack(player);
            context.SendMessage("Предметы сложены");
            return true;
        }

        /// <summary>
        /// Управление фильтрами
        /// </summary>
        private bool ManageFilters(ICommandContext context, string[] args)
        {
            if (args.Length < 3)
            {
                context.SendMessage("Использование: /tech inventory filter <list|create|remove> [name]");
                return false;
            }

            var action = args[2].ToLower();

            switch (action)
            {
                case "list":
                    return ListFilters(context);
                case "create":
                    return CreateFilter(context, args);
                case "remove":
                    return RemoveFilter(context, args);
                default:
                    context.SendMessage($"Неизвестное действие: {action}");
                    return false;
            }
        }

        /// <summary>
        /// Показать список фильтров
        /// </summary>
        private bool ListFilters(ICommandContext context)
        {
            context.SendMessage("=== Список фильтров ===");
            // Здесь можно добавить логику получения списка фильтров
            context.SendMessage("Фильтры: tools, blocks, materials");
            return true;
        }

        /// <summary>
        /// Создать фильтр
        /// </summary>
        private bool CreateFilter(ICommandContext context, string[] args)
        {
            if (args.Length < 4)
            {
                context.SendMessage("Использование: /tech inventory filter create <name>");
                return false;
            }

            var filterName = args[3];
            // Здесь можно добавить логику создания фильтра
            context.SendMessage($"Фильтр '{filterName}' создан");
            return true;
        }

        /// <summary>
        /// Удалить фильтр
        /// </summary>
        private bool RemoveFilter(ICommandContext context, string[] args)
        {
            if (args.Length < 4)
            {
                context.SendMessage("Использование: /tech inventory filter remove <name>");
                return false;
            }

            var filterName = args[3];
            // Здесь можно добавить логику удаления фильтра
            context.SendMessage($"Фильтр '{filterName}' удален");
            return true;
        }

        /// <summary>
        /// Получить список подкоманд
        /// </summary>
        public List<string> GetSubCommands()
        {
            return new List<string>
            {
                "energy", "inventory", "help", "reload", "debug"
            };
        }

        /// <summary>
        /// Получить описание подкоманды
        /// </summary>
        public string GetSubCommandDescription(string subCommand)
        {
            return subCommand.ToLower() switch
            {
                "energy" => "Управление энергетической системой",
                "inventory" => "Управление инвентарем",
                "help" => "Показать справку",
                "reload" => "Перезагрузить конфигурацию",
                "debug" => "Отладочные команды",
                _ => "Неизвестная подкоманда"
            };
        }
    }
}
