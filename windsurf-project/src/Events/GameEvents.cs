using Hytale.Modding.API;

namespace TechnicalMod.Events
{
    /// <summary>
    /// События игры
    /// </summary>

    [CancelableEvent]
    public class EntitySpawnEvent : EventBase
    {
        public IEntity Entity { get; set; }
        public IWorld World { get; set; }
        public IPosition Position { get; set; }
        public string EntityType { get; set; }
    }

    [CancelableEvent]
    public class BlockBreakEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IWorld World { get; set; }
        public IPosition Position { get; set; }
        public IBlock Block { get; set; }
        public IItemStack Tool { get; set; }
    }

    [CancelableEvent]
    public class BlockPlaceEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IWorld World { get; set; }
        public IPosition Position { get; set; }
        public IBlock Block { get; set; }
        public IItemStack Item { get; set; }
    }

    [CancelableEvent]
    public class ItemCraftEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IRecipe Recipe { get; set; }
        public IItemStack Result { get; set; }
        public int CraftAmount { get; set; }
    }

    [CancelableEvent]
    public class ItemUseEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IItemStack Item { get; set; }
        public IWorld World { get; set; }
        public IPosition TargetPosition { get; set; }
    }

    public class PlayerJoinEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public string JoinMessage { get; set; }
    }

    public class PlayerLeaveEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public string LeaveMessage { get; set; }
    }

    public class PlayerDeathEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IDamageSource DamageSource { get; set; }
        public string DeathMessage { get; set; }
    }

    public class PlayerRespawnEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IPosition RespawnPosition { get; set; }
        public bool IsBedSpawn { get; set; }
    }

    public class WorldLoadEvent : EventBase
    {
        public IWorld World { get; set; }
        public string WorldName { get; set; }
    }

    public class WorldUnloadEvent : EventBase
    {
        public IWorld World { get; set; }
        public string WorldName { get; set; }
    }

    public class ChunkLoadEvent : EventBase
    {
        public IWorld World { get; set; }
        public IChunk Chunk { get; set; }
        public IPosition ChunkPosition { get; set; }
    }

    public class ChunkUnloadEvent : EventBase
    {
        public IWorld World { get; set; }
        public IChunk Chunk { get; set; }
        public IPosition ChunkPosition { get; set; }
    }

    [CancelableEvent]
    public class EntityDamageEvent : EventBase
    {
        public IEntity Entity { get; set; }
        public IDamageSource DamageSource { get; set; }
        public float Damage { get; set; }
        public float FinalDamage { get; set; }
    }

    [CancelableEvent]
    public class EntityHealEvent : EventBase
    {
        public IEntity Entity { get; set; }
        public float HealAmount { get; set; }
        public float FinalHealAmount { get; set; }
    }

    public class InventoryOpenEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IInventory Inventory { get; set; }
        public string InventoryType { get; set; }
    }

    public class InventoryCloseEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IInventory Inventory { get; set; }
        public string InventoryType { get; set; }
    }

    [CancelableEvent]
    public class InventoryMoveItemEvent : EventBase
    {
        public IPlayer Player { get; set; }
        public IItemStack Item { get; set; }
        public int FromSlot { get; set; }
        public int ToSlot { get; set; }
        public IInventory FromInventory { get; set; }
        public IInventory ToInventory { get; set; }
    }

    public class ServerTickEvent : EventBase
    {
        public int Tick { get; set; }
        public float DeltaTime { get; set; }
    }

    public class ModLoadEvent : EventBase
    {
        public string ModId { get; set; }
        public string ModVersion { get; set; }
    }

    public class ModUnloadEvent : EventBase
    {
        public string ModId { get; set; }
        public string ModVersion { get; set; }
    }
}
