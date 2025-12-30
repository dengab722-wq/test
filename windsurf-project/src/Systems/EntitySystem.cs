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
    /// Система управления сущностями
    /// </summary>
    public class EntitySystem : ModSystemBase
    {
        private readonly Dictionary<string, EntityAI> _entityAIs;
        private readonly Dictionary<string, MobBehavior> _mobBehaviors;
        private readonly ILogger<EntitySystem> _logger;
        private readonly ModConfiguration _config;
        private readonly Random _random;

        public override string Name => "Entity System";

        public EntitySystem(ILogger<EntitySystem> logger, ModConfiguration config)
        {
            _logger = logger;
            _config = config;
            _entityAIs = new Dictionary<string, EntityAI>();
            _mobBehaviors = new Dictionary<string, MobBehavior>();
            _random = new Random();
        }

        protected override void OnInitialize()
        {
            // Подписка на события
            var eventManager = _serviceProvider.GetService<EventManager>();
            eventManager?.Subscribe<EntitySpawnEvent>(OnEntitySpawn);
            eventManager?.Subscribe<EntityDamageEvent>(OnEntityDamage);
            eventManager?.Subscribe<EntityHealEvent>(OnEntityHeal);
            eventManager?.Subscribe<ServerTickEvent>(OnServerTick);

            // Регистрация ИИ и поведений
            RegisterEntityAIs();
            RegisterMobBehaviors();

            _logger.LogInformation("Система сущностей инициализирована");
        }

        protected override void OnUpdate(float deltaTime)
        {
            // Обновление всех ИИ сущностей
            foreach (var ai in _entityAIs.Values)
            {
                ai.Update(deltaTime);
            }
        }

        /// <summary>
        /// Обработчик спавна сущности
        /// </summary>
        private void OnEntitySpawn(EntitySpawnEvent e)
        {
            var entityType = e.EntityType;
            
            if (_entityAIs.TryGetValue(entityType, out var ai))
            {
                ai.Initialize(e.Entity, _serviceProvider);
                _logger.LogDebug("ИИ для сущности {EntityType} инициализирован", entityType);
            }

            if (_mobBehaviors.TryGetValue(entityType, out var behavior))
            {
                behavior.ApplyBehavior(e.Entity, _config.Entities.MobDifficultyMultiplier);
                _logger.LogDebug("Поведение для моба {EntityType} применено", entityType);
            }
        }

        /// <summary>
        /// Обработчик урона сущности
        /// </summary>
        private void OnEntityDamage(EntityDamageEvent e)
        {
            var entity = e.Entity;
            
            // Применение множителя сложности
            e.FinalDamage = (int)(e.Damage * _config.Entities.MobDifficultyMultiplier);

            // Уведомление ИИ об уроне
            if (_entityAIs.TryGetValue(entity.GetType().Name, out var ai))
            {
                ai.OnDamaged(e.DamageSource, e.FinalDamage);
            }
        }

        /// <summary>
        /// Обработчик лечения сущности
        /// </summary>
        private void OnEntityHeal(EntityHealEvent e)
        {
            var entity = e.Entity;
            
            // Уведомление ИИ о лечении
            if (_entityAIs.TryGetValue(entity.GetType().Name, out var ai))
            {
                ai.OnHealed(e.FinalHealAmount);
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
        /// Регистрация ИИ сущностей
        /// </summary>
        private void RegisterEntityAIs()
        {
            // ИИ для технических роботов
            _entityAIs["technical_mod:robot_miner"] = new RobotMinerAI();
            _entityAIs["technical_mod:robot_guard"] = new RobotGuardAI();
            _entityAIs["technical_mod:robot_crafter"] = new RobotCrafterAI();

            // ИИ для энергетических существ
            _entityAIs["technical_mod:energy_elemental"] = new EnergyElementalAI();
            _entityAIs["technical_mod:lightning_wisp"] = new LightningWispAI();

            // ИИ для мутантов
            _entityAIs["technical_mod:radioactive_spider"] = new RadioactiveSpiderAI();
            _entityAIs["technical_mod:toxic_slime"] = new ToxicSlimeAI();
        }

        /// <summary>
        /// Регистрация поведений мобов
        /// </summary>
        private void RegisterMobBehaviors()
        {
            // Поведение технических мобов
            _mobBehaviors["technical_mod:robot_miner"] = new MobBehavior
            {
                Health = 100,
                Damage = 15,
                Speed = 0.8f,
                AttackRange = 2.0f,
                SightRange = 16.0f,
                IsHostile = false,
                Drops = new List<string> { "technical_mod:iron_gear", "technical_mod:copper_wire" }
            };

            _mobBehaviors["technical_mod:robot_guard"] = new MobBehavior
            {
                Health = 150,
                Damage = 25,
                Speed = 1.0f,
                AttackRange = 3.0f,
                SightRange = 20.0f,
                IsHostile = true,
                Drops = new List<string> { "technical_mod:steel_plate", "technical_mod:energy_core" }
            };

            // Поведение энергетических существ
            _mobBehaviors["technical_mod:energy_elemental"] = new MobBehavior
            {
                Health = 80,
                Damage = 20,
                Speed = 1.2f,
                AttackRange = 8.0f,
                SightRange = 24.0f,
                IsHostile = true,
                Drops = new List<string> { "technical_mod:energy_crystal", "technical_mod:plasma_core" }
            };

            // Поведение мутантов
            _mobBehaviors["technical_mod:radioactive_spider"] = new MobBehavior
            {
                Health = 60,
                Damage = 18,
                Speed = 1.5f,
                AttackRange = 1.5f,
                SightRange = 12.0f,
                IsHostile = true,
                Drops = new List<string> { "technical_mod:radioactive_flesh", "technical_mod:venom_sac" }
            };
        }

        /// <summary>
        /// Создание кастомной сущности
        /// </summary>
        public IEntity CreateCustomEntity(string entityType, IPosition position)
        {
            var world = position.GetWorld();
            var entity = world.SpawnEntity(entityType, position);
            
            if (entity != null)
            {
                // Применение кастомных свойств
                if (_mobBehaviors.TryGetValue(entityType, out var behavior))
                {
                    ApplyCustomProperties(entity, behavior);
                }
            }

            return entity;
        }

        /// <summary>
        /// Применение кастомных свойств к сущности
        /// </summary>
        private void ApplyCustomProperties(IEntity entity, MobBehavior behavior)
        {
            // Установка здоровья
            entity.SetMaxHealth(behavior.Health);
            entity.SetHealth(behavior.Health);

            // Установка урона
            entity.SetAttackDamage(behavior.Damage);

            // Установка скорости
            entity.SetMovementSpeed(behavior.Speed);

            // Установка параметров атаки
            entity.SetAttackRange(behavior.AttackRange);
            entity.SetSightRange(behavior.SightRange);

            // Установка враждебности
            entity.SetHostile(behavior.IsHostile);
        }

        /// <summary>
        /// Получение информации о сущности
        /// </summary>
        public EntityInfo GetEntityInfo(IEntity entity)
        {
            var entityType = entity.GetType().Name;
            var info = new EntityInfo
            {
                EntityType = entityType,
                Health = entity.GetHealth(),
                MaxHealth = entity.GetMaxHealth(),
                Position = entity.GetPosition(),
                HasAI = _entityAIs.ContainsKey(entityType)
            };

            if (_mobBehaviors.TryGetValue(entityType, out var behavior))
            {
                info.Damage = behavior.Damage;
                info.Speed = behavior.Speed;
                info.IsHostile = behavior.IsHostile;
                info.Drops = behavior.Drops?.ToList() ?? new List<string>();
            }

            return info;
        }

        /// <summary>
        /// Получение списка всех зарегистрированных сущностей
        /// </summary>
        public List<string> GetRegisteredEntities()
        {
            return _entityAIs.Keys.Union(_mobBehaviors.Keys).ToList();
        }
    }

    /// <summary>
    /// Базовый класс ИИ сущности
    /// </summary>
    public abstract class EntityAI
    {
        protected IEntity _entity;
        protected IServiceProvider _serviceProvider;
        protected ILogger<EntityAI> _logger;
        protected float _updateTimer;
        protected const float UPDATE_INTERVAL = 0.5f;

        public virtual void Initialize(IEntity entity, IServiceProvider serviceProvider)
        {
            _entity = entity;
            _serviceProvider = serviceProvider;
            _logger = serviceProvider.GetService<ILogger<EntityAI>>();
            OnInitialize();
        }

        public virtual void Update(float deltaTime)
        {
            _updateTimer += deltaTime;
            if (_updateTimer >= UPDATE_INTERVAL)
            {
                OnUpdate();
                _updateTimer = 0;
            }
        }

        public virtual void OnDamaged(IDamageSource damageSource, float damage)
        {
            OnDamaged();
        }

        public virtual void OnHealed(float healAmount)
        {
            OnHealed();
        }

        protected virtual void OnInitialize() { }
        protected virtual void OnUpdate() { }
        protected virtual void OnDamaged() { }
        protected virtual void OnHealed() { }
    }

    /// <summary>
    /// ИИ робота-шахтера
    /// </summary>
    public class RobotMinerAI : EntityAI
    {
        private IPosition _targetPosition;
        private bool _isMining;

        protected override void OnInitialize()
        {
            _isMining = false;
        }

        protected override void OnUpdate()
        {
            if (!_isMining)
            {
                FindMiningTarget();
            }
            else
            {
                PerformMining();
            }
        }

        private void FindMiningTarget()
        {
            // Поиск блоков для добычи
            var position = _entity.GetPosition();
            var world = position.GetWorld();
            
            for (int x = -8; x <= 8; x++)
            {
                for (int y = -4; y <= 4; y++)
                {
                    for (int z = -8; z <= 8; z++)
                    {
                        var checkPos = world.CreatePosition(
                            position.GetX() + x,
                            position.GetY() + y,
                            position.GetZ() + z
                        );
                        
                        var block = world.GetBlock(checkPos);
                        if (block != null && IsOreBlock(block.GetIdentifier()))
                        {
                            _targetPosition = checkPos;
                            _isMining = true;
                            return;
                        }
                    }
                }
            }
        }

        private void PerformMining()
        {
            if (_targetPosition == null)
            {
                _isMining = false;
                return;
            }

            var position = _entity.GetPosition();
            var distance = position.GetDistance(_targetPosition);

            if (distance > 2.0f)
            {
                // Движение к цели
                MoveTowards(_targetPosition);
            }
            else
            {
                // Добыча блока
                MineBlock(_targetPosition);
                _isMining = false;
                _targetPosition = null;
            }
        }

        private bool IsOreBlock(string blockId)
        {
            return blockId.Contains("_ore") || 
                   blockId.Contains("stone") || 
                   blockId.Contains("coal");
        }

        private void MoveTowards(IPosition target)
        {
            var direction = target.Subtract(_entity.GetPosition()).Normalize();
            _entity.SetVelocity(direction.Multiply(2.0f));
        }

        private void MineBlock(IPosition position)
        {
            var world = position.GetWorld();
            world.BreakBlock(position);
            
            // Добавление добытого материала в инвентарь робота
            // Здесь должна быть логика добавления предметов
        }
    }

    /// <summary>
    /// ИИ робота-охранника
    /// </summary>
    public class RobotGuardAI : EntityAI
    {
        private IEntity _target;
        private float _attackCooldown;

        protected override void OnUpdate()
        {
            if (_target == null || !_target.IsValid())
            {
                FindTarget();
            }
            else
            {
                AttackTarget();
            }
        }

        private void FindTarget()
        {
            var position = _entity.GetPosition();
            var world = position.GetWorld();
            
            // Поиск враждебных сущностей в радиусе видимости
            var entities = world.GetEntitiesInRange(position, 20.0f);
            
            foreach (var entity in entities)
            {
                if (entity != _entity && IsHostileEntity(entity))
                {
                    _target = entity;
                    return;
                }
            }
        }

        private void AttackTarget()
        {
            if (_attackCooldown > 0)
            {
                _attackCooldown -= 0.5f;
                return;
            }

            var position = _entity.GetPosition();
            var targetPosition = _target.GetPosition();
            var distance = position.GetDistance(targetPosition);

            if (distance > 3.0f)
            {
                // Преследование цели
                MoveTowards(targetPosition);
            }
            else
            {
                // Атака
                _entity.Attack(_target);
                _attackCooldown = 1.0f;
            }
        }

        private bool IsHostileEntity(IEntity entity)
        {
            // Проверка, является ли сущность враждебной
            return entity.IsHostile() || entity.GetType().Name.Contains("monster");
        }

        private void MoveTowards(IPosition target)
        {
            var direction = target.Subtract(_entity.GetPosition()).Normalize();
            _entity.SetVelocity(direction.Multiply(3.0f));
        }
    }

    /// <summary>
    /// ИИ робота-крафтера
    /// </summary>
    public class RobotCrafterAI : EntityAI
    {
        private List<string> _craftingQueue;
        private bool _isCrafting;
        private float _craftingProgress;

        protected override void OnInitialize()
        {
            _craftingQueue = new List<string>();
            _isCrafting = false;
            _craftingProgress = 0;
        }

        protected override void OnUpdate()
        {
            if (!_isCrafting && _craftingQueue.Count > 0)
            {
                StartCrafting();
            }
            else if (_isCrafting)
            {
                UpdateCrafting();
            }
        }

        private void StartCrafting()
        {
            if (_craftingQueue.Count == 0) return;

            var recipe = _craftingQueue[0];
            _isCrafting = true;
            _craftingProgress = 0;

            _logger?.LogDebug("Робот начинает крафт: {Recipe}", recipe);
        }

        private void UpdateCrafting()
        {
            _craftingProgress += 0.5f;

            if (_craftingProgress >= 5.0f) // 5 секунд на крафт
            {
                CompleteCrafting();
            }
        }

        private void CompleteCrafting()
        {
            if (_craftingQueue.Count > 0)
            {
                var recipe = _craftingQueue[0];
                _craftingQueue.RemoveAt(0);

                // Создание предмета
                // Здесь должна быть логика создания предмета
                
                _logger?.LogDebug("Робот завершил крафт: {Recipe}", recipe);
            }

            _isCrafting = false;
            _craftingProgress = 0;
        }

        public void AddToCraftingQueue(string recipe)
        {
            _craftingQueue.Add(recipe);
        }
    }

    /// <summary>
    /// ИИ энергетического элементаля
    /// </summary>
    public class EnergyElementalAI : EntityAI
    {
        private float _energyLevel;
        private IEntity _target;

        protected override void OnInitialize()
        {
            _energyLevel = 100.0f;
        }

        protected override void OnUpdate()
        {
            _energyLevel = Math.Max(0, _energyLevel - 0.1f);

            if (_target == null || !_target.IsValid())
            {
                FindTarget();
            }
            else
            {
                PerformEnergyAttack();
            }
        }

        private void FindTarget()
        {
            var position = _entity.GetPosition();
            var world = position.GetWorld();
            
            var entities = world.GetEntitiesInRange(position, 24.0f);
            
            foreach (var entity in entities)
            {
                if (entity != _entity && entity.GetType().Name.Contains("Player"))
                {
                    _target = entity;
                    return;
                }
            }
        }

        private void PerformEnergyAttack()
        {
            if (_energyLevel < 20.0f) return;

            var position = _entity.GetPosition();
            var targetPosition = _target.GetPosition();
            var distance = position.GetDistance(targetPosition);

            if (distance <= 8.0f)
            {
                // Энергетическая атака
                _target.Damage(20.0f);
                _energyLevel -= 20.0f;

                // Создание эффекта молнии
                CreateLightningEffect(position, targetPosition);
            }
        }

        private void CreateLightningEffect(IPosition start, IPosition end)
        {
            // Здесь должна быть логика создания эффекта молнии
            _logger?.LogDebug("Создан эффект молнии между {Start} и {End}", start, end);
        }
    }

    /// <summary>
    /// ИИ светящегося огонька
    /// </summary>
    public class LightningWispAI : EntityAI
    {
        private float _glowIntensity;
        private IPosition _wanderTarget;

        protected override void OnInitialize()
        {
            _glowIntensity = 1.0f;
        }

        protected override void OnUpdate()
        {
            UpdateGlow();
            Wander();
        }

        private void UpdateGlow()
        {
            _glowIntensity = 0.5f + 0.5f * (float)Math.Sin(DateTime.Now.TimeOfDay.TotalSeconds);
            _entity.SetGlowIntensity(_glowIntensity);
        }

        private void Wander()
        {
            if (_wanderTarget == null || _entity.GetPosition().GetDistance(_wanderTarget) < 1.0f)
            {
                // Выбор новой цели для блуждания
                var position = _entity.GetPosition();
                var world = position.GetWorld();
                var random = new Random();
                
                _wanderTarget = world.CreatePosition(
                    position.GetX() + random.Next(-10, 11),
                    position.GetY() + random.Next(-3, 4),
                    position.GetZ() + random.Next(-10, 11)
                );
            }

            MoveTowards(_wanderTarget);
        }

        private void MoveTowards(IPosition target)
        {
            var direction = target.Subtract(_entity.GetPosition()).Normalize();
            _entity.SetVelocity(direction.Multiply(1.5f));
        }
    }

    /// <summary>
    /// ИИ радиоактивного паука
    /// </summary>
    public class RadioactiveSpiderAI : EntityAI
    {
        private IEntity _target;
        private float _poisonCooldown;

        protected override void OnUpdate()
        {
            if (_target == null || !_target.IsValid())
            {
                FindTarget();
            }
            else
            {
                HuntTarget();
            }
        }

        private void FindTarget()
        {
            var position = _entity.GetPosition();
            var world = position.GetWorld();
            
            var entities = world.GetEntitiesInRange(position, 12.0f);
            
            foreach (var entity in entities)
            {
                if (entity != _entity && entity.GetType().Name.Contains("Player"))
                {
                    _target = entity;
                    return;
                }
            }
        }

        private void HuntTarget()
        {
            var position = _entity.GetPosition();
            var targetPosition = _target.GetPosition();
            var distance = position.GetDistance(targetPosition);

            if (distance > 1.5f)
            {
                // Преследование
                MoveTowards(targetPosition);
            }
            else
            {
                // Атака с ядом
                AttackWithPoison();
            }
        }

        private void MoveTowards(IPosition target)
        {
            var direction = target.Subtract(_entity.GetPosition()).Normalize();
            _entity.SetVelocity(direction.Multiply(1.5f));
        }

        private void AttackWithPoison()
        {
            if (_poisonCooldown > 0)
            {
                _poisonCooldown -= 0.5f;
                return;
            }

            _entity.Attack(_target);
            ApplyPoisonEffect(_target);
            _poisonCooldown = 2.0f;
        }

        private void ApplyPoisonEffect(IEntity target)
        {
            // Здесь должна быть логика применения эффекта яда
            _logger?.LogDebug("Эффект яда применен к цели");
        }
    }

    /// <summary>
    /// ИИ токсичного слизня
    /// </summary>
    public class ToxicSlimeAI : EntityAI
    {
        private float _size;
        private IEntity _target;

        protected override void OnInitialize()
        {
            _size = 1.0f;
        }

        protected override void OnUpdate()
        {
            UpdateSize();
            if (_target == null || !_target.IsValid())
            {
                FindTarget();
            }
            else
            {
                SlimeAttack();
            }
        }

        private void UpdateSize()
        {
            // Изменение размера в зависимости от здоровья
            var healthPercent = _entity.GetHealth() / _entity.GetMaxHealth();
            _size = 0.5f + healthPercent * 0.5f;
            _entity.SetScale(_size);
        }

        private void FindTarget()
        {
            var position = _entity.GetPosition();
            var world = position.GetWorld();
            
            var entities = world.GetEntitiesInRange(position, 8.0f);
            
            foreach (var entity in entities)
            {
                if (entity != _entity && entity.GetType().Name.Contains("Player"))
                {
                    _target = entity;
                    return;
                }
            }
        }

        private void SlimeAttack()
        {
            var position = _entity.GetPosition();
            var targetPosition = _target.GetPosition();
            var distance = position.GetDistance(targetPosition);

            if (distance > 2.0f)
            {
                MoveTowards(targetPosition);
            }
            else
            {
                // Прыжок и атака
                JumpAttack();
            }
        }

        private void MoveTowards(IPosition target)
        {
            var direction = target.Subtract(_entity.GetPosition()).Normalize();
            _entity.SetVelocity(direction.Multiply(1.0f));
        }

        private void JumpAttack()
        {
            // Прыжок
            var velocity = _entity.GetVelocity();
            velocity.SetY(3.0f);
            _entity.SetVelocity(velocity);

            // Атака при приземлении
            _entity.Attack(_target);
            CreateToxicCloud(_entity.GetPosition());
        }

        private void CreateToxicCloud(IPosition position)
        {
            // Здесь должна быть логика создания токсичного облака
            _logger?.LogDebug("Создано токсичное облако на позиции {Position}", position);
        }
    }

    /// <summary>
    /// Поведение моба
    /// </summary>
    public class MobBehavior
    {
        public int Health { get; set; }
        public int Damage { get; set; }
        public float Speed { get; set; }
        public float AttackRange { get; set; }
        public float SightRange { get; set; }
        public bool IsHostile { get; set; }
        public List<string> Drops { get; set; }
    }

    /// <summary>
    /// Информация о сущности
    /// </summary>
    public class EntityInfo
    {
        public string EntityType { get; set; }
        public float Health { get; set; }
        public float MaxHealth { get; set; }
        public IPosition Position { get; set; }
        public int Damage { get; set; }
        public float Speed { get; set; }
        public bool IsHostile { get; set; }
        public bool HasAI { get; set; }
        public List<string> Drops { get; set; }
    }
}
