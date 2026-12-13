using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class ProjectileMotionTests
    {
        private const float Tolerance = 1e-5f;

        [Test]
        public void StepDistance_IsSpeedTimesDelta()
        {
            Assert.That(ProjectileMotion.StepDistance(20f, 0.05f), Is.EqualTo(1f).Within(Tolerance));
        }

        [TestCase(0f, 0.1f)]
        [TestCase(10f, 0f)]
        [TestCase(-10f, 0.1f)]
        [TestCase(10f, -0.1f)]
        public void StepDistance_NeverNegative(float speed, float deltaTime)
        {
            Assert.That(ProjectileMotion.StepDistance(speed, deltaTime), Is.EqualTo(0f));
        }

        [Test]
        public void Advance_MovesAlongDirection()
        {
            Vector2 result = ProjectileMotion.Advance(new Vector2(1f, 1f), Vector2.up, 2f);

            Assert.That(result.x, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Advance_UnnormalizedDirection_StillMovesExactDistance()
        {
            Vector2 result = ProjectileMotion.Advance(Vector2.zero, new Vector2(3f, 4f), 10f);

            Assert.That(result.x, Is.EqualTo(6f).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(8f).Within(Tolerance));
        }

        [Test]
        public void Advance_ZeroDirection_StaysPut()
        {
            Vector2 start = new Vector2(2f, -1f);

            Assert.That(ProjectileMotion.Advance(start, Vector2.zero, 5f), Is.EqualTo(start));
        }
    }
}
