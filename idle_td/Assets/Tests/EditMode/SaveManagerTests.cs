using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using IdleTD.Core;

namespace IdleTD.Tests.EditMode
{
    [TestFixture]
    public class SaveManagerTests
    {
        private SaveManager _manager;
        private string _savePath;
        private string _backupPath;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _manager = new SaveManager();
            _savePath = _manager.SaveFilePath;
            _backupPath = _manager.BackupFilePath;
            CleanupFiles();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
            CleanupFiles();
        }

        private void CleanupFiles()
        {
            if (File.Exists(_savePath)) File.Delete(_savePath);
            if (File.Exists(_backupPath)) File.Delete(_backupPath);
        }

        // --- SaveData.CreateNew ---

        [Test]
        public void SaveData_CreateNew_HasCorrectDefaults()
        {
            var data = SaveData.CreateNew();

            Assert.AreEqual(1, data.saveVersion);
            Assert.IsFalse(string.IsNullOrEmpty(data.lastSaveTimestamp));
            Assert.AreEqual(0, data.coins);
            Assert.AreEqual(0, data.supplies);
            Assert.AreEqual(0, data.memories);
            Assert.AreEqual(1, data.currentWave);
            Assert.AreEqual(0, data.highestWave);
            Assert.AreEqual(0, data.totalPrestiges);
            Assert.AreEqual(0, data.totalCoinsEarned);
            Assert.AreEqual(0, data.totalSuppliesGenerated);
            Assert.AreEqual(0, data.totalZombiesKilled);
            Assert.IsNotNull(data.buildings);
            Assert.AreEqual(0, data.buildings.Count);
            Assert.IsNotNull(data.towers);
            Assert.AreEqual(0, data.towers.Count);
            Assert.IsNotNull(data.prestigeMultipliers);
            Assert.AreEqual(0, data.prestigeMultipliers.Count);
        }

        [Test]
        public void SaveData_CreateNew_TimestampIsValidISO8601()
        {
            var data = SaveData.CreateNew();
            Assert.IsTrue(DateTime.TryParse(data.lastSaveTimestamp, null,
                System.Globalization.DateTimeStyles.RoundtripKind, out _));
        }

        // --- Initialize ---

        [Test]
        public void Initialize_NoSaveFile_CreatesNewData()
        {
            _manager.Initialize();

            Assert.IsNotNull(_manager.CurrentData);
            Assert.AreEqual(1, _manager.CurrentData.saveVersion);
        }

        [Test]
        public void Initialize_WithExistingSave_LoadsIt()
        {
            var original = SaveData.CreateNew();
            original.coins = 999;
            original.currentWave = 42;
            string json = JsonUtility.ToJson(original);
            File.WriteAllText(_savePath, json);

            _manager.Initialize();

            Assert.AreEqual(999, _manager.CurrentData.coins);
            Assert.AreEqual(42, _manager.CurrentData.currentWave);
        }

        // --- SaveToDisk / LoadFromDisk ---

        [Test]
        public void SaveToDisk_CreatesFile()
        {
            _manager.Initialize();
            _manager.SaveToDisk();

            Assert.IsTrue(File.Exists(_savePath));
        }

        [Test]
        public void SaveToDisk_PublishesGameSavedEvent()
        {
            _manager.Initialize();
            bool wasCalled = false;
            EventBus.Subscribe<GameSavedEvent>(_ => wasCalled = true);

            _manager.SaveToDisk();

            Assert.IsTrue(wasCalled);
        }

        [Test]
        public void SaveToDisk_CreatesBackup_WhenPreviousSaveExists()
        {
            _manager.Initialize();
            _manager.SaveToDisk(); // First save
            _manager.SaveToDisk(); // Second save — should create backup

            Assert.IsTrue(File.Exists(_backupPath));
        }

        [Test]
        public void SaveToDisk_UpdatesTimestamp()
        {
            _manager.Initialize();
            string before = _manager.CurrentData.lastSaveTimestamp;

            // Small delay to ensure timestamp changes
            System.Threading.Thread.Sleep(10);
            _manager.SaveToDisk();

            Assert.AreNotEqual(before, _manager.CurrentData.lastSaveTimestamp);
        }

