using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Hytale.Modding.API;
using TechnicalMod.Core;
using TechnicalMod.Configuration;
using TechnicalMod.Events;

namespace TechnicalMod.Systems
{
    /// <summary>
    /// Система управления энергией для технического мода
    /// </summary>
    public class EnergySystem : ModSystemBase
    {
        private readonly ConcurrentDictionary<IPosition, EnergyNetwork> _energyNetworks;
        private readonly ConcurrentDictionary<IPosition, EnergyStorage> _energyStorages;
        private readonly ILogger<EnergySystem> _logger;
        private readonly ModConfiguration _config;

        public override string Name => "Energy System";

        public EnergySystem(ILogger<EnergySystem> logger, ModConfiguration config)
        {
            _logger = logger;
            _config = config;
            _energyNetworks = new ConcurrentDictionary<IPosition, EnergyNetwork>();
            _energyStorages = new ConcurrentDictionary<IPosition, EnergyStorage>();
        }

        protected override void OnInitialize()
        {
            // Подписка на события
            var eventManager = _serviceProvider.GetService<EventManager>();
            eventManager?.Subscribe<BlockPlaceEvent>(OnBlockPlace);
            eventManager?.Subscribe<BlockBreakEvent>(OnBlockBreak);
            eventManager?.Subscribe<ServerTickEvent>(OnServerTick);

            _logger.LogInformation("Энергетическая система инициализирована");
        }

        protected override void OnUpdate(float deltaTime)
        {
            ProcessEnergyNetworks(deltaTime);
            UpdateEnergyStorages(deltaTime);
        }

        /// <summary>
        /// Обработчик установки блока
        /// </summary>
        private void OnBlockPlace(BlockPlaceEvent e)
        {
            if (IsEnergyBlock(e.Block))
            {
                var storage = CreateEnergyStorage(e.Position, e.Block);
                _energyStorages.TryAdd(e.Position, storage);

                // Подключаем к существующей сети или создаем новую
                ConnectToNetwork(e.Position, storage);

                _logger.LogDebug("Энергетический блок установлен на позиции {Position}", e.Position);
            }
        }

        /// <summary>
        /// Обработчик разрушения блока
        /// </summary>
        private void OnBlockBreak(BlockBreakEvent e)
        {
            if (_energyStorages.TryRemove(e.Position, out var storage))
            {
                DisconnectFromNetwork(e.Position, storage);
                _logger.LogDebug("Энергетический блок удален с позиции {Position}", e.Position);
            }
        }

        /// <summary>
        /// Обработчик тика сервера
        /// </summary>
        private void OnServerTick(ServerTickEvent e)
        {
            Update(e.DeltaTime);
        }

        /// <summary>
        /// Обработка энергосетей
        /// </summary>
        private void ProcessEnergyNetworks(float deltaTime)
        {
            foreach (var network in _energyNetworks.Values)
            {
                network.Update(deltaTime);
            }
        }

        /// <summary>
        /// Обновление хранилищ энергии
        /// </summary>
        private void UpdateEnergyStorages(float deltaTime)
        {
            foreach (var storage in _energyStorages.Values)
            {
                storage.Update(deltaTime);
            }
        }

        /// <summary>
        /// Проверка, является ли блок энергетическим
        /// </summary>
        private bool IsEnergyBlock(IBlock block)
        {
            var blockId = block.GetIdentifier();
            return blockId.StartsWith("technical_mod:cable_") ||
                   blockId.StartsWith("technical_mod:machine_") ||
                   blockId.StartsWith("technical_mod:generator_") ||
                   blockId.StartsWith("technical_mod:battery_");
        }

