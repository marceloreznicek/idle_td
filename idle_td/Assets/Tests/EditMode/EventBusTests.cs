using System;
using NUnit.Framework;
using IdleTD.Core;

namespace IdleTD.Tests.EditMode
{
    [TestFixture]
    public class EventBusTests
    {
        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void Subscribe_AndPublish_HandlerReceivesEvent()
        {
            CurrencyChangedEvent received = default;
            bool wasCalled = false;
            EventBus.Subscribe<CurrencyChangedEvent>(e =>
            {
                received = e;
                wasCalled = true;
            });

            var published = new CurrencyChangedEvent
            {
                CurrencyType = CurrencyType.Coins,
                PreviousAmount = 0,
                NewAmount = 50,
                Delta = 50
            };
            EventBus.Publish(published);

            Assert.IsTrue(wasCalled);
            Assert.AreEqual(CurrencyType.Coins, received.CurrencyType);
            Assert.AreEqual(50, received.NewAmount);
            Assert.AreEqual(50, received.Delta);
        }

        [Test]
        public void Unsubscribe_StopsReceivingEvents()
        {
            int callCount = 0;
            Action<CurrencyChangedEvent> handler = _ => callCount++;

            EventBus.Subscribe(handler);
            EventBus.Publish(new CurrencyChangedEvent());
            Assert.AreEqual(1, callCount);

            EventBus.Unsubscribe(handler);
            EventBus.Publish(new CurrencyChangedEvent());
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void Publish_MultipleSubscribers_AllReceiveEvent()
        {
            int count1 = 0, count2 = 0, count3 = 0;
            EventBus.Subscribe<WaveStartedEvent>(_ => count1++);
            EventBus.Subscribe<WaveStartedEvent>(_ => count2++);
            EventBus.Subscribe<WaveStartedEvent>(_ => count3++);

            EventBus.Publish(new WaveStartedEvent { WaveNumber = 1 });

            Assert.AreEqual(1, count1);
            Assert.AreEqual(1, count2);
            Assert.AreEqual(1, count3);
        }

        [Test]
        public void Publish_NoSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() =>
                EventBus.Publish(new WaveFailedEvent { WaveNumber = 5 }));
        }

        [Test]
        public void Clear_RemovesAllSubscribers()
        {
            int callCount = 0;
            EventBus.Subscribe<EnemyKilledEvent>(_ => callCount++);
            EventBus.Subscribe<WaveCompletedEvent>(_ => callCount++);

            EventBus.Clear();

            EventBus.Publish(new EnemyKilledEvent());
            EventBus.Publish(new WaveCompletedEvent());
            Assert.AreEqual(0, callCount);
        }

        [Test]
        public void Publish_DifferentEventTypes_DoNotCrossfire()
        {
            int coinEvents = 0;
            int waveEvents = 0;
            EventBus.Subscribe<CurrencyChangedEvent>(_ => coinEvents++);
            EventBus.Subscribe<WaveStartedEvent>(_ => waveEvents++);

            EventBus.Publish(new CurrencyChangedEvent());

            Assert.AreEqual(1, coinEvents);
            Assert.AreEqual(0, waveEvents);
        }

        [Test]
        public void Publish_EventDataPassedCorrectly()
        {
            WaveStartedEvent received = default;
            EventBus.Subscribe<WaveStartedEvent>(e => received = e);

            EventBus.Publish(new WaveStartedEvent
            {
                WaveNumber = 42,
                EnemyCount = 100,
                IsSpecialWave = true
            });

            Assert.AreEqual(42, received.WaveNumber);
            Assert.AreEqual(100, received.EnemyCount);
            Assert.IsTrue(received.IsSpecialWave);
        }

        [Test]
        public void Subscribe_DuringPublish_DoesNotAffectCurrentDispatch()
        {
            int lateCallCount = 0;
            EventBus.Subscribe<GameSavedEvent>(_ =>
            {
                EventBus.Subscribe<GameSavedEvent>(_ => lateCallCount++);
            });

            EventBus.Publish(new GameSavedEvent());

            // The handler subscribed during publish should NOT have been called in this dispatch
            Assert.AreEqual(0, lateCallCount);
        }

        [Test]
        public void Unsubscribe_DuringPublish_DoesNotThrow()
        {
            Action<GameLoadedEvent> handler = null;
            int callCount = 0;
            handler = _ =>
            {
                callCount++;
                EventBus.Unsubscribe(handler);
            };

            EventBus.Subscribe(handler);
            Assert.DoesNotThrow(() => EventBus.Publish(new GameLoadedEvent()));
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void Unsubscribe_NotSubscribed_DoesNotThrow()
        {
            Action<CurrencyChangedEvent> handler = _ => { };
            Assert.DoesNotThrow(() => EventBus.Unsubscribe(handler));
        }

        [Test]
        public void Publish_MultipleTimesInSequence_AllDelivered()
        {
            int callCount = 0;
            EventBus.Subscribe<EnemyKilledEvent>(_ => callCount++);

            for (int i = 0; i < 100; i++)
                EventBus.Publish(new EnemyKilledEvent());

            Assert.AreEqual(100, callCount);
        }
    }
}