        [Test]
        public void RoundTrip_PreservesAllCurrencies()
        {
            _manager.Initialize();
            _manager.CurrentData.coins = 1234.56;
            _manager.CurrentData.supplies = 7890.12;
            _manager.CurrentData.memories = 42;
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(1234.56, manager2.CurrentData.coins, 0.001);
            Assert.AreEqual(7890.12, manager2.CurrentData.supplies, 0.001);
            Assert.AreEqual(42, manager2.CurrentData.memories, 0.001);
        }

        [Test]
        public void RoundTrip_PreservesWaveProgress()
        {
            _manager.Initialize();
            _manager.CurrentData.currentWave = 50;
            _manager.CurrentData.highestWave = 75;
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(50, manager2.CurrentData.currentWave);
            Assert.AreEqual(75, manager2.CurrentData.highestWave);
        }

        [Test]
        public void RoundTrip_PreservesBuildings()
        {
            _manager.Initialize();
            _manager.CurrentData.buildings.Add(new BuildingSaveData
            {
                buildingId = "mine",
                level = 5,
                unlocked = true
            });
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(1, manager2.CurrentData.buildings.Count);
            Assert.AreEqual("mine", manager2.CurrentData.buildings[0].buildingId);
            Assert.AreEqual(5, manager2.CurrentData.buildings[0].level);
            Assert.IsTrue(manager2.CurrentData.buildings[0].unlocked);
        }

        [Test]
        public void RoundTrip_PreservesTowers()
        {
            _manager.Initialize();
            _manager.CurrentData.towers.Add(new TowerSaveData
            {
                towerType = "gatling",
                gridX = 3,
                gridY = 4,
                level = 2,
                totalInvested = 500
            });
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(1, manager2.CurrentData.towers.Count);
            Assert.AreEqual("gatling", manager2.CurrentData.towers[0].towerType);
            Assert.AreEqual(3, manager2.CurrentData.towers[0].gridX);
            Assert.AreEqual(4, manager2.CurrentData.towers[0].gridY);
            Assert.AreEqual(2, manager2.CurrentData.towers[0].level);
            Assert.AreEqual(500, manager2.CurrentData.towers[0].totalInvested);
        }

        [Test]
        public void RoundTrip_PreservesPrestigeData()
        {
            _manager.Initialize();
            _manager.CurrentData.totalPrestiges = 3;
            _manager.CurrentData.prestigeMultipliers.Add(new PrestigeMultiplierSaveData
            {
                multiplierId = "city_prod",
                purchaseCount = 5
            });
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(3, manager2.CurrentData.totalPrestiges);
            Assert.AreEqual(1, manager2.CurrentData.prestigeMultipliers.Count);
            Assert.AreEqual("city_prod", manager2.CurrentData.prestigeMultipliers[0].multiplierId);
            Assert.AreEqual(5, manager2.CurrentData.prestigeMultipliers[0].purchaseCount);
        }

        [Test]
        public void RoundTrip_PreservesStatistics()
        {
            _manager.Initialize();
            _manager.CurrentData.totalCoinsEarned = 50000;
            _manager.CurrentData.totalSuppliesGenerated = 30000;
            _manager.CurrentData.totalZombiesKilled = 10000;
            _manager.SaveToDisk();

            var manager2 = new SaveManager();
            manager2.Initialize();

            Assert.AreEqual(50000, manager2.CurrentData.totalCoinsEarned);
            Assert.AreEqual(30000, manager2.CurrentData.totalSuppliesGenerated);
            Assert.AreEqual(10000, manager2.CurrentData.totalZombiesKilled);
        }

        // --- Corruption Recovery ---

        [Test]
        public void LoadFromDisk_CorruptPrimary_LoadsBackup()
        {
            // Create a valid backup
            var backup = SaveData.CreateNew();
            backup.coins = 777;
            File.WriteAllText(_backupPath, JsonUtility.ToJson(backup));

            // Create a corrupt primary
            File.WriteAllText(_savePath, "THIS IS NOT JSON{{{");

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("Failed to load.*deadcity_save\\.json"));
            LogAssert.Expect(LogType.Warning, "[SaveManager] Primary save corrupted. Loaded from backup.");
            _manager.Initialize();

