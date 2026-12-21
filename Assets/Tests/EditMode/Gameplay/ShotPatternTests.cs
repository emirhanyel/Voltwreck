using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    /// <summary>Multishot fan and piercing.</summary>
    public class ShotPatternTests
    {
        private const float Tolerance = 1e-4f;

        [TestCase(0, 1, 0f)]
        [TestCase(0, 2, -3f)]
        [TestCase(1, 2, 3f)]
        [TestCase(0, 3, -6f)]
        [TestCase(1, 3, 0f)]
        [TestCase(2, 3, 6f)]
        public void AngleOffset_IsAnEvenFanAroundTheAim(int index, int count, float expected)
        {
            Assert.AreEqual(expected, SpreadPattern.AngleOffset(index, count, 6f), Tolerance);
        }

        [Test]
        public void Direction_TurnsCounterClockwise_AndKeepsLength()
        {
            // Two projectiles 180 degrees apart: the second one is turned by +90.
            Vector2 direction = SpreadPattern.Direction(Vector2.right, 1, 2, 180f);

            Assert.AreEqual(0f, direction.x, Tolerance);
            Assert.AreEqual(1f, direction.y, Tolerance);
        }

        [Test]
        public void Direction_OfASingleProjectile_IsTheAim()
        {
            var aim = new Vector2(0.6f, -0.8f);

            Assert.AreEqual(aim, SpreadPattern.Direction(aim, 0, 1, 6f));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void WithoutPierce_TheFirstTargetStopsIt(int pierce)
        {
            var tracker = new PierceTracker();
            tracker.Reset(pierce);

            Assert.IsFalse(tracker.RegisterHit(new object()));
        }

        [Test]
        public void WithPierce_ItPassesThatManyTargets()
        {
            var tracker = new PierceTracker();
            tracker.Reset(2);

            Assert.IsTrue(tracker.RegisterHit(new object()));
            Assert.IsTrue(tracker.RegisterHit(new object()));
            Assert.IsFalse(tracker.RegisterHit(new object()));
        }

        [Test]
        public void APassedTarget_CannotBeHitAgain()
        {
            var tracker = new PierceTracker();
            var target = new object();
            tracker.Reset(1);
            tracker.RegisterHit(target);

            Assert.IsFalse(tracker.CanHit(target));
            Assert.IsTrue(tracker.CanHit(new object()));
        }

        [Test]
        public void Reset_ForgetsTheLastFlight()
        {
            var tracker = new PierceTracker();
            var target = new object();
            tracker.Reset(1);
            tracker.RegisterHit(target);

            tracker.Reset(1);

            Assert.IsTrue(tracker.CanHit(target));
            Assert.IsTrue(tracker.RegisterHit(target));
        }
    }
}
