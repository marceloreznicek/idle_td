using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Towers
{
    /// <summary>
    /// Runtime representation of a placed tower on the grid.
    /// Holds current level, stats, grid position, and investment tracking.
    /// Immovable once placed, not targeted by zombies (per GDD).
    /// </summary>
    public class TowerBase : MonoBehaviour
    {
        private TowerData _data;
        private int _towerId;
        private int _gridX;
        private int _gridY;
        private int _level;
        private double _totalInvested;

        public TowerData Data => _data;
        public int TowerId => _towerId;
        public string TowerType => _data?.TowerId ?? "";
        public int GridX => _gridX;
        public int GridY => _gridY;
        public int Level => _level;
        public double TotalInvested => _totalInvested;

        public double CurrentDamage => _data?.GetDamageAtLevel(_level) ?? 0;
        public float CurrentRange => _data?.GetRangeAtLevel(_level) ?? 0;
        public float CurrentFireRate => _data?.GetFireRateAtLevel(_level) ?? 0;
        public double NextUpgradeCost => _data?.GetUpgradeCost(_level) ?? double.MaxValue;
        public double SellRefund => _data?.GetSellRefund(_totalInvested) ?? 0;

        /// <summary>
        /// Initializes the tower with its data, grid position, and a unique ID.
        /// Called by TowerPlacer after instantiation.
        /// </summary>
        public void Setup(TowerData data, int towerId, int gridX, int gridY)
        {
            _data = data;
            _towerId = towerId;
            _gridX = gridX;
            _gridY = gridY;
            _level = 1;
            _totalInvested = data.BaseCost;
        }

        /// <summary>
        /// Restores tower state from save data.
        /// </summary>
        public void RestoreState(TowerData data, int towerId, int gridX, int gridY, int level, double totalInvested)
        {
            _data = data;
            _towerId = towerId;
            _gridX = gridX;
            _gridY = gridY;
            _level = level;
            _totalInvested = totalInvested;
        }

        /// <summary>
        /// Upgrades the tower by one level, tracking the investment.
        /// Returns false if data is missing.
        /// The caller is responsible for checking affordability and deducting currency.
        /// </summary>
        public bool Upgrade()
        {
            if (_data == null) return false;

            double cost = _data.GetUpgradeCost(_level);
            _level++;
            _totalInvested += cost;

            EventBus.Publish(new TowerUpgradedEvent
            {
                TowerId = _towerId,
                TowerType = _data.TowerId,
                NewLevel = _level,
                SuppliesCost = cost
            });

            return true;
        }

        /// <summary>
        /// Returns save-compatible data for this tower.
        /// </summary>
        public TowerSaveData ToSaveData()
        {
            return new TowerSaveData
            {
                towerType = _data?.TowerId ?? "",
                gridX = _gridX,
                gridY = _gridY,
                level = _level,
                totalInvested = _totalInvested
            };
        }
    }
}
