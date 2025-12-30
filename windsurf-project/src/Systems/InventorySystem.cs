using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Hytale.Modding.API;
using TechnicalMod.Core;
using TechnicalMod.Configuration;
using TechnicalMod.Events;

namespace TechnicalMod.Systems
{
    /// <summary>
    /// Система управления инвентарем
    /// </summary>
    public class InventorySystem : ModSystemBase
    {
        private readonly Dictionary<string, ExtendedInventory> _extendedInventories;
        private readonly ILogger<InventorySystem> _logger;
        private readonly ModConfiguration _config;
        private readonly Dictionary<string, ItemFilter> _itemFilters;

        public override string Name => "Inventory System";

        public InventorySystem(ILogger<InventorySystem> logger, ModConfiguration config)
        {
            _logger = logger;
            _config = config;
            _extendedInventories = new Dictionary<string, ExtendedInventory>();
            _itemFilters = new Dictionary<string, ItemFilter>();
        }

        protected override void OnInitialize()
        {
            // Подписка на события
            var eventManager = _serviceProvider.GetService<EventManager>();
            eventManager?.Subscribe<PlayerJoinEvent>(OnPlayerJoin);
            eventManager?.Subscribe<PlayerLeaveEvent>(OnPlayerLeave);
            eventManager?.Subscribe<InventoryOpenEvent>(OnInventoryOpen);
            eventManager?.Subscribe<InventoryMoveItemEvent>(OnInventoryMoveItem);
            eventManager?.Subscribe<ItemCraftEvent>(OnItemCraft);

            _logger.LogInformation("Система инвентаря инициализирована");
        }

        /// <summary>
        /// Обработчик входа игрока
        /// </summary>
        private void OnPlayerJoin(PlayerJoinEvent e)
        {
            var playerId = e.Player.GetUniqueId();
            if (!_extendedInventories.ContainsKey(playerId))
            {
                var extendedInv = new ExtendedInventory(_config.Inventory.ExtendedInventorySize);
                _extendedInventories[playerId] = extendedInv;
                _logger.LogDebug("Расширенный инвентарь создан для игрока {PlayerId}", playerId);
            }
        }

        /// <summary>
        /// Обработчик выхода игрока
        /// </summary>
        private void OnPlayerLeave(PlayerLeaveEvent e)
        {
            var playerId = e.Player.GetUniqueId();
            if (_extendedInventories.ContainsKey(playerId))
            {
                SaveInventoryData(playerId);
                _extendedInventories.Remove(playerId);
                _logger.LogDebug("Данные инвентаря сохранены для игрока {PlayerId}", playerId);
            }
        }

        /// <summary>
        /// Обработчик открытия инвентаря
        /// </summary>
        private void OnInventoryOpen(InventoryOpenEvent e)
        {
            if (e.InventoryType == "player" && _config.Inventory.EnableItemFiltering)
            {
                SetupItemFiltering(e.Player);
            }
        }

        /// <summary>
        /// Обработчик перемещения предмета
        /// </summary>
        private void OnInventoryMoveItem(InventoryMoveItemEvent e)
        {
            // Логика фильтрации предметов
            if (_config.Inventory.EnableItemFiltering)
            {
                ApplyItemFiltering(e);
            }
        }

        /// <summary>
        /// Обработчик создания предмета
        /// </summary>
        private void OnItemCraft(ItemCraftEvent e)
        {
            // Автоматическое перемещение в расширенный инвентарь
            AutoMoveToExtendedInventory(e.Player, e.Result);
        }

        /// <summary>
        /// Сортировка инвентаря
        /// </summary>
        public void SortInventory(IPlayer player)
        {
            if (!_config.Inventory.EnableInventorySorting) return;

            var playerId = player.GetUniqueId();
            if (!_extendedInventories.TryGetValue(playerId, out var extendedInv))
                return;

            var inventory = player.GetInventory();
            var items = GetAllItems(inventory, extendedInv);

            // Сортировка по типу, затем по имени
            var sortedItems = items
                .OrderBy(item => GetItemType(item.Item.GetIdentifier()))
                .ThenBy(item => item.Item.GetDisplayName())
                .ToList();

            ClearInventory(inventory, extendedInv);
            FillInventory(inventory, extendedInv, sortedItems);

            _logger.LogDebug("Инвентарь отсортирован для игрока {PlayerId}", playerId);
        }

