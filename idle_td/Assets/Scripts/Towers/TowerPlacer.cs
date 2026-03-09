using System;
using System.Collections.Generic;
using IdleTD.Core;
using IdleTD.Economy;
using UnityEngine;

namespace IdleTD.Towers
{
    /// <summary>
    /// Handles tower placement, selling, and tower type registry.
    /// Loads tower definitions from Balance/towers.csv.
    /// Validates placement (grid availability, affordability, path not blocked).
    /// Path validation is injected via delegate to avoid Towers→Enemies dependency.
    /// </summary>
    public class TowerPlacer : IService
    {
        private readonly Dictionary<string, TowerData> _towerTypes = new();
        private readonly Dictionary<int, TowerBase> _placedTowers = new();
        private int _nextTowerId;

        /// <summary>
        /// Optional path validation callback. Set by the game controller
        /// to check that a placement won't block all spawn-to-gate paths.
        /// If null, path validation is skipped.
        /// </summary>
        public Func<bool> PathValidator { get; set; }

        public IReadOnlyDictionary<string, TowerData> TowerTypes => _towerTypes;
        public IReadOnlyDictionary<int, TowerBase> PlacedTowers => _placedTowers;

        public void Initialize()
        {
            _nextTowerId = 1;
            LoadTowerTypes();
        }

        public void Shutdown()
        {
            _towerTypes.Clear();
            _placedTowers.Clear();
        }

        private void LoadTowerTypes()
        {
            var table = CSVLoader.Get("towers");
            if (table == null)
            {
                Debug.LogError("[TowerPlacer] Failed to load towers.csv. No tower types available.");
                return;
            }

            for (int i = 0; i < table.RowCount; i++)
            {
                var data = new TowerData(
                    towerId: table.GetString(i, "tower_id"),
                    displayName: table.GetString(i, "display_name"),
                    baseCost: table.GetDouble(i, "base_cost"),
                    baseDamage: table.GetDouble(i, "base_damage"),
                    baseRange: table.GetFloat(i, "base_range"),
                    baseFireRate: table.GetFloat(i, "base_fire_rate"),
                    unlockWave: table.GetInt(i, "unlock_wave"),
                    upgradeCostBase: table.GetDouble(i, "upgrade_cost_base"),
                    upgradeCostScaling: table.GetFloat(i, "upgrade_cost_scaling"),
                    damageScaling: table.GetFloat(i, "damage_scaling"),
                    rangeScaling: table.GetFloat(i, "range_scaling"),
                    fireRateScaling: table.GetFloat(i, "fire_rate_scaling"),
                    sellRefundPct: table.GetFloat(i, "sell_refund_pct")
                );

                _towerTypes[data.TowerId] = data;
            }

            Debug.Log($"[TowerPlacer] Loaded {_towerTypes.Count} tower types.");
        }

        /// <summary>
        /// Returns the TowerData for a tower type, or null if not found.
        /// </summary>
        public TowerData GetTowerData(string towerId)
        {
            return _towerTypes.TryGetValue(towerId, out var data) ? data : null;
        }

        /// <summary>
        /// Returns tower types available at the given wave number.
        /// </summary>
        public List<TowerData> GetAvailableTowers(int currentWave)
        {
            var available = new List<TowerData>();
            foreach (var data in _towerTypes.Values)
            {
                if (currentWave >= data.UnlockWave)
                    available.Add(data);
            }
            return available;
        }

        /// <summary>
        /// Checks if a tower can be placed at (gridX, gridY).
        /// Validates: grid bounds, cell availability, affordability, and optionally path integrity.
        /// </summary>
        public PlacementResult CanPlace(string towerId, int gridX, int gridY)
        {
            var data = GetTowerData(towerId);
            if (data == null)
                return PlacementResult.InvalidTowerType;

            if (!ServiceLocator.TryGet<GridManager>(out var grid))
                return PlacementResult.GridNotAvailable;

            if (!grid.CanPlaceTower(gridX, gridY))
                return PlacementResult.CellUnavailable;

            if (!ServiceLocator.TryGet<CurrencyManager>(out var currency))
                return PlacementResult.CannotAfford;

            if (!currency.CanAfford(CurrencyType.Supplies, data.BaseCost))
                return PlacementResult.CannotAfford;

            // Temporarily occupy to test path validity
            if (PathValidator != null)
            {
                grid.PlaceTower(gridX, gridY, -1); // Temp ID
                bool pathExists = PathValidator();
                grid.RemoveTower(gridX, gridY);

                if (!pathExists)
                    return PlacementResult.WouldBlockPath;
            }

            return PlacementResult.Success;
        }

