using NUnit.Framework;
using UnityEcosystem.Core.Events;

namespace UnityEcosystem.Tests
{
    public class EventBusTests
    {
        private struct MockEvent : IEvent
        {
            public int Value;
            public MockEvent(int val) { Value = val; }
        }

        [SetUp]
        public void Setup()
        {
            EventBus.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void EventBus_SubscribeAndPublish_TriggersHandler()
        {
            // Arrange
            int triggeredValue = 0;
            System.Action<MockEvent> handler = e => triggeredValue = e.Value;
            EventBus.Subscribe(handler);

            // Act
            EventBus.Publish(new MockEvent(42));

            // Assert
            Assert.AreEqual(42, triggeredValue);
        }

        [Test]
        public void EventBus_Unsubscribe_PreventsHandlerTrigger()
        {
            // Arrange
            int triggerCount = 0;
            System.Action<MockEvent> handler = e => triggerCount++;
            EventBus.Subscribe(handler);

            // Act
            EventBus.Publish(new MockEvent(1));
            EventBus.Unsubscribe(handler);
            EventBus.Publish(new MockEvent(2));

            // Assert
            Assert.AreEqual(1, triggerCount);
        }
    }
}
