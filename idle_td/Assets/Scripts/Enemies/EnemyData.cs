namespace IdleTD.Enemies
{
    /// <summary>
    /// Immutable data container for a zombie type, loaded from Balance/zombies.csv.
    /// Holds base stats that scale with wave number per GDD:
    /// HP scaling: base_hp × 1.05^(wave-1), boss gets 100× HP multiplier.
    /// Speed does not scale with wave.
    /// Coin reward does not scale with wave (bonus coins handled by WaveSpawner).
    /// </summary>
    public class EnemyData
    {
        public string EnemyId { get; }
        public string DisplayName { get; }
        public double BaseHp { get; }
        public float Speed { get; }
        public int CoinReward { get; }
        public float DamageToGate { get; }

        public EnemyData(string enemyId, string displayName, double baseHp, float speed, int coinReward, float damageToGate)
        {
            EnemyId = enemyId;
            DisplayName = displayName;
            BaseHp = baseHp;
            Speed = speed;
            CoinReward = coinReward;
            DamageToGate = damageToGate;
        }

        /// <summary>
        /// Calculates HP for this enemy type at a given wave.
        /// Per GDD: HP scales ×1.05 per wave (exponential).
        /// Wave 1 uses base HP as-is.
        /// </summary>
        public double GetHpAtWave(int wave)
        {
            if (wave <= 1) return BaseHp;
            return BaseHp * System.Math.Pow(1.05, wave - 1);
        }
    }
}
