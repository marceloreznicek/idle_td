namespace IdleTD.Core
{
    /// <summary>
    /// Marker interface for all game events published through the EventBus.
    /// All events must be structs implementing this interface.
    /// </summary>
    public interface IGameEvent { }

    // --- Economy Events ---

    public struct CurrencyChangedEvent : IGameEvent
    {
        public CurrencyType CurrencyType;
        public double PreviousAmount;
        public double NewAmount;
        public double Delta;
    }

    public struct InsufficientFundsEvent : IGameEvent
    {
        public CurrencyType CurrencyType;
        public double Requested;
        public double Available;
    }

    // --- Combat Events ---

    public struct EnemyKilledEvent : IGameEvent
    {
        public int EnemyId;
        public int CoinReward;
        public int WaveNumber;
    }

    public struct EnemyReachedGateEvent : IGameEvent
    {
        public int EnemyId;
        public float Damage;
    }

    public struct WaveStartedEvent : IGameEvent
    {
        public int WaveNumber;
        public int EnemyCount;
        public bool IsSpecialWave;
    }

    public struct WaveCompletedEvent : IGameEvent
    {
        public int WaveNumber;
        public int TotalCoinsEarned;
        public bool IsSpecialWave;
    }

    public struct WaveFailedEvent : IGameEvent
    {
        public int WaveNumber;
    }

    // --- Tower Events ---

    public struct TowerPlacedEvent : IGameEvent
    {
        public int TowerId;
        public string TowerType;
        public int GridX;
        public int GridY;
        public double SuppliesCost;
    }

    public struct TowerUpgradedEvent : IGameEvent
    {
        public int TowerId;
        public string TowerType;
        public int NewLevel;
        public double SuppliesCost;
    }

    public struct TowerSoldEvent : IGameEvent
    {
        public int TowerId;
        public string TowerType;
        public double RefundAmount;
    }

    // --- City / Building Events ---

    public struct BuildingUpgradedEvent : IGameEvent
    {
        public string BuildingId;
        public int NewLevel;
        public double CoinCost;
    }

    public struct BuildingUnlockedEvent : IGameEvent
    {
        public string BuildingId;
    }

    public struct SuppliesGeneratedEvent : IGameEvent
    {
        public double Amount;
        public bool IsOffline;
    }

    // --- Gate Events ---

    public struct GateDamagedEvent : IGameEvent
    {
        public float CurrentHP;
        public float MaxHP;
        public float Damage;
    }

    public struct GateDestroyedEvent : IGameEvent
    {
        public int WaveNumber;
    }

    public struct GateRepairedEvent : IGameEvent
    {
        public float CurrentHP;
        public float MaxHP;
        public float AmountHealed;
    }

    // --- Prestige Events ---

    public struct PrestigeTriggeredEvent : IGameEvent
    {
        public int PrestigeCount;
        public double MemoriesEarned;
        public int WaveReached;
    }

    public struct PrestigeMultiplierPurchasedEvent : IGameEvent
    {
        public string MultiplierId;
        public double MemoriesCost;
        public double NewMultiplierValue;
    }

    // --- Session Events ---

    public struct OfflineEarningsCalculatedEvent : IGameEvent
    {
        public double SuppliesEarned;
        public double SecondsElapsed;
    }

    public struct GameSavedEvent : IGameEvent { }

    public struct GameLoadedEvent : IGameEvent { }

    // --- CurrencyType enum (used by CurrencyChangedEvent) ---
    // Defined here so Core assembly has no dependency on Economy assembly for events.

    public enum CurrencyType
    {
        Coins,
        Supplies,
        Memories
    }
}