        /// <summary>
        /// Быстрое складывание предметов
        /// </summary>
        public void QuickStack(IPlayer player)
        {
            var playerId = player.GetUniqueId();
            if (!_extendedInventories.TryGetValue(playerId, out var extendedInv))
                return;

            var inventory = player.GetInventory();
            var hotbar = inventory.GetHotbar();

            for (int i = 0; i < hotbar.GetSize(); i++)
            {
                var item = hotbar.GetItem(i);
                if (item != null && !item.IsEmpty())
                {
                    var stackedAmount = StackItem(extendedInv, item);
                    if (stackedAmount > 0)
                    {
                        item.SetCount(item.GetCount() - stackedAmount);
                        if (item.GetCount() <= 0)
                        {
                            hotbar.SetItem(i, null);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Создание фильтра предметов
        /// </summary>
        public ItemFilter CreateItemFilter(string name, List<string> allowedItems)
        {
            var filter = new ItemFilter
            {
                Name = name,
                AllowedItems = allowedItems,
                IsEnabled = true
            };

            _itemFilters[name] = filter;
            return filter;
        }

        /// <summary>
        /// Получение всех предметов из инвентарей
        /// </summary>
        private List<ItemSlot> GetAllItems(IInventory mainInventory, ExtendedInventory extendedInventory)
        {
            var items = new List<ItemSlot>();

            // Предметы из основного инвентаря
            for (int i = 0; i < mainInventory.GetSize(); i++)
            {
                var item = mainInventory.GetItem(i);
                if (item != null && !item.IsEmpty())
                {
                    items.Add(new ItemSlot { Item = item, Slot = i, Inventory = "main" });
                }
            }

            // Предметы из расширенного инвентаря
            for (int i = 0; i < extendedInventory.GetSize(); i++)
            {
                var item = extendedInventory.GetItem(i);
                if (item != null && !item.IsEmpty())
                {
                    items.Add(new ItemSlot { Item = item, Slot = i, Inventory = "extended" });
                }
            }

            return items;
        }

        /// <summary>
        /// Очистка инвентарей
        /// </summary>
        private void ClearInventory(IInventory mainInventory, ExtendedInventory extendedInventory)
        {
            for (int i = 0; i < mainInventory.GetSize(); i++)
            {
                mainInventory.SetItem(i, null);
            }

            for (int i = 0; i < extendedInventory.GetSize(); i++)
            {
                extendedInventory.SetItem(i, null);
            }
        }

        /// <summary>
        /// Заполнение инвентарей отсортированными предметами
        /// </summary>
        private void FillInventory(IInventory mainInventory, ExtendedInventory extendedInventory, List<ItemSlot> sortedItems)
        {
            int mainIndex = 0;
            int extendedIndex = 0;

            foreach (var itemSlot in sortedItems)
            {
                if (mainIndex < mainInventory.GetSize())
                {
                    mainInventory.SetItem(mainIndex++, itemSlot.Item);
                }
                else if (extendedIndex < extendedInventory.GetSize())
                {
                    extendedInventory.SetItem(extendedIndex++, itemSlot.Item);
                }
            }
        }

        /// <summary>
        /// Складывание предмета в расширенный инвентарь
        /// </summary>
        private int StackItem(ExtendedInventory extendedInventory, IItemStack item)
        {
            var itemId = item.GetIdentifier();
            var totalCount = item.GetCount();
            var stackedAmount = 0;

            for (int i = 0; i < extendedInventory.GetSize(); i++)
            {
                var existingItem = extendedInventory.GetItem(i);
                if (existingItem != null && !existingItem.IsEmpty() && 
                    existingItem.GetIdentifier() == itemId)
                {
                    var maxStack = existingItem.GetMaxStackSize();
                    var currentCount = existingItem.GetCount();
                    var canAdd = Math.Min(maxStack - currentCount, totalCount - stackedAmount);

                    if (canAdd > 0)
                    {
                        existingItem.SetCount(currentCount + canAdd);
                        stackedAmount += canAdd;

                        if (stackedAmount >= totalCount)
                            break;
                    }
                }
            }

            // Если остались предметы, ищем пустые слоты
            if (stackedAmount < totalCount)
            {
                for (int i = 0; i < extendedInventory.GetSize(); i++)
                {
                    var existingItem = extendedInventory.GetItem(i);
                    if (existingItem == null || existingItem.IsEmpty())
                    {
                        var newItem = item.Copy();
                        newItem.SetCount(totalCount - stackedAmount);
                        extendedInventory.SetItem(i, newItem);
                        stackedAmount = totalCount;
                        break;
                    }
                }
            }

            return stackedAmount;
        }

        /// <summary>
        /// Автоматическое перемещение в расширенный инвентарь
        /// </summary>
        private void AutoMoveToExtendedInventory(IPlayer player, IItemStack item)
        {
            var playerId = player.GetUniqueId();
            if (!_extendedInventories.TryGetValue(playerId, out var extendedInv))
                return;

            var inventory = player.GetInventory();
            
            // Проверяем, заполнен ли основной инвентарь
            bool isMainInventoryFull = true;
            for (int i = 0; i < inventory.GetSize(); i++)
            {
                var invItem = inventory.GetItem(i);
                if (invItem == null || invItem.IsEmpty())
                {
                    isMainInventoryFull = false;
                    break;
                }
            }

            if (isMainInventoryFull)
            {
                StackItem(extendedInv, item);
            }
        }

        /// <summary>
        /// Настройка фильтрации предметов
        /// </summary>
        private void SetupItemFiltering(IPlayer player)
        {
            // Создаем стандартные фильтры
            if (!_itemFilters.ContainsKey("tools"))
            {
                CreateItemFilter("tools", new List<string>
                {
                    "hytale:pickaxe", "hytale:axe", "hytale:shovel", 
                    "hytale:sword", "hytale:bow"
                });
            }

            if (!_itemFilters.ContainsKey("blocks"))
            {
                CreateItemFilter("blocks", new List<string>
                {
                    "hytale:stone", "hytale:dirt", "hytale:wood_plank",
                    "hytale:cobblestone", "hytale:glass"
                });
            }
        }

        /// <summary>
        /// Применение фильтрации предметов
        /// </summary>
        private void ApplyItemFiltering(InventoryMoveItemEvent e)
        {
            var itemId = e.Item.GetIdentifier();
            var activeFilter = GetActiveFilter(e.Player);

            if (activeFilter != null && !activeFilter.AllowedItems.Contains(itemId))
            {
                e.IsCancelled = true;
                _logger.LogDebug("Предмет {ItemId} заблокирован фильтром {FilterName}", 
                    itemId, activeFilter.Name);
            }
        }

        /// <summary>
        /// Получение активного фильтра
        /// </summary>
        private ItemFilter GetActiveFilter(IPlayer player)
        {
            // Здесь можно добавить логику выбора активного фильтра
            // Например, на основе настроек игрока или контекста
            return _itemFilters.Values.FirstOrDefault(f => f.IsEnabled);
        }

        /// <summary>
        /// Получение типа предмета
        /// </summary>
        private string GetItemType(string itemId)
        {
            if (itemId.Contains("tool") || itemId.Contains("pickaxe") || itemId.Contains("axe"))
                return "tools";
            if (itemId.Contains("block") || itemId.Contains("stone") || itemId.Contains("wood"))
                return "blocks";
            if (itemId.Contains("food") || itemId.Contains("bread") || itemId.Contains("meat"))
                return "food";
            if (itemId.Contains("ore") || itemId.Contains("ingot"))
                return "materials";
            
            return "misc";
        }

        /// <summary>
        /// Сохранение данных инвентаря
        /// </summary>
        private void SaveInventoryData(string playerId)
        {
            if (_extendedInventories.TryGetValue(playerId, out var inventory))
            {
                // Здесь можно добавить логику сохранения в файл или базу данных
                _logger.LogDebug("Данные инвентаря для игрока {PlayerId} готовы к сохранению", playerId);
            }
        }
    }

    /// <summary>
    /// Расширенный инвентарь
    /// </summary>
    public class ExtendedInventory
    {
        private readonly IItemStack[] _items;

        public ExtendedInventory(int size)
        {
            _items = new IItemStack[size];
        }

        public int GetSize() => _items.Length;

        public IItemStack GetItem(int slot)
        {
            if (slot < 0 || slot >= _items.Length)
                return null;
            
            return _items[slot];
        }

        public void SetItem(int slot, IItemStack item)
        {
            if (slot >= 0 && slot < _items.Length)
            {
                _items[slot] = item;
            }
        }
    }

    /// <summary>
    /// Слот предмета
    /// </summary>
    public class ItemSlot
    {
        public IItemStack Item { get; set; }
        public int Slot { get; set; }
        public string Inventory { get; set; }
    }

    /// <summary>
    /// Фильтр предметов
    /// </summary>
    public class ItemFilter
    {
        public string Name { get; set; }
        public List<string> AllowedItems { get; set; }
        public bool IsEnabled { get; set; }
    }
}
