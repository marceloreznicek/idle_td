using System;
using System.Collections.Generic;
using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Economy
{
    /// <summary>
    /// Manages all game currencies (Coins, Supplies, Memories).
    /// Reads starting values from Balance/economy.csv.
    /// Publishes CurrencyChangedEvent and InsufficientFundsEvent through the EventBus.
    /// </summary>
    public class CurrencyManager : IService
    {
        private readonly Dictionary<CurrencyType, double> _currencies = new();

        public void Initialize()
        {
            LoadStartingValues();
        }

        public void Shutdown()
        {
            _currencies.Clear();
        }

        /// <summary>
        /// Loads starting currency values from economy.csv.
        /// </summary>
        private void LoadStartingValues()
        {
            var table = CSVLoader.Get("economy");
            if (table == null)
            {
                Debug.LogError("[CurrencyManager] Failed to load economy.csv. Using zero defaults.");
                foreach (CurrencyType type in Enum.GetValues(typeof(CurrencyType)))
                    _currencies[type] = 0;
                return;
            }

            foreach (CurrencyType type in Enum.GetValues(typeof(CurrencyType)))
            {
                string key = type.ToStartingKey();
                if (table.HasRow(key))
                    _currencies[type] = table.GetDouble(key, "value");
                else
                    _currencies[type] = 0;
            }
        }

        /// <summary>
        /// Gets the current amount of a currency.
        /// </summary>
        public double GetAmount(CurrencyType type)
        {
            return _currencies.TryGetValue(type, out double amount) ? amount : 0;
        }

        /// <summary>
        /// Returns true if the player has at least the specified amount.
        /// </summary>
        public bool CanAfford(CurrencyType type, double cost)
        {
            return GetAmount(type) >= cost;
        }

        /// <summary>
        /// Adds currency. Amount must be positive.
        /// </summary>
        public void Add(CurrencyType type, double amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning($"[CurrencyManager] Add called with non-positive amount: {amount} for {type}");
                return;
            }

            double previous = GetAmount(type);
            _currencies[type] = previous + amount;

            EventBus.Publish(new CurrencyChangedEvent
            {
                CurrencyType = type,
                PreviousAmount = previous,
                NewAmount = _currencies[type],
                Delta = amount
            });
        }

        /// <summary>
        /// Attempts to spend currency. Returns true if successful.
        /// Publishes InsufficientFundsEvent if the player cannot afford it.
        /// </summary>
        public bool TrySpend(CurrencyType type, double amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning($"[CurrencyManager] TrySpend called with non-positive amount: {amount} for {type}");
                return false;
            }

            double current = GetAmount(type);
            if (current < amount)
            {
                EventBus.Publish(new InsufficientFundsEvent
                {
                    CurrencyType = type,
                    Requested = amount,
                    Available = current
                });
                return false;
            }

            double previous = current;
            _currencies[type] = current - amount;

            EventBus.Publish(new CurrencyChangedEvent
            {
                CurrencyType = type,
                PreviousAmount = previous,
                NewAmount = _currencies[type],
                Delta = -amount
            });
            return true;
        }

        /// <summary>
        /// Sets currency to an exact value. Used by save/load and prestige reset.
        /// </summary>
        public void SetAmount(CurrencyType type, double amount)
        {
            double previous = GetAmount(type);
            _currencies[type] = Math.Max(0, amount);

            if (Math.Abs(previous - _currencies[type]) > double.Epsilon)
            {
                EventBus.Publish(new CurrencyChangedEvent
                {
                    CurrencyType = type,
                    PreviousAmount = previous,
                    NewAmount = _currencies[type],
                    Delta = _currencies[type] - previous
                });
            }
        }

        /// <summary>
        /// Resets currencies to starting values from CSV. Used on prestige.
        /// preserveMemories: if true, Memories are not reset.
        /// </summary>
        public void ResetToStarting(bool preserveMemories = true)
        {
            double savedMemories = GetAmount(CurrencyType.Memories);
            LoadStartingValues();
            if (preserveMemories)
                SetAmount(CurrencyType.Memories, savedMemories);
        }

        /// <summary>
        /// Returns a snapshot of all currency amounts for save serialization.
        /// </summary>
        public Dictionary<CurrencyType, double> GetSnapshot()
        {
            return new Dictionary<CurrencyType, double>(_currencies);
        }

        /// <summary>
        /// Restores currency state from a save snapshot.
        /// </summary>
        public void RestoreFromSnapshot(Dictionary<CurrencyType, double> snapshot)
        {
            foreach (var kvp in snapshot)
                SetAmount(kvp.Key, kvp.Value);
        }
    }
}
