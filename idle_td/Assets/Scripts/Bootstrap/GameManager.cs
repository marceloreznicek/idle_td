using IdleTD.Core;
using IdleTD.Economy;
using UnityEngine;

namespace IdleTD.Bootstrap
{
    /// <summary>
    /// Bootstrap entry point for Dead City. Lives in the Bootstrap scene.
    /// Registers all core services with the ServiceLocator in the correct order,
    /// loads balance CSVs, and persists across scene loads.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;

        [Header("Auto-Save")]
        [SerializeField] private float _autoSaveIntervalSeconds = 60f;

        private TimeManager _timeManager;
        private SaveManager _saveManager;
        private float _autoSaveTimer;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeGame();
        }

        private void InitializeGame()
        {
            // 1. Load all balance CSVs first — services depend on them
            CSVLoader.LoadAll();

            // 2. Register services in dependency order
            // SaveManager first — TimeManager reads its last save timestamp
            _saveManager = new SaveManager();
            ServiceLocator.Register(_saveManager);

            // TimeManager second — calculates offline time from SaveManager
            _timeManager = new TimeManager();
            ServiceLocator.Register(_timeManager);

            // CurrencyManager — reads starting values from CSV, may be overridden by save data
            var currencyManager = new CurrencyManager();
            ServiceLocator.Register(currencyManager);

            // 3. Restore saved state if a save exists
            if (_saveManager.HasSaveFile())
                RestoreFromSave(_saveManager.CurrentData, currencyManager);

            // 4. Handle offline earnings if returning player
            if (_timeManager.OfflineSeconds > 0)
            {
                EventBus.Publish(new OfflineEarningsCalculatedEvent
                {
                    SuppliesEarned = 0, // Will be calculated by IdleIncomeCalculator in Stage 3
                    SecondsElapsed = _timeManager.OfflineSeconds
                });
            }

            Debug.Log("[GameManager] Initialization complete.");
        }

        private void RestoreFromSave(SaveData data, CurrencyManager currencyManager)
        {
            currencyManager.SetAmount(CurrencyType.Coins, data.coins);
            currencyManager.SetAmount(CurrencyType.Supplies, data.supplies);
            currencyManager.SetAmount(CurrencyType.Memories, data.memories);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // Tick the time manager
            _timeManager?.Tick(dt);

            // Auto-save on interval
            _autoSaveTimer += dt;
            if (_autoSaveTimer >= _autoSaveIntervalSeconds)
            {
                _autoSaveTimer = 0f;
                SaveGame();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                SaveGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
            ServiceLocator.Clear();
        }

        /// <summary>
        /// Saves the current game state to disk.
        /// Collects state from all services into SaveData.
        /// </summary>
        public void SaveGame()
        {
            if (_saveManager?.CurrentData == null)
                return;

            var data = _saveManager.CurrentData;

            // Collect currency state
            if (ServiceLocator.TryGet<CurrencyManager>(out var currencyManager))
            {
                data.coins = currencyManager.GetAmount(CurrencyType.Coins);
                data.supplies = currencyManager.GetAmount(CurrencyType.Supplies);
                data.memories = currencyManager.GetAmount(CurrencyType.Memories);
            }

            _saveManager.SaveToDisk();
        }
    }
}
