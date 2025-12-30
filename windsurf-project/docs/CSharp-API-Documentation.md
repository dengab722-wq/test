# C# API Documentation - Technical Mod

## Обзор

Technical Mod предоставляет мощный C# API для создания сложных механик и систем в Hytale. Документация описывает все основные компоненты и их использование.

## Содержание

1. [Основы](#основы)
2. [Система событий](#система-событий)
3. [Система механик](#система-механик)
4. [Энергетическая система](#энергетическая-система)
5. [Система инвентаря](#система-инвентаря)
6. [Система крафта](#система-крафта)
7. [Генерация мира](#генерация-мира)
8. [Система сущностей](#система-сущностей)
9. [Команды](#команды)
10. [Конфигурация](#конфигурация)

---

## Основы

### Точка входа мода

```csharp
public class ModEntryPoint : IModEntryPoint
{
    public string ModId => "technical_mod";
    public string ModName => "Technical Mod";
    public string Version => "1.0.0";

    public void OnModLoad(IModContext context)
    {
        // Инициализация мода
    }

    public void OnModUnload(IModContext context)
    {
        // Выгрузка мода
    }
}
```

### Базовая система

```csharp
public abstract class ModSystemBase : IModSystem
{
    public abstract string Name { get; }
    public virtual string Version => "1.0.0";
    public bool IsInitialized { get; }

    public virtual void Initialize(IModContext context, IServiceProvider serviceProvider)
    {
        // Инициализация системы
    }

    public virtual void Update(float deltaTime)
    {
        // Обновление системы каждый тик
    }
}
```

---

## Система событий

### EventManager

Центральный менеджер событий для обработки взаимодействия с игрой.

```csharp
// Подписка на событие
eventManager.Subscribe<BlockBreakEvent>(OnBlockBreak);

// Обработчик события
private void OnBlockBreak(BlockBreakEvent e)
{
    if (e.IsCancelled) return;
    
    // Логика обработки
    Console.WriteLine($"Блок {e.Block} сломан игроком {e.Player}");
}

// Публикация события
eventManager.Publish(new PlayerJoinEvent 
{ 
    Player = player, 
    JoinMessage = "Игрок присоединился!" 
});
```

### Основные события

- `EntitySpawnEvent` - Спавн сущности
- `BlockBreakEvent` - Разрушение блока
- `BlockPlaceEvent` - Установка блока
- `ItemCraftEvent` - Создание предмета
- `PlayerJoinEvent` - Вход игрока
- `PlayerLeaveEvent` - Выход игрока
- `EntityDamageEvent` - Урон сущности
- `ServerTickEvent` - Тик сервера

---

## Система механик

### Создание кастомной системы

```csharp
public class CustomSystem : ModSystemBase
{
    public override string Name => "Custom System";

    protected override void OnInitialize()
    {
        var eventManager = _serviceProvider.GetService<EventManager>();
        eventManager?.Subscribe<ServerTickEvent>(OnServerTick);
    }

    protected override void OnUpdate(float deltaTime)
    {
        // Логика обновления
    }

    private void OnServerTick(ServerTickEvent e)
    {
        // Обработка тика сервера
    }
}
```

### Регистрация системы

```csharp
// В ModEntryPoint
services.AddSingleton<CustomSystem>();

// Инициализация
var customSystem = _serviceProvider.GetRequiredService<CustomSystem>();
customSystem.Initialize(context, _serviceProvider);
```

---

## Энергетическая система

### EnergyStorage

Хранилище энергии для блоков и машин.

```csharp
var storage = new EnergyStorage
{
    MaxEnergy = 10000,
    CurrentEnergy = 5000,
    TransferRate = 100,
    CanReceive = true,
    CanProvide = true
};

// Проверка возможности передачи
if (storage.CanTransfer(500))
{
    var transferred = storage.Transfer(500, true); // true = выход
    Console.WriteLine($"Передано {transferred} энергии");
}
```

### EnergyNetwork

Энергетическая сеть для соединения блоков.

```csharp
var network = new EnergyNetwork(energySettings);

// Добавление хранилища в сеть
network.AddStorage(storage);

// Получение информации о сети
var info = network.GetInfo();
Console.WriteLine($"Энергия: {info.TotalEnergy}/{info.MaxTotalEnergy}");
```

### Использование

```csharp
// Получение информации о сети в позиции
var networkInfo = energySystem.GetNetworkInfo(player.GetPosition());

if (networkInfo != null)
{
    player.SendMessage($"Энергия сети: {networkInfo.EnergyPercentage:P}");
}
```

---

## Система инвентаря

### Расширенный инвентарь

```csharp
var extendedInv = new ExtendedInventory(54); // 54 слота

// Работа с предметами
var item = extendedInv.GetItem(0);
if (item != null && !item.IsEmpty())
{
    Console.WriteLine($"Предмет: {item.GetDisplayName()}");
}

extendedInv.SetItem(0, newItem);
```

### Сортировка и фильтрация

```csharp
// Сортировка инвентаря
inventorySystem.SortInventory(player);

// Быстрое складывание
inventorySystem.QuickStack(player);

// Создание фильтра
var filter = inventorySystem.CreateItemFilter("tools", new List<string>
{
    "hytale:pickaxe", "hytale:axe", "hytale:shovel"
});
```

---

## Система крафта

### Продвинутые рецепты

```csharp
var recipe = new AdvancedRecipe
{
    Id = "my_mod:advanced_item",
    Name = "Продвинутый предмет",
    Ingredients = new Dictionary<string, int>
    {
        ["hytale:iron_ingot"] = 4,
        ["hytale:redstone"] = 2
    },
    Result = new CraftingResult
    {
        ItemId = "my_mod:advanced_item",
        Count = 1
    },
    CraftingTime = 10.0f,
    RequiredLevel = 5,
    ExperienceReward = 50
};

craftingSystem.RegisterRecipe(recipe);
```

### Автоматический крафтинг

```csharp
// Создание автоматического крафтера
var crafter = craftingSystem.CreateAutoCrafter(
    "position", 
    inputInventory, 
    outputInventory
);

// Добавление рецепта в очередь
crafter.QueueRecipe("my_mod:advanced_item");

// Получение информации
var info = crafter.GetInfo();
Console.WriteLine($"Прогресс: {info.CraftingProgress:P}");
```

---

## Генерация мира

### Генераторы руд

```csharp
var oreGenerator = new OreGenerator
{
    OreId = "my_mod:custom_ore",
    Seed = 12345,
    Chance = 0.5f,
    MinHeight = 0,
    MaxHeight = 64,
    VeinSize = 6,
    VeinsPerChunk = 8,
    Biomes = new List<string> { "forest", "mountains" }
};

// Регистрация в системе
worldGenSystem._oreGenerators["custom_ore"] = oreGenerator;
```

### Генераторы структур

```csharp
var structureGenerator = new StructureGenerator
{
    StructureId = "my_mod:custom_structure",
    Seed = 54321,
    Chance = 0.02f,
    MinDistance = 512,
    Biomes = new List<string> { "plains", "forest" }
};

worldGenSystem._structureGenerators["custom_structure"] = structureGenerator;
```

---

## Система сущностей

### Создание кастомного ИИ

```csharp
public class CustomAI : EntityAI
{
    private IEntity _target;

    protected override void OnUpdate()
    {
        if (_target == null)
        {
            FindTarget();
        }
        else
        {
            FollowTarget();
        }
    }

    private void FindTarget()
    {
        var position = _entity.GetPosition();
        var world = position.GetWorld();
        var entities = world.GetEntitiesInRange(position, 16.0f);
        
        _target = entities.FirstOrDefault(e => e != _entity);
    }

    private void FollowTarget()
    {
        var direction = _target.GetPosition()
            .Subtract(_entity.GetPosition())
            .Normalize();
        _entity.SetVelocity(direction.Multiply(2.0f));
    }
}
```

### Поведение мобов

```csharp
var behavior = new MobBehavior
{
    Health = 100,
    Damage = 20,
    Speed = 1.2f,
    AttackRange = 2.0f,
    SightRange = 16.0f,
    IsHostile = true,
    Drops = new List<string> { "my_mod:custom_drop" }
};

entitySystem._mobBehaviors["my_mod:custom_mob"] = behavior;
```

---

## Команды

### Создание команды

```csharp
public class CustomCommand : ICommandHandler
{
    public string CommandName => "custom";
    public string Description => "Кастомная команда";

    public bool Execute(ICommandContext context, string[] args)
    {
        if (args.Length == 0)
        {
            context.SendMessage("Использование: /custom <action>");
            return false;
        }

        var action = args[0].ToLower();
        
        switch (action)
        {
            case "info":
                context.SendMessage("Информация о команде");
                return true;
            default:
                context.WriteLine($"Неизвестное действие: {action}");
                return false;
        }
    }
}
```

### Регистрация команды

```csharp
// В ModEntryPoint
var commandManager = context.CommandManager;
commandManager.RegisterCommand(new CustomCommand());
```

---

## Конфигурация

### Структура конфигурации

```csharp
public class ModConfiguration
{
    public GeneralSettings General { get; set; }
    public EnergySettings Energy { get; set; }
    public InventorySettings Inventory { get; set; }
    public CraftingSettings Crafting { get; set; }
    public WorldGenSettings WorldGen { get; set; }
    public EntitySettings Entities { get; set; }
    public bool DebugMode { get; set; }
}
```

### Использование конфигурации

```csharp
// Загрузка конфигурации
var config = serviceProvider.GetService<ModConfiguration>();

// Доступ к настройкам
var maxEnergy = config.Energy.MaxBlockEnergy;
var inventorySize = config.Inventory.ExtendedInventorySize;
var debugMode = config.DebugMode;
```

---

## Примеры использования

### Полный пример мода

```csharp
public class ExampleMod : ModSystemBase
{
    public override string Name => "Example Mod";

    protected override void OnInitialize()
    {
        var eventManager = _serviceProvider.GetService<EventManager>();
        var config = _serviceProvider.GetService<ModConfiguration>();
        
        // Подписка на события
        eventManager?.Subscribe<BlockBreakEvent>(OnBlockBreak);
        eventManager?.Subscribe<PlayerJoinEvent>(OnPlayerJoin);
        
        // Инициализация систем
        InitializeSystems();
    }

    private void OnBlockBreak(BlockBreakEvent e)
    {
        if (e.Block.GetIdentifier() == "my_mod:custom_block")
        {
            // Выдача опыта
            e.Player.AddExperience(10);
            
            // Спавн частиц
            SpawnParticles(e.Position);
        }
    }

    private void OnPlayerJoin(PlayerJoinEvent e)
    {
        e.Player.SendMessage("Добро пожаловать на сервер с Example Mod!");
        
        // Выдача стартового набора
        GiveStarterKit(e.Player);
    }

    private void InitializeSystems()
    {
        // Инициализация подсистем
    }

    private void SpawnParticles(IPosition position)
    {
        // Логика спавна частиц
    }

    private void GiveStarterKit(IPlayer player)
    {
        // Логика выдачи стартового набора
    }
}
```

---

## Лучшие практики

1. **Используйте dependency injection** для управления зависимостями
2. **Подписывайтесь на события только при необходимости** и отписывайтесь при выгрузке
3. **Используйте конфигурацию** для настраиваемых параметров
4. **Логируйте важные события** для отладки
5. **Проверяйте null** при работе с API Hytale
6. **Используйте try-catch** для обработки исключений
7. **Следуйте принципам SOLID** при проектировании систем

---

## Отладка

### Включение отладки

```csharp
// В конфигурации
{
    "DebugMode": true,
    "AutoReloadConfig": true
}

// В коде
if (_config.DebugMode)
{
    _logger.LogDebug("Отладочная информация");
}
```

### Логирование

```csharp
// Используйте встроенный логгер
_logger.LogInformation("Информационное сообщение");
_logger.LogWarning("Предупреждение");
_logger.LogError(ex, "Ошибка: {Message}", ex.Message);
_logger.LogDebug("Отладочная информация");
```

---

## API Reference

### Интерфейсы

- `IModEntryPoint` - Точка входа мода
- `IModSystem` - Базовый интерфейс системы
- `ICommandHandler` - Обработчик команд
- `IEvent` - Базовый интерфейс события

### Классы

- `ModSystemBase` - Базовый класс системы
- `EventManager` - Менеджер событий
- `EnergyStorage` - Хранилище энергии
- `EnergyNetwork` - Энергетическая сеть
- `ExtendedInventory` - Расширенный инвентарь
- `AdvancedRecipe` - Продвинутый рецепт
- `AutoCrafter` - Автоматический крафтер
- `OreGenerator` - Генератор руд
- `StructureGenerator` - Генератор структур
- `EntityAI` - Базовый ИИ сущности
- `MobBehavior` - Поведение моба

---

## Поддержка

Для получения помощи и поддержки:
1. Проверьте документацию
2. Изучите примеры кода
3. Используйте логирование для отладки
4. Обратитесь к сообществу разработчиков

---

*Документация обновляется регулярно. Последняя версия: 1.0.0*
