using Game.Gameplay.Cameras;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class TraumaShakeTests
    {
        private const float Tolerance = 1e-5f;
        private const float Frequency = 20f;

        [Test]
        public void AddTrauma_ClampsToOne_AndIgnoresNonPositive()
        {
            var shake = new TraumaShake();
            shake.AddTrauma(-1f);
            Assert.AreEqual(0f, shake.Trauma);

            shake.AddTrauma(0.7f);
            shake.AddTrauma(0.7f);
            Assert.AreEqual(1f, shake.Trauma);
        }

        [Test]
        public void Intensity_IsTraumaSquared()
        {
            var shake = new TraumaShake();
            shake.AddTrauma(0.5f);
            Assert.AreEqual(0.25f, shake.Intensity, Tolerance);
        }

        [Test]
        public void Tick_DecaysLinearly_DownToZero()
        {
            var shake = new TraumaShake();
            shake.AddTrauma(1f);
            shake.Tick(0.25f, 2f, Frequency);
            Assert.AreEqual(0.5f, shake.Trauma, Tolerance);

            shake.Tick(10f, 2f, Frequency);
            Assert.AreEqual(0f, shake.Trauma);
            Assert.AreEqual(Vector2.zero, shake.Offset(1f));
        }

        [Test]
        public void Tick_WithZeroDelta_HoldsShake()
        {
            var shake = new TraumaShake();
            shake.AddTrauma(1f);
            shake.Tick(0.1f, 1f, Frequency);
            float trauma = shake.Trauma;
            Vector2 offset = shake.Offset(1f);

            shake.Tick(0f, 1f, Frequency);
            Assert.AreEqual(trauma, shake.Trauma);
            Assert.AreEqual(offset, shake.Offset(1f));
        }

        [Test]
        public void Offset_StaysWithinBounds_AndMoves()
        {
            const float maxOffset = 0.8f;
            var shake = new TraumaShake();
            shake.AddTrauma(1f);
            bool moved = false;
            Vector2 previous = shake.Offset(maxOffset);

            for (int i = 0; i < 50; i++)
            {
                shake.Tick(0.016f, 1f, Frequency);
                Vector2 offset = shake.Offset(maxOffset);
                float limit = maxOffset * shake.Intensity + Tolerance;
                Assert.LessOrEqual(Mathf.Abs(offset.x), limit);
                Assert.LessOrEqual(Mathf.Abs(offset.y), limit);
                moved |= offset != previous;
                previous = offset;
            }

            Assert.IsTrue(moved);
        }

        [Test]
        public void Clear_StopsAtOnce()
        {
            var shake = new TraumaShake();
            shake.AddTrauma(1f);
            shake.Clear();
            Assert.AreEqual(0f, shake.Trauma);
            Assert.AreEqual(Vector2.zero, shake.Offset(1f));
        }
    }
}
