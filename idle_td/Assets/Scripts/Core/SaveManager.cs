using System;
using System.IO;
using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Handles local save/load via JSON serialization to Application.persistentDataPath.
    /// Publishes GameSavedEvent and GameLoadedEvent through the EventBus.
    /// Save triggers: prestige, purchase, app background, periodic auto-save.
    /// </summary>
    public class SaveManager : IService
    {
        private const string SAVE_FILE_NAME = "deadcity_save.json";
        private const string BACKUP_FILE_NAME = "deadcity_save_backup.json";

        private SaveData _currentData;

        /// <summary>
        /// The current in-memory save data. Never null after Initialize.
        /// </summary>
        public SaveData CurrentData => _currentData;

        /// <summary>
        /// Full path to the primary save file.
        /// </summary>
        public string SaveFilePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

        /// <summary>
        /// Full path to the backup save file.
        /// </summary>
        public string BackupFilePath => Path.Combine(Application.persistentDataPath, BACKUP_FILE_NAME);

        public void Initialize()
        {
            _currentData = LoadFromDisk() ?? SaveData.CreateNew();
        }

        public void Shutdown()
        {
            SaveToDisk();
        }

        /// <summary>
        /// Saves the current data to disk as JSON. Creates a backup of the previous save first.
        /// </summary>
        public void SaveToDisk()
        {
            if (_currentData == null)
                return;

            _currentData.lastSaveTimestamp = DateTime.UtcNow.ToString("o");

            try
            {
                string filePath = SaveFilePath;

                // Rotate current save to backup before overwriting
                if (File.Exists(filePath))
                    File.Copy(filePath, BackupFilePath, overwrite: true);

                string json = JsonUtility.ToJson(_currentData, prettyPrint: true);
                File.WriteAllText(filePath, json);

                EventBus.Publish(new GameSavedEvent());
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveManager] Failed to save: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads save data from disk. Returns null if no save exists or if load fails.
        /// On corruption, attempts to load the backup file.
        /// </summary>
        public SaveData LoadFromDisk()
        {
            SaveData data = TryLoadFile(SaveFilePath);
            if (data != null)
                return data;

            // Primary failed — try backup
            data = TryLoadFile(BackupFilePath);
            if (data != null)
            {
                Debug.LogWarning("[SaveManager] Primary save corrupted. Loaded from backup.");
                return data;
            }

            return null;
        }

        private SaveData TryLoadFile(string path)
        {
            if (!File.Exists(path))
                return null;

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                var data = JsonUtility.FromJson<SaveData>(json);
                return data;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveManager] Failed to load '{path}': {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Replaces the in-memory save data and triggers a disk save.
        /// Used after loading from cloud or applying major state changes.
        /// </summary>
        public void SetData(SaveData data)
        {
            _currentData = data ?? SaveData.CreateNew();
            SaveToDisk();
            EventBus.Publish(new GameLoadedEvent());
        }

        /// <summary>
        /// Deletes all save files and resets to a fresh state.
        /// Use with caution — this is irreversible.
        /// </summary>
        public void DeleteSave()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                    File.Delete(SaveFilePath);
                if (File.Exists(BackupFilePath))
                    File.Delete(BackupFilePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveManager] Failed to delete saves: {ex.Message}");
            }

            _currentData = SaveData.CreateNew();
        }

        /// <summary>
        /// Returns true if a save file exists on disk.
        /// </summary>
        public bool HasSaveFile()
        {
            return File.Exists(SaveFilePath) || File.Exists(BackupFilePath);
        }

        /// <summary>
        /// Parses the last save timestamp from the current data.
        /// Returns DateTime.MinValue if not available.
        /// </summary>
        public DateTime GetLastSaveTime()
        {
            if (string.IsNullOrEmpty(_currentData?.lastSaveTimestamp))
                return DateTime.MinValue;

            if (DateTime.TryParse(_currentData.lastSaveTimestamp, null,
                System.Globalization.DateTimeStyles.RoundtripKind, out DateTime result))
                return result;

            return DateTime.MinValue;
        }
    }
}
