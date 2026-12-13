using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class ChaserSteeringTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void DesiredVelocity_PointsAtTargetWithSpeedLength()
        {
            Vector2 velocity = ChaserSteering.DesiredVelocity(new Vector2(1f, 1f), new Vector2(4f, 5f), 2f);

            Assert.That(velocity.x, Is.EqualTo(1.2f).Within(Tolerance));
            Assert.That(velocity.y, Is.EqualTo(1.6f).Within(Tolerance));
        }

        [Test]
        public void DesiredVelocity_OnTarget_IsZero()
        {
            Vector2 velocity = ChaserSteering.DesiredVelocity(new Vector2(3f, 3f), new Vector2(3f, 3f), 5f);

            Assert.That(velocity, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void DesiredVelocity_FarTarget_IsNotFasterThanSpeed()
        {
            Vector2 velocity = ChaserSteering.DesiredVelocity(Vector2.zero, new Vector2(1000f, -1000f), 3f);

            Assert.That(velocity.magnitude, Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Steer_EnoughAcceleration_ReachesDesired()
        {
            Vector2 result = ChaserSteering.Steer(Vector2.zero, new Vector2(3f, 0f), 100f, 0.1f);

            Assert.That(result.x, Is.EqualTo(3f).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void Steer_LimitedByAccelerationTimesDeltaTime()
        {
            // Max change = 10 * 0.1 = 1 unit/s toward the desired velocity.
            Vector2 result = ChaserSteering.Steer(Vector2.zero, new Vector2(0f, 5f), 10f, 0.1f);

            Assert.That(result.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Steer_Reversing_ChangesAlongTheDifference()
        {
            Vector2 result = ChaserSteering.Steer(new Vector2(4f, 0f), new Vector2(-4f, 0f), 20f, 0.1f);

            Assert.That(result.x, Is.EqualTo(2f).Within(Tolerance));
        }

        [TestCase(0f, 10f)]
        [TestCase(0.1f, 0f)]
        [TestCase(-0.1f, 10f)]
        public void Steer_NoAllowedChange_KeepsCurrent(float deltaTime, float acceleration)
        {
            var current = new Vector2(1f, 2f);

            Vector2 result = ChaserSteering.Steer(current, new Vector2(-5f, 5f), acceleration, deltaTime);

            Assert.That(result, Is.EqualTo(current));
        }
    }
}
