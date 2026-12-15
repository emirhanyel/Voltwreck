using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class GunnerSteeringTests
    {
        private const float Tolerance = 1e-4f;
        private const float Min = 4f;
        private const float Max = 7f;
        private const float Speed = 3f;
        private const float StrafeSpeed = 1.5f;

        [TestCase(0f, RangeBand.TooClose)]
        [TestCase(3.99f, RangeBand.TooClose)]
        [TestCase(4f, RangeBand.InBand)]
        [TestCase(5.5f, RangeBand.InBand)]
        [TestCase(7f, RangeBand.InBand)]
        [TestCase(7.01f, RangeBand.TooFar)]
        public void Classify_UsesInclusiveBand(float distance, RangeBand expected)
        {
            Assert.That(GunnerSteering.Classify(distance, Min, Max), Is.EqualTo(expected));
        }

        [Test]
        public void DesiredVelocity_TooClose_BacksAwayAtSpeed()
        {
            // Target 2 units to the right: move left.
            Vector2 v = GunnerSteering.DesiredVelocity(Vector2.zero, new Vector2(2f, 0f), Min, Max, Speed, StrafeSpeed, 1);

            Assert.That(v.x, Is.EqualTo(-Speed).Within(Tolerance));
            Assert.That(v.y, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_TooFar_ApproachesAtSpeed()
        {
            Vector2 v = GunnerSteering.DesiredVelocity(Vector2.zero, new Vector2(0f, 10f), Min, Max, Speed, StrafeSpeed, 1);

            Assert.That(v.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(v.y, Is.EqualTo(Speed).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_InBand_StrafesPerpendicularAtStrafeSpeed()
        {
            Vector2 toTarget = new Vector2(3f, 4f); // distance 5
            Vector2 v = GunnerSteering.DesiredVelocity(Vector2.zero, toTarget, Min, Max, Speed, StrafeSpeed, 1);

            Assert.That(Vector2.Dot(v, toTarget), Is.EqualTo(0f).Within(Tolerance));
            Assert.That(v.magnitude, Is.EqualTo(StrafeSpeed).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_InBand_PositiveSignStrafesToTheLeft()
        {
            // Target to the right: +1 strafes to the enemy's left (up), i.e. clockwise around the target.
            Vector2 v = GunnerSteering.DesiredVelocity(Vector2.zero, new Vector2(5f, 0f), Min, Max, Speed, StrafeSpeed, 1);

            Assert.That(v.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(v.y, Is.EqualTo(StrafeSpeed).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_InBand_NegativeSignReversesStrafe()
        {
            Vector2 target = new Vector2(5f, 0f);
            Vector2 plus = GunnerSteering.DesiredVelocity(Vector2.zero, target, Min, Max, Speed, StrafeSpeed, 1);
            Vector2 minus = GunnerSteering.DesiredVelocity(Vector2.zero, target, Min, Max, Speed, StrafeSpeed, -1);

            Assert.That((plus + minus).magnitude, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_OnTarget_IsZero()
        {
            Vector2 v = GunnerSteering.DesiredVelocity(new Vector2(2f, 2f), new Vector2(2f, 2f), Min, Max, Speed, StrafeSpeed, 1);

            Assert.That(v, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void DesiredVelocity_ZeroWidthBand_StillStrafesAtExactDistance()
        {
            Vector2 v = GunnerSteering.DesiredVelocity(Vector2.zero, new Vector2(5f, 0f), 5f, 5f, Speed, StrafeSpeed, 1);

            Assert.That(v.magnitude, Is.EqualTo(StrafeSpeed).Within(Tolerance));
            Assert.That(v.x, Is.EqualTo(0f).Within(Tolerance));
        }
    }
}
