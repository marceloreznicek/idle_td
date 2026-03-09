namespace IdleTD.Towers
{
    /// <summary>
    /// Immutable data container for a tower type's base stats,
    /// loaded from Balance/towers.csv. One instance per tower type.
    /// </summary>
    public class TowerData
    {
        public string TowerId { get; }
        public string DisplayName { get; }
        public double BaseCost { get; }
        public double BaseDamage { get; }
        public float BaseRange { get; }
        public float BaseFireRate { get; }
        public int UnlockWave { get; }
        public double UpgradeCostBase { get; }
        public float UpgradeCostScaling { get; }
        public float DamageScaling { get; }
        public float RangeScaling { get; }
        public float FireRateScaling { get; }
        public float SellRefundPct { get; }

        public TowerData(
            string towerId, string displayName,
            double baseCost, double baseDamage, float baseRange, float baseFireRate,
            int unlockWave, double upgradeCostBase, float upgradeCostScaling,
            float damageScaling, float rangeScaling, float fireRateScaling,
            float sellRefundPct)
        {
            TowerId = towerId;
            DisplayName = displayName;
            BaseCost = baseCost;
            BaseDamage = baseDamage;
            BaseRange = baseRange;
            BaseFireRate = baseFireRate;
            UnlockWave = unlockWave;
            UpgradeCostBase = upgradeCostBase;
            UpgradeCostScaling = upgradeCostScaling;
            DamageScaling = damageScaling;
            RangeScaling = rangeScaling;
            FireRateScaling = fireRateScaling;
            SellRefundPct = sellRefundPct;
        }

        /// <summary>
        /// Calculates damage at a given level: base_damage × damage_scaling^level.
        /// </summary>
        public double GetDamageAtLevel(int level)
        {
            if (level <= 1) return BaseDamage;
            return BaseDamage * System.Math.Pow(DamageScaling, level - 1);
        }

        /// <summary>
        /// Calculates range at a given level: base_range + range_scaling × (level - 1).
        /// </summary>
        public float GetRangeAtLevel(int level)
        {
            if (level <= 1) return BaseRange;
            return BaseRange + RangeScaling * (level - 1);
        }

        /// <summary>
        /// Calculates fire rate at a given level: base_fire_rate × fire_rate_scaling^(level-1).
        /// </summary>
        public float GetFireRateAtLevel(int level)
        {
            if (level <= 1) return BaseFireRate;
            return BaseFireRate * (float)System.Math.Pow(FireRateScaling, level - 1);
        }

        /// <summary>
        /// Calculates the Supplies cost to upgrade from currentLevel to currentLevel+1.
        /// Formula: upgrade_cost_base × upgrade_cost_scaling^currentLevel (per GDD: 1.5^level).
        /// </summary>
        public double GetUpgradeCost(int currentLevel)
        {
            return UpgradeCostBase * System.Math.Pow(UpgradeCostScaling, currentLevel);
        }

        /// <summary>
        /// Calculates the refund amount when selling a tower.
        /// Refund = totalInvested × sell_refund_pct (75% per GDD).
        /// </summary>
        public double GetSellRefund(double totalInvested)
        {
            return totalInvested * SellRefundPct;
        }
    }
}