        /// <summary>
        /// Создание хранилища энергии
        /// </summary>
        private EnergyStorage CreateEnergyStorage(IPosition position, IBlock block)
        {
            var blockId = block.GetIdentifier();
            var storage = new EnergyStorage();

            switch (blockId)
            {
                case var id when id.StartsWith("technical_mod:cable_"):
                    storage = new EnergyStorage
                    {
                        MaxEnergy = 1000,
                        CurrentEnergy = 1000,
                        TransferRate = _config.Energy.EnergyTransferRate,
                        CanReceive = true,
                        CanProvide = true
                    };
                    break;

                case var id when id.StartsWith("technical_mod:generator_"):
                    storage = new EnergyStorage
                    {
                        MaxEnergy = _config.Energy.MaxBlockEnergy,
                        CurrentEnergy = 0,
                        TransferRate = _config.Energy.EnergyTransferRate,
                        CanReceive = false,
                        CanProvide = true,
                        GenerationRate = GetGenerationRate(blockId)
                    };
                    break;

                case var id when id.StartsWith("technical_mod:machine_"):
                    storage = new EnergyStorage
                    {
                        MaxEnergy = _config.Energy.MaxBlockEnergy,
                        CurrentEnergy = 0,
                        TransferRate = _config.Energy.EnergyTransferRate,
                        CanReceive = true,
                        CanProvide = false,
                        ConsumptionRate = GetConsumptionRate(blockId)
                    };
                    break;

                case var id when id.StartsWith("technical_mod:battery_"):
                    storage = new EnergyStorage
                    {
                        MaxEnergy = _config.Energy.MaxBlockEnergy * 2,
                        CurrentEnergy = 0,
                        TransferRate = _config.Energy.EnergyTransferRate / 2,
                        CanReceive = true,
                        CanProvide = true
                    };
                    break;
            }

            storage.Position = position;
            storage.BlockType = blockId;
            return storage;
        }

        /// <summary>
        /// Подключение к энергосети
        /// </summary>
        private void ConnectToNetwork(IPosition position, EnergyStorage storage)
        {
            // Поиск соседних кабелей для подключения к сети
            var neighbors = GetNeighborPositions(position);
            
            foreach (var neighbor in neighbors)
            {
                if (_energyStorages.TryGetValue(neighbor, out var neighborStorage))
                {
                    var network = GetNetworkForStorage(neighborStorage);
                    if (network != null)
                    {
                        network.AddStorage(storage);
                        return;
                    }
                }
            }

            // Если сеть не найдена, создаем новую
            var newNetwork = new EnergyNetwork(_config.Energy);
            newNetwork.AddStorage(storage);
            _energyNetworks.TryAdd(position, newNetwork);
        }

        /// <summary>
        /// Отключение от энергосети
        /// </summary>
        private void DisconnectFromNetwork(IPosition position, EnergyStorage storage)
        {
            var network = GetNetworkForStorage(storage);
            if (network != null)
            {
                network.RemoveStorage(storage);
                
                // Удаляем пустые сети
                if (network.StorageCount == 0)
                {
                    _energyNetworks.TryRemove(position, out _);
                }
            }
        }

        /// <summary>
        /// Получение сети для хранилища
        /// </summary>
        private EnergyNetwork GetNetworkForStorage(EnergyStorage storage)
        {
            foreach (var network in _energyNetworks.Values)
            {
                if (network.ContainsStorage(storage))
                    return network;
            }
            return null;
        }

        /// <summary>
        /// Получение соседних позиций
        /// </summary>
        private List<IPosition> GetNeighborPositions(IPosition position)
        {
            var neighbors = new List<IPosition>();
            var directions = new[]
            {
                (1, 0, 0), (-1, 0, 0),
                (0, 1, 0), (0, -1, 0),
                (0, 0, 1), (0, 0, -1)
            };

            foreach (var (dx, dy, dz) in directions)
            {
                var neighborPos = position.Add(dx, dy, dz);
                neighbors.Add(neighborPos);
            }

            return neighbors;
        }

        /// <summary>
        /// Получение скорости генерации энергии
        /// </summary>
        private int GetGenerationRate(string blockId)
        {
            return blockId switch
            {
                "technical_mod:generator_solar" => 50,
                "technical_mod:generator_wind" => 30,
                "technical_mod:generator_water" => 80,
                "technical_mod:generator_lava" => 200,
                _ => 10
            };
        }

        /// <summary>
        /// Получение скорости потребления энергии
        /// </summary>
        private int GetConsumptionRate(string blockId)
        {
            return blockId switch
            {
                "technical_mod:machine_crafter" => 20,
                "technical_mod:machine_crusher" => 40,
                "technical_mod:machine_smelter" => 60,
                "technical_mod:machine_compressor" => 30,
                _ => 10
            };
        }

        /// <summary>
        /// Получение информации о сети
        /// </summary>
        public EnergyNetworkInfo GetNetworkInfo(IPosition position)
        {
            if (_energyStorages.TryGetValue(position, out var storage))
            {
                var network = GetNetworkForStorage(storage);
                if (network != null)
                {
                    return network.GetInfo();
                }
            }
            return null;
        }
    }