        /// <summary>
        /// Places a tower at the given grid position. Deducts Supplies and publishes TowerPlacedEvent.
        /// Returns the TowerBase component, or null if placement fails.
        /// The caller must provide a prefab or GameObject to instantiate.
        /// </summary>
        public TowerBase Place(string towerId, int gridX, int gridY, GameObject prefab)
        {
            var result = CanPlace(towerId, gridX, gridY);
            if (result != PlacementResult.Success)
            {
                Debug.LogWarning($"[TowerPlacer] Cannot place '{towerId}' at ({gridX},{gridY}): {result}");
                return null;
            }

            var data = GetTowerData(towerId);
            var grid = ServiceLocator.Get<GridManager>();
            var currency = ServiceLocator.Get<CurrencyManager>();

            // Deduct cost
            if (!currency.TrySpend(CurrencyType.Supplies, data.BaseCost))
                return null;

            // Occupy grid cell
            int id = _nextTowerId++;
            grid.PlaceTower(gridX, gridY, id);

            // Instantiate tower
            Vector3 worldPos = grid.GridToWorld(gridX, gridY);
            var go = UnityEngine.Object.Instantiate(prefab, worldPos, Quaternion.identity);
            go.name = $"Tower_{data.TowerId}_{id}";

            var tower = go.GetComponent<TowerBase>();
            if (tower == null)
                tower = go.AddComponent<TowerBase>();

            tower.Setup(data, id, gridX, gridY);
            _placedTowers[id] = tower;

            EventBus.Publish(new TowerPlacedEvent
            {
                TowerId = id,
                TowerType = data.TowerId,
                GridX = gridX,
                GridY = gridY,
                SuppliesCost = data.BaseCost
            });

            return tower;
        }

        /// <summary>
        /// Sells a tower, refunding a percentage of total invested Supplies.
        /// Removes from grid and destroys the GameObject.
        /// </summary>
        public bool Sell(int towerId)
        {
            if (!_placedTowers.TryGetValue(towerId, out var tower))
                return false;

            double refund = tower.SellRefund;
            string towerType = tower.TowerType;

            // Free grid cell
            if (ServiceLocator.TryGet<GridManager>(out var grid))
                grid.RemoveTower(tower.GridX, tower.GridY);

            // Refund Supplies
            if (ServiceLocator.TryGet<CurrencyManager>(out var currency) && refund > 0)
                currency.Add(CurrencyType.Supplies, refund);

            _placedTowers.Remove(towerId);

            EventBus.Publish(new TowerSoldEvent
            {
                TowerId = towerId,
                TowerType = towerType,
                RefundAmount = refund
            });

            // Destroy the GameObject
            if (tower != null && tower.gameObject != null)
                UnityEngine.Object.Destroy(tower.gameObject);

            return true;
        }

        /// <summary>
        /// Gets a placed tower by ID.
        /// </summary>
        public TowerBase GetTower(int towerId)
        {
            return _placedTowers.TryGetValue(towerId, out var tower) ? tower : null;
        }

        /// <summary>
        /// Removes all placed towers (used on prestige reset).
        /// Destroys GameObjects and clears grid cells.
        /// </summary>
        public void RemoveAllTowers()
        {
            var grid = ServiceLocator.TryGet<GridManager>(out var g) ? g : null;

            foreach (var tower in _placedTowers.Values)
            {
                if (tower == null) continue;
                grid?.RemoveTower(tower.GridX, tower.GridY);
                if (tower.gameObject != null)
                    UnityEngine.Object.Destroy(tower.gameObject);
            }

            _placedTowers.Clear();
            _nextTowerId = 1;
        }
    }

    /// <summary>
    /// Result of a tower placement validation check.
    /// </summary>
    public enum PlacementResult
    {
        Success,
        InvalidTowerType,
        GridNotAvailable,
        CellUnavailable,
        CannotAfford,
        WouldBlockPath
    }
}
