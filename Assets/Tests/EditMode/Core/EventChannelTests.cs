using Game.Core.Events;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Core
{
    public class EventChannelTests
    {
        // Test-only concrete channel: the generic base is abstract.
        private sealed class IntTestChannel : EventChannelSO<int> { }

        private IntTestChannel _intChannel;
        private VoidEventChannelSO _voidChannel;

        [SetUp]
        public void SetUp()
        {
            _intChannel = ScriptableObject.CreateInstance<IntTestChannel>();
            _voidChannel = ScriptableObject.CreateInstance<VoidEventChannelSO>();
        }

        [TearDown]
        public void TearDown()
        {
            // ScriptableObjects are engine objects: destroy them explicitly or they leak in the editor.
            Object.DestroyImmediate(_intChannel);
            Object.DestroyImmediate(_voidChannel);
        }

        [Test]
        public void Raise_DeliversPayloadToAllSubscribers()
        {
            int first = 0;
            int second = 0;
            _intChannel.OnEventRaised += v => first = v;
            _intChannel.OnEventRaised += v => second = v;

            _intChannel.Raise(42);

            Assert.That(first, Is.EqualTo(42));
            Assert.That(second, Is.EqualTo(42));
        }

        [Test]
        public void Raise_NoSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _intChannel.Raise(1));
            Assert.DoesNotThrow(() => _voidChannel.Raise());
        }

        [Test]
        public void Raise_AfterUnsubscribe_DoesNotNotify()
        {
            int calls = 0;
            void Handler(int _) => calls++;
            _intChannel.OnEventRaised += Handler;
            _intChannel.OnEventRaised -= Handler;

            _intChannel.Raise(1);

            Assert.That(calls, Is.EqualTo(0));
        }

        [Test]
        public void VoidChannel_Raise_NotifiesSubscribers()
        {
            int calls = 0;
            _voidChannel.OnEventRaised += () => calls++;

            _voidChannel.Raise();
            _voidChannel.Raise();

            Assert.That(calls, Is.EqualTo(2));
        }
    }
}
