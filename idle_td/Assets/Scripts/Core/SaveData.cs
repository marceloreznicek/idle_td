using System;
using System.Collections.Generic;

namespace IdleTD.Core
{
    /// <summary>
    /// Serializable container for all persistent game state.
    /// Designed for JSON serialization to local storage and Firebase Firestore.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        // --- Metadata ---
        public int saveVersion = 1;
        public string lastSaveTimestamp;

        // --- Currencies ---
        public double coins;
        public double supplies;
        public double memories;

        // --- Wave Progress ---
        public int currentWave;
        public int highestWave;

        // --- City Buildings (keyed by building ID) ---
        public List<BuildingSaveData> buildings = new();

        // --- Towers (keyed by grid position) ---
        public List<TowerSaveData> towers = new();

        // --- Prestige ---
        public int totalPrestiges;
        public List<PrestigeMultiplierSaveData> prestigeMultipliers = new();

        // --- Statistics ---
        public double totalCoinsEarned;
        public double totalSuppliesGenerated;
        public int totalZombiesKilled;

        /// <summary>
        /// Creates a fresh SaveData with default values.
        /// </summary>
        public static SaveData CreateNew()
        {
            return new SaveData
            {
                saveVersion = 1,
                lastSaveTimestamp = DateTime.UtcNow.ToString("o"),
                coins = 0,
                supplies = 0,
                memories = 0,
                currentWave = 1,
                highestWave = 0,
                buildings = new List<BuildingSaveData>(),
                towers = new List<TowerSaveData>(),
                totalPrestiges = 0,
                prestigeMultipliers = new List<PrestigeMultiplierSaveData>(),
                totalCoinsEarned = 0,
                totalSuppliesGenerated = 0,
                totalZombiesKilled = 0
            };
        }
    }

    [Serializable]
    public class BuildingSaveData
    {
        public string buildingId;
        public int level;
        public bool unlocked;
    }

    [Serializable]
    public class TowerSaveData
    {
        public string towerType;
        public int gridX;
        public int gridY;
        public int level;
        public double totalInvested;
    }

    [Serializable]
    public class PrestigeMultiplierSaveData
    {
        public string multiplierId;
        public int purchaseCount;
    }
}