            Assert.AreEqual(777, _manager.CurrentData.coins);
        }

        [Test]
        public void LoadFromDisk_EmptyPrimary_LoadsBackup()
        {
            var backup = SaveData.CreateNew();
            backup.coins = 333;
            File.WriteAllText(_backupPath, JsonUtility.ToJson(backup));

            File.WriteAllText(_savePath, "");

            LogAssert.Expect(LogType.Warning, "[SaveManager] Primary save corrupted. Loaded from backup.");
            _manager.Initialize();

            Assert.AreEqual(333, _manager.CurrentData.coins);
        }

        [Test]
        public void LoadFromDisk_BothCorrupt_CreatesNewData()
        {
            File.WriteAllText(_savePath, "CORRUPT");
            File.WriteAllText(_backupPath, "ALSO CORRUPT");

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("Failed to load.*deadcity_save\\.json"));
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("Failed to load.*deadcity_save_backup\\.json"));
            _manager.Initialize();

            Assert.IsNotNull(_manager.CurrentData);
            Assert.AreEqual(1, _manager.CurrentData.saveVersion);
            Assert.AreEqual(0, _manager.CurrentData.coins);
        }

        // --- SetData ---

        [Test]
        public void SetData_ReplacesCurrentData()
        {
            _manager.Initialize();
            var newData = SaveData.CreateNew();
            newData.coins = 12345;

            _manager.SetData(newData);

            Assert.AreEqual(12345, _manager.CurrentData.coins);
        }

        [Test]
        public void SetData_PublishesGameLoadedEvent()
        {
            _manager.Initialize();
            bool wasCalled = false;
            EventBus.Subscribe<GameLoadedEvent>(_ => wasCalled = true);

            _manager.SetData(SaveData.CreateNew());

            Assert.IsTrue(wasCalled);
        }

        [Test]
        public void SetData_Null_CreatesNewData()
        {
            _manager.Initialize();
            _manager.SetData(null);

            Assert.IsNotNull(_manager.CurrentData);
            Assert.AreEqual(1, _manager.CurrentData.saveVersion);
        }

        // --- DeleteSave ---

        [Test]
        public void DeleteSave_RemovesFiles()
        {
            _manager.Initialize();
            _manager.SaveToDisk();
            _manager.SaveToDisk(); // Creates backup too

            _manager.DeleteSave();

            Assert.IsFalse(File.Exists(_savePath));
            Assert.IsFalse(File.Exists(_backupPath));
        }

        [Test]
        public void DeleteSave_ResetsToNewData()
        {
            _manager.Initialize();
            _manager.CurrentData.coins = 999;

            _manager.DeleteSave();

            Assert.AreEqual(0, _manager.CurrentData.coins);
        }

        // --- HasSaveFile ---

        [Test]
        public void HasSaveFile_NoFiles_ReturnsFalse()
        {
            Assert.IsFalse(_manager.HasSaveFile());
        }

        [Test]
        public void HasSaveFile_PrimaryExists_ReturnsTrue()
        {
            _manager.Initialize();
            _manager.SaveToDisk();
            Assert.IsTrue(_manager.HasSaveFile());
        }

        [Test]
        public void HasSaveFile_OnlyBackupExists_ReturnsTrue()
        {
            File.WriteAllText(_backupPath, JsonUtility.ToJson(SaveData.CreateNew()));
            Assert.IsTrue(_manager.HasSaveFile());
        }

        // --- GetLastSaveTime ---

        [Test]
        public void GetLastSaveTime_NoData_ReturnsMinValue()
        {
            Assert.AreEqual(DateTime.MinValue, _manager.GetLastSaveTime());
        }

        [Test]
        public void GetLastSaveTime_AfterSave_ReturnsRecentTime()
        {
            _manager.Initialize();
            _manager.SaveToDisk();

            var lastSave = _manager.GetLastSaveTime();
            var timeDiff = DateTime.UtcNow - lastSave;

            Assert.Less(timeDiff.TotalSeconds, 5);
        }
    }
}
