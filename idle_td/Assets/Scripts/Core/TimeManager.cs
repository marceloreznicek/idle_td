using System;
using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Tracks session time and calculates offline elapsed time.
    /// Reads max_offline_hours and offline_income_rate from economy.csv.
    /// Integrates with SaveManager to determine time since last save.
    /// </summary>
    public class TimeManager : IService
    {
        private DateTime _sessionStartTime;
        private DateTime _lastSaveTime;
        private double _maxOfflineSeconds;
        private double _offlineIncomeRate;
        private float _sessionElapsed;

        /// <summary>
        /// Time in seconds since this session started, updated each frame via Tick().
        /// </summary>
        public float SessionElapsed => _sessionElapsed;

        /// <summary>
        /// The capped offline seconds calculated at session start.
        /// Zero if no previous save exists.
        /// </summary>
        public double OfflineSeconds { get; private set; }

        /// <summary>
        /// The raw (uncapped) offline seconds before the max cap was applied.
        /// </summary>
        public double RawOfflineSeconds { get; private set; }

        /// <summary>
        /// Multiplier for offline income vs online income, from economy.csv.
        /// </summary>
        public double OfflineIncomeRate => _offlineIncomeRate;

        /// <summary>
        /// Maximum offline hours from economy.csv.
        /// </summary>
        public double MaxOfflineHours => _maxOfflineSeconds / 3600.0;

        public void Initialize()
        {
            _sessionStartTime = DateTime.UtcNow;
            _sessionElapsed = 0f;
            LoadBalanceParams();
            CalculateOfflineTime();
        }

        public void Shutdown() { }

        /// <summary>
        /// Reads offline time parameters from economy.csv.
        /// </summary>
        private void LoadBalanceParams()
        {
            var table = CSVLoader.Get("economy");
            if (table == null)
            {
                Debug.LogError("[TimeManager] Failed to load economy.csv. Using defaults (4h cap, 1.0 rate).");
                _maxOfflineSeconds = 4 * 3600;
                _offlineIncomeRate = 1.0;
                return;
            }

            double maxHours = table.HasRow("max_offline_hours")
                ? table.GetDouble("max_offline_hours", "value")
                : 4.0;
            _maxOfflineSeconds = maxHours * 3600.0;

            _offlineIncomeRate = table.HasRow("offline_income_rate")
                ? table.GetDouble("offline_income_rate", "value")
                : 1.0;
        }

        /// <summary>
        /// Determines how long the player was offline by reading the SaveManager's last save timestamp.
        /// Caps the result at max_offline_hours from economy.csv.
        /// </summary>
        private void CalculateOfflineTime()
        {
            if (!ServiceLocator.TryGet<SaveManager>(out var saveManager))
            {
                OfflineSeconds = 0;
                RawOfflineSeconds = 0;
                return;
            }

            _lastSaveTime = saveManager.GetLastSaveTime();
            if (_lastSaveTime == DateTime.MinValue)
            {
                // First ever session — no previous save
                OfflineSeconds = 0;
                RawOfflineSeconds = 0;
                return;
            }

            double rawSeconds = (_sessionStartTime - _lastSaveTime).TotalSeconds;
            RawOfflineSeconds = Math.Max(0, rawSeconds);
            OfflineSeconds = Math.Min(RawOfflineSeconds, _maxOfflineSeconds);

            if (OfflineSeconds > 0)
            {
                Debug.Log($"[TimeManager] Offline for {OfflineSeconds:F0}s " +
                          $"(raw: {RawOfflineSeconds:F0}s, cap: {_maxOfflineSeconds:F0}s)");
            }
        }

        /// <summary>
        /// Call from GameManager.Update() each frame to track session time.
        /// </summary>
        public void Tick(float deltaTime)
        {
            _sessionElapsed += deltaTime;
        }

        /// <summary>
        /// Returns the current UTC time. Centralized for easier testing/mocking.
        /// </summary>
        public DateTime GetCurrentTime()
        {
            return DateTime.UtcNow;
        }

        /// <summary>
        /// Recalculates offline time. Call if SaveManager data is reloaded mid-session
        /// (e.g., after cloud sync conflict resolution).
        /// </summary>
        public void RecalculateOfflineTime()
        {
            _sessionStartTime = DateTime.UtcNow;
            CalculateOfflineTime();
        }
    }
}