    /// <summary>
    /// Хранилище энергии
    /// </summary>
    public class EnergyStorage
    {
        public IPosition Position { get; set; }
        public string BlockType { get; set; }
        public int MaxEnergy { get; set; }
        public int CurrentEnergy { get; set; }
        public int TransferRate { get; set; }
        public bool CanReceive { get; set; }
        public bool CanProvide { get; set; }
        public int GenerationRate { get; set; }
        public int ConsumptionRate { get; set; }

        public float EnergyPercentage => MaxEnergy > 0 ? (float)CurrentEnergy / MaxEnergy : 0;

        public void Update(float deltaTime)
        {
            // Генерация энергии
            if (GenerationRate > 0)
            {
                CurrentEnergy = Math.Min(CurrentEnergy + (int)(GenerationRate * deltaTime), MaxEnergy);
            }

            // Потребление энергии
            if (ConsumptionRate > 0)
            {
                CurrentEnergy = Math.Max(CurrentEnergy - (int)(ConsumptionRate * deltaTime), 0);
            }
        }

        public bool CanTransfer(int amount)
        {
            return amount <= TransferRate && 
                   ((CanProvide && CurrentEnergy >= amount) || 
                    (CanReceive && CurrentEnergy + amount <= MaxEnergy));
        }

        public int Transfer(int amount, bool isOutput)
        {
            var actualAmount = Math.Min(amount, TransferRate);
            
            if (isOutput && CanProvide)
            {
                actualAmount = Math.Min(actualAmount, CurrentEnergy);
                CurrentEnergy -= actualAmount;
                return actualAmount;
            }
            else if (!isOutput && CanReceive)
            {
                actualAmount = Math.Min(actualAmount, MaxEnergy - CurrentEnergy);
                CurrentEnergy += actualAmount;
                return actualAmount;
            }
            
            return 0;
        }
    }

    /// <summary>
    /// Энергетическая сеть
    /// </summary>
    public class EnergyNetwork
    {
        private readonly List<EnergyStorage> _storages;
        private readonly EnergySettings _settings;

        public EnergyNetwork(EnergySettings settings)
        {
            _storages = new List<EnergyStorage>();
            _settings = settings;
        }

        public int StorageCount => _storages.Count;
        public int TotalEnergy => _storages.Sum(s => s.CurrentEnergy);
        public int MaxTotalEnergy => _storages.Sum(s => s.MaxEnergy);

        public void AddStorage(EnergyStorage storage)
        {
            if (!_storages.Contains(storage))
            {
                _storages.Add(storage);
            }
        }

        public void RemoveStorage(EnergyStorage storage)
        {
            _storages.Remove(storage);
        }

        public bool ContainsStorage(EnergyStorage storage)
        {
            return _storages.Contains(storage);
        }

        public void Update(float deltaTime)
        {
            // Распределение энергии между хранилищами
            BalanceEnergy();
        }

        private void BalanceEnergy()
        {
            var providers = _storages.Where(s => s.CanProvide && s.CurrentEnergy > 0).ToList();
            var receivers = _storages.Where(s => s.CanReceive && s.CurrentEnergy < s.MaxEnergy).ToList();

            if (!providers.Any() || !receivers.Any())
                return;

            foreach (var receiver in receivers)
            {
                var needed = receiver.MaxEnergy - receiver.CurrentEnergy;
                var transferAmount = Math.Min(needed, receiver.TransferRate);

                foreach (var provider in providers)
                {
                    if (transferAmount <= 0) break;

                    var available = Math.Min(provider.CurrentEnergy, provider.TransferRate);
                    var actualTransfer = Math.Min(transferAmount, available);

                    if (actualTransfer > 0)
                    {
                        // Применяем потери при передаче
                        var loss = (int)(actualTransfer * _settings.EnergyLossPercentage / 100);
                        var finalAmount = actualTransfer - loss;

                        provider.CurrentEnergy -= actualTransfer;
                        receiver.CurrentEnergy += finalAmount;
                        transferAmount -= finalAmount;
                    }
                }
            }
        }

        public EnergyNetworkInfo GetInfo()
        {
            return new EnergyNetworkInfo
            {
                StorageCount = StorageCount,
                TotalEnergy = TotalEnergy,
                MaxTotalEnergy = MaxTotalEnergy,
                EnergyPercentage = MaxTotalEnergy > 0 ? (float)TotalEnergy / MaxTotalEnergy : 0
            };
        }
    }

    /// <summary>
    /// Информация о энергосети
    /// </summary>
    public class EnergyNetworkInfo
    {
        public int StorageCount { get; set; }
        public int TotalEnergy { get; set; }
        public int MaxTotalEnergy { get; set; }
        public float EnergyPercentage { get; set; }
    }
}
