using System;
using System.Collections.Generic;
using NUnit.Framework;
using IdleTD.Core;
using IdleTD.Economy;

namespace IdleTD.Tests.EditMode
{
    [TestFixture]
    public class CurrencyManagerTests
    {
        private CurrencyManager _manager;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            CSVLoader.ClearCache();
            // Load actual economy.csv so CurrencyManager can initialize from it
            CSVLoader.Load("economy");

            _manager = new CurrencyManager();
            _manager.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            _manager.Shutdown();
            EventBus.Clear();
            CSVLoader.ClearCache();
        }

        // --- Initialization ---

        [Test]
        public void Initialize_LoadsStartingCoinsFromCSV()
        {
            Assert.AreEqual(50, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void Initialize_LoadsStartingSuppliesFromCSV()
        {
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Supplies));
        }

        [Test]
        public void Initialize_LoadsStartingMemoriesFromCSV()
        {
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Memories));
        }

        // --- Add ---

        [Test]
        public void Add_PositiveAmount_IncreasesBalance()
        {
            _manager.Add(CurrencyType.Coins, 100);
            Assert.AreEqual(150, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void Add_ZeroAmount_DoesNotChangeBalance()
        {
            double before = _manager.GetAmount(CurrencyType.Coins);
            _manager.Add(CurrencyType.Coins, 0);
            Assert.AreEqual(before, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void Add_NegativeAmount_DoesNotChangeBalance()
        {
            double before = _manager.GetAmount(CurrencyType.Coins);
            _manager.Add(CurrencyType.Coins, -10);
            Assert.AreEqual(before, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void Add_PublishesCurrencyChangedEvent()
        {
            CurrencyChangedEvent received = default;
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(e =>
            {
                received = e;
                wasCalled = true;
            });

            _manager.Add(CurrencyType.Supplies, 25);

            Assert.IsTrue(wasCalled);
            Assert.AreEqual(CurrencyType.Supplies, received.CurrencyType);
            Assert.AreEqual(0, received.PreviousAmount);
            Assert.AreEqual(25, received.NewAmount);
            Assert.AreEqual(25, received.Delta);
        }

        [Test]
        public void Add_ZeroAmount_DoesNotPublishEvent()
        {
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(_ => wasCalled = true);

            _manager.Add(CurrencyType.Coins, 0);

            Assert.IsFalse(wasCalled);
        }

        [Test]
        public void Add_LargeValues_DoesNotOverflow()
        {
            _manager.SetAmount(CurrencyType.Coins, 1e15);
            _manager.Add(CurrencyType.Coins, 1e15);

            Assert.AreEqual(2e15, _manager.GetAmount(CurrencyType.Coins));
        }

        // --- TrySpend ---

        [Test]
        public void TrySpend_Affordable_ReturnsTrue()
        {
            Assert.IsTrue(_manager.TrySpend(CurrencyType.Coins, 30));
        }

        [Test]
        public void TrySpend_Affordable_DeductsBalance()
        {
            _manager.TrySpend(CurrencyType.Coins, 30);
            Assert.AreEqual(20, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void TrySpend_ExactAmount_ReturnsTrue()
        {
            Assert.IsTrue(_manager.TrySpend(CurrencyType.Coins, 50));
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void TrySpend_NotAffordable_ReturnsFalse()
        {
            Assert.IsFalse(_manager.TrySpend(CurrencyType.Coins, 999));
        }

        [Test]
        public void TrySpend_NotAffordable_DoesNotDeductBalance()
        {
            _manager.TrySpend(CurrencyType.Coins, 999);
            Assert.AreEqual(50, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void TrySpend_NotAffordable_PublishesInsufficientFundsEvent()
        {
            InsufficientFundsEvent received = default;
            bool wasCalled = false;
            EventBus.Subscribe<InsufficientFundsEvent>(e =>
            {
                received = e;
                wasCalled = true;
            });

            _manager.TrySpend(CurrencyType.Coins, 999);

            Assert.IsTrue(wasCalled);
            Assert.AreEqual(CurrencyType.Coins, received.CurrencyType);
            Assert.AreEqual(999, received.Requested);
            Assert.AreEqual(50, received.Available);
        }

        [Test]
        public void TrySpend_Affordable_PublishesCurrencyChangedEvent()
        {
            CurrencyChangedEvent received = default;
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(e =>
            {
                received = e;
                wasCalled = true;
            });

            _manager.TrySpend(CurrencyType.Coins, 20);

            Assert.IsTrue(wasCalled);
            Assert.AreEqual(CurrencyType.Coins, received.CurrencyType);
            Assert.AreEqual(50, received.PreviousAmount);
            Assert.AreEqual(30, received.NewAmount);
            Assert.AreEqual(-20, received.Delta);
        }

        [Test]
        public void TrySpend_ZeroAmount_ReturnsFalse()
        {
            Assert.IsFalse(_manager.TrySpend(CurrencyType.Coins, 0));
        }

        [Test]
        public void TrySpend_NegativeAmount_ReturnsFalse()
        {
            Assert.IsFalse(_manager.TrySpend(CurrencyType.Coins, -5));
        }

        // --- CanAfford ---

        [Test]
        public void CanAfford_SufficientFunds_ReturnsTrue()
        {
            Assert.IsTrue(_manager.CanAfford(CurrencyType.Coins, 50));
        }

        [Test]
        public void CanAfford_InsufficientFunds_ReturnsFalse()
        {
            Assert.IsFalse(_manager.CanAfford(CurrencyType.Coins, 51));
        }

        [Test]
        public void CanAfford_ZeroCost_ReturnsTrue()
        {
            Assert.IsTrue(_manager.CanAfford(CurrencyType.Coins, 0));
        }

        // --- SetAmount ---

        [Test]
        public void SetAmount_SetsExactValue()
        {
            _manager.SetAmount(CurrencyType.Supplies, 999);
            Assert.AreEqual(999, _manager.GetAmount(CurrencyType.Supplies));
        }

        [Test]
        public void SetAmount_NegativeValue_ClampsToZero()
        {
            _manager.SetAmount(CurrencyType.Coins, -100);
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void SetAmount_PublishesCurrencyChangedEvent_WhenValueChanges()
        {
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(_ => wasCalled = true);

            _manager.SetAmount(CurrencyType.Coins, 200);

            Assert.IsTrue(wasCalled);
        }

        [Test]
        public void SetAmount_SameValue_DoesNotPublishEvent()
        {
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(_ => wasCalled = true);

            double current = _manager.GetAmount(CurrencyType.Coins);
            _manager.SetAmount(CurrencyType.Coins, current);

            Assert.IsFalse(wasCalled);
        }

        // --- ResetToStarting ---

        [Test]
        public void ResetToStarting_ResetsCoinsToStartingValue()
        {
            _manager.Add(CurrencyType.Coins, 1000);
            _manager.ResetToStarting();
            Assert.AreEqual(50, _manager.GetAmount(CurrencyType.Coins));
        }

        [Test]
        public void ResetToStarting_PreservesMemories_WhenFlagTrue()
        {
            _manager.SetAmount(CurrencyType.Memories, 500);
            _manager.ResetToStarting(preserveMemories: true);
            Assert.AreEqual(500, _manager.GetAmount(CurrencyType.Memories));
        }

        [Test]
        public void ResetToStarting_ResetsMemories_WhenFlagFalse()
        {
            _manager.SetAmount(CurrencyType.Memories, 500);
            _manager.ResetToStarting(preserveMemories: false);
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Memories));
        }

        [Test]
        public void ResetToStarting_ResetsSupplies()
        {
            _manager.Add(CurrencyType.Supplies, 1000);
            _manager.ResetToStarting();
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Supplies));
        }

        // --- Snapshot / Restore ---

        [Test]
        public void GetSnapshot_ReturnsCurrentValues()
        {
            _manager.Add(CurrencyType.Coins, 100);
            _manager.Add(CurrencyType.Supplies, 200);

            var snapshot = _manager.GetSnapshot();

            Assert.AreEqual(150, snapshot[CurrencyType.Coins]);
            Assert.AreEqual(200, snapshot[CurrencyType.Supplies]);
        }

        [Test]
        public void RestoreFromSnapshot_RestoresValues()
        {
            var snapshot = new Dictionary<CurrencyType, double>
            {
                { CurrencyType.Coins, 777 },
                { CurrencyType.Supplies, 888 },
                { CurrencyType.Memories, 999 }
            };

            _manager.RestoreFromSnapshot(snapshot);

            Assert.AreEqual(777, _manager.GetAmount(CurrencyType.Coins));
            Assert.AreEqual(888, _manager.GetAmount(CurrencyType.Supplies));
            Assert.AreEqual(999, _manager.GetAmount(CurrencyType.Memories));
        }

        [Test]
        public void GetSnapshot_IsIndependentCopy()
        {
            var snapshot = _manager.GetSnapshot();
            snapshot[CurrencyType.Coins] = 99999;

            Assert.AreEqual(50, _manager.GetAmount(CurrencyType.Coins));
        }

        // --- Edge Cases ---

        [Test]
        public void CurrencyNeverGoesNegative_AfterMultipleOperations()
        {
            _manager.TrySpend(CurrencyType.Coins, 50);
            _manager.TrySpend(CurrencyType.Coins, 1); // Should fail

            Assert.GreaterOrEqual(_manager.GetAmount(CurrencyType.Coins), 0);
        }

        [Test]
        public void Shutdown_ClearsAllCurrencies()
        {
            _manager.Shutdown();
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Coins));
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Supplies));
            Assert.AreEqual(0, _manager.GetAmount(CurrencyType.Memories));
        }
    }
}
