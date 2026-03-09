using IdleTD.Core;
using IdleTD.Economy;
using UnityEngine;

namespace IdleTD.Towers
{
    /// <summary>
    /// Coordinates tower upgrade and sell operations.
    /// Validates affordability, deducts Supplies, delegates to TowerBase and TowerPlacer.
    /// Per GDD: towers have infinite upgrade cap, sell refund is 75% of total invested.
    /// All costs and scaling come from Balance/towers.csv via TowerData.
    /// </summary>
    public class TowerUpgradeSystem : IService
    {
        public void Initialize() { }
        public void Shutdown() { }

        /// <summary>
        /// Checks whether a tower can be upgraded (tower exists, player can afford it).
        /// </summary>
        public UpgradeResult CanUpgrade(int towerId)
        {
            if (!ServiceLocator.TryGet<TowerPlacer>(out var placer))
                return UpgradeResult.SystemUnavailable;

            var tower = placer.GetTower(towerId);
            if (tower == null || tower.Data == null)
                return UpgradeResult.TowerNotFound;

            if (!ServiceLocator.TryGet<CurrencyManager>(out var currency))
                return UpgradeResult.SystemUnavailable;

            double cost = tower.NextUpgradeCost;
            if (!currency.CanAfford(CurrencyType.Supplies, cost))
                return UpgradeResult.CannotAfford;

            return UpgradeResult.Success;
        }

        /// <summary>
        /// Upgrades a tower by one level. Deducts Supplies and applies the upgrade.
        /// Returns the result of the operation.
        /// </summary>
        public UpgradeResult Upgrade(int towerId)
        {
            var result = CanUpgrade(towerId);
            if (result != UpgradeResult.Success)
                return result;

            var placer = ServiceLocator.Get<TowerPlacer>();
            var tower = placer.GetTower(towerId);
            var currency = ServiceLocator.Get<CurrencyManager>();

            double cost = tower.NextUpgradeCost;

            if (!currency.TrySpend(CurrencyType.Supplies, cost))
                return UpgradeResult.CannotAfford;

            if (!tower.Upgrade())
            {
                // Refund if upgrade fails unexpectedly
                currency.Add(CurrencyType.Supplies, cost);
                return UpgradeResult.UpgradeFailed;
            }

            return UpgradeResult.Success;
        }

        /// <summary>
        /// Sells a tower, refunding 75% of total invested Supplies (per GDD).
        /// Delegates to TowerPlacer.Sell() which handles grid cleanup, refund, and events.
        /// </summary>
        public bool Sell(int towerId)
        {
            if (!ServiceLocator.TryGet<TowerPlacer>(out var placer))
                return false;

            return placer.Sell(towerId);
        }

        /// <summary>
        /// Gets the Supplies cost for the next upgrade of a tower.
        /// Returns -1 if the tower is not found.
        /// </summary>
        public double GetUpgradeCost(int towerId)
        {
            if (!ServiceLocator.TryGet<TowerPlacer>(out var placer))
                return -1;

            var tower = placer.GetTower(towerId);
            if (tower == null) return -1;

            return tower.NextUpgradeCost;
        }

        /// <summary>
        /// Gets the Supplies refund amount if a tower were sold now.
        /// Returns -1 if the tower is not found.
        /// </summary>
        public double GetSellRefund(int towerId)
        {
            if (!ServiceLocator.TryGet<TowerPlacer>(out var placer))
                return -1;

            var tower = placer.GetTower(towerId);
            if (tower == null) return -1;

            return tower.SellRefund;
        }

        /// <summary>
        /// Returns a snapshot of a tower's current stats for UI display.
        /// Returns null if the tower is not found.
        /// </summary>
        public TowerStats GetTowerStats(int towerId)
        {
            if (!ServiceLocator.TryGet<TowerPlacer>(out var placer))
                return null;

            var tower = placer.GetTower(towerId);
            if (tower == null || tower.Data == null) return null;

            return new TowerStats
            {
                TowerId = tower.TowerId,
                TowerType = tower.TowerType,
                DisplayName = tower.Data.DisplayName,
                Level = tower.Level,
                Damage = tower.CurrentDamage,
                Range = tower.CurrentRange,
                FireRate = tower.CurrentFireRate,
                NextUpgradeCost = tower.NextUpgradeCost,
                SellRefund = tower.SellRefund,
                TotalInvested = tower.TotalInvested,
                NextDamage = tower.Data.GetDamageAtLevel(tower.Level + 1),
                NextRange = tower.Data.GetRangeAtLevel(tower.Level + 1),
                NextFireRate = tower.Data.GetFireRateAtLevel(tower.Level + 1)
            };
        }
    }

    /// <summary>
    /// Result of a tower upgrade attempt.
    /// </summary>
    public enum UpgradeResult
    {
        Success,
        TowerNotFound,
        CannotAfford,
        UpgradeFailed,
        SystemUnavailable
    }

    /// <summary>
    /// Snapshot of a tower's current and next-level stats for UI display.
    /// </summary>
    public class TowerStats
    {
        public int TowerId;
        public string TowerType;
        public string DisplayName;
        public int Level;
        public double Damage;
        public float Range;
        public float FireRate;
        public double NextUpgradeCost;
        public double SellRefund;
        public double TotalInvested;
        public double NextDamage;
        public float NextRange;
        public float NextFireRate;
    }
}
