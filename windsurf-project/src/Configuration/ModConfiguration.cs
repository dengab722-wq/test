using System.Collections.Generic;

namespace TechnicalMod.Configuration
{
    /// <summary>
    /// Класс конфигурации мода
    /// </summary>
    public class ModConfiguration
    {
        /// <summary>
        /// Основные настройки
        /// </summary>
        public GeneralSettings General { get; set; } = new GeneralSettings();

        /// <summary>
        /// Настройки энергетической системы
        /// </summary>
        public EnergySettings Energy { get; set; } = new EnergySettings();

        /// <summary>
        /// Настройки инвентаря
        /// </summary>
        public InventorySettings Inventory { get; set; } = new InventorySettings();

        /// <summary>
        /// Настройки крафта
        /// </summary>
        public CraftingSettings Crafting { get; set; } = new CraftingSettings();

        /// <summary>
        /// Настройки генерации мира
        /// </summary>
        public WorldGenSettings WorldGen { get; set; } = new WorldGenSettings();

        /// <summary>
        /// Настройки сущностей
        /// </summary>
        public EntitySettings Entities { get; set; } = new EntitySettings();

        /// <summary>
        /// Настройки отладки
        /// </summary>
        public bool DebugMode { get; set; } = false;

        /// <summary>
        /// Включить автоматическую перезагрузку конфига
        /// </summary>
        public bool AutoReloadConfig { get; set; } = true;
    }

    /// <summary>
    /// Общие настройки
    /// </summary>
    public class GeneralSettings
    {
        /// <summary>
        /// Язык мода
        /// </summary>
        public string Language { get; set; } = "ru";

        /// <summary>
        /// Включить обновления
        /// </summary>
        public bool EnableUpdates { get; set; } = true;

        /// <summary>
        /// URL для проверки обновлений
        /// </summary>
        public string UpdateUrl { get; set; } = "https://api.github.com/repos/yourname/technical-mod/releases/latest";
    }

    /// <summary>
    /// Настройки энергетической системы
    /// </summary>
    public class EnergySettings
    {
        /// <summary>
        /// Максимальная энергия блока
        /// </summary>
        public int MaxBlockEnergy { get; set; } = 10000;

        /// <summary>
        /// Скорость передачи энергии
        /// </summary>
        public int EnergyTransferRate { get; set; } = 100;

        /// <summary>
        /// Потери энергии при передаче (%)
        /// </summary>
        public float EnergyLossPercentage { get; set; } = 5.0f;

        /// <summary>
        /// Включить визуализацию энергии
        /// </summary>
        public bool EnableEnergyVisualization { get; set; } = true;

        /// <summary>
        /// Типы энергосетей
        /// </summary>
        public List<EnergyNetworkType> NetworkTypes { get; set; } = new List<EnergyNetworkType>
        {
            new EnergyNetworkType { Name = "LV", MaxVoltage = 32, Color = "#FFD700" },
            new EnergyNetworkType { Name = "MV", MaxVoltage = 128, Color = "#FF6347" },
            new EnergyNetworkType { Name = "HV", MaxVoltage = 512, Color = "#FF4500" }
        };
    }

    /// <summary>
    /// Тип энергосети
    /// </summary>
    public class EnergyNetworkType
    {
        public string Name { get; set; }
        public int MaxVoltage { get; set; }
        public string Color { get; set; }
    }

    /// <summary>
    /// Настройки инвентаря
    /// </summary>
    public class InventorySettings
    {
        /// <summary>
        /// Размер дополнительного инвентаря
        /// </summary>
        public int ExtendedInventorySize { get; set; } = 54;

        /// <summary>
        /// Включить сортировку инвентаря
        /// </summary>
        public bool EnableInventorySorting { get; set; } = true;

        /// <summary>
        /// Включить фильтрацию предметов
        /// </summary>
        public bool EnableItemFiltering { get; set; } = true;

        /// <summary>
        /// Горячие клавиши для быстрого доступа
        /// </summary>
        public Dictionary<string, string> Hotkeys { get; set; } = new Dictionary<string, string>
        {
            { "sort_inventory", "R" },
            { "filter_items", "F" },
            { "quick_stack", "Q" }
        };
    }

    /// <summary>
    /// Настройки крафта
    /// </summary>
    public class CraftingSettings
    {
        /// <summary>
        /// Включить продвинутый крафт
        /// </summary>
        public bool EnableAdvancedCrafting { get; set; } = true;

        /// <summary>
        /// Включить автоматический крафт
        /// </summary>
        public bool EnableAutoCrafting { get; set; } = true;

        /// <summary>
        /// Размер сетки продвинутого крафта
        /// </summary>
        public int AdvancedCraftingGridSize { get; set; } = 9;

        /// <summary>
        /// Множитель времени крафта
        /// </summary>
        public float CraftingTimeMultiplier { get; set; } = 1.0f;
    }

    /// <summary>
    /// Настройки генерации мира
    /// </summary>
    public class WorldGenSettings
    {
        /// <summary>
        /// Включить генерацию руд мода
        /// </summary>
        public bool EnableModOreGeneration { get; set; } = true;

        /// <summary>
        /// Частота генерации руд
        /// </summary>
        public float OreGenerationFrequency { get; set; } = 1.0f;

        /// <summary>
        /// Включить генерацию структур
        /// </summary>
        public bool EnableStructureGeneration { get; set; } = true;

        /// <summary>
        /// Минимальная высота генерации
        /// </summary>
        public int MinGenerationHeight { get; set; } = 0;

        /// <summary>
        /// Максимальная высота генерации
        /// </summary>
        public int MaxGenerationHeight { get; set; } = 100;
    }

    /// <summary>
    /// Настройки сущностей
    /// </summary>
    public class EntitySettings
    {
        /// <summary>
        /// Включить мобов мода
        /// </summary>
        public bool EnableModMobs { get; set; } = true;

        /// <summary>
        /// Частота спавна мобов
        /// </summary>
        public float MobSpawnFrequency { get; set; } = 1.0f;

        /// <summary>
        /// Включить ИИ для мобов
        /// </summary>
        public bool EnableAdvancedAI { get; set; } = true;

        /// <summary>
        /// Сложность мобов
        /// </summary>
        public float MobDifficultyMultiplier { get; set; } = 1.0f;
    }
}
