using System;
using Game.Core.Collections;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class RingBufferTests
    {
        [Test]
        public void Dequeue_ReturnsOldestFirst()
        {
            var ring = new RingBuffer<int>(3);
            ring.Enqueue(1);
            ring.Enqueue(2);

            Assert.AreEqual(1, ring.Peek());
            Assert.AreEqual(1, ring.Dequeue());
            Assert.AreEqual(2, ring.Dequeue());
            Assert.AreEqual(0, ring.Count);
        }

        [Test]
        public void RecyclingOldestWhenFull_KeepsNewest_AcrossWrapAround()
        {
            var ring = new RingBuffer<int>(3);
            for (int i = 0; i < 10; i++)
            {
                if (ring.IsFull)
                {
                    Assert.AreEqual(i - 3, ring.Dequeue());
                }

                ring.Enqueue(i);
                Assert.LessOrEqual(ring.Count, ring.Capacity);
            }

            Assert.AreEqual(7, ring.Dequeue());
            Assert.AreEqual(8, ring.Dequeue());
            Assert.AreEqual(9, ring.Dequeue());
        }

        [Test]
        public void Enqueue_WhenFull_Throws()
        {
            var ring = new RingBuffer<int>(1);
            ring.Enqueue(1);
            Assert.IsTrue(ring.IsFull);
            Assert.Throws<InvalidOperationException>(() => ring.Enqueue(2));
        }

        [Test]
        public void EmptyAccess_Throws()
        {
            var ring = new RingBuffer<int>(1);
            Assert.Throws<InvalidOperationException>(() => ring.Peek());
            Assert.Throws<InvalidOperationException>(() => ring.Dequeue());
        }

        [Test]
        public void CapacityBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RingBuffer<int>(0));
        }
    }
}
