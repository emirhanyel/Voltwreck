using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class FacingMathTests
    {
        private const float Tolerance = 1e-3f;

        private static Vector2 FromAngle(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        // Compares as angles, so 180 and -180 are equal.
        private static void AssertAngle(float expected, float actual)
        {
            Assert.That(Mathf.DeltaAngle(expected, actual), Is.EqualTo(0f).Within(Tolerance), $"expected {expected}, was {actual}");
        }

        // --- TryGetAngle ---

        [TestCase(1f, 0f, 0f)]
        [TestCase(0f, 1f, 90f)]
        [TestCase(-1f, 0f, 180f)]
        [TestCase(0f, -1f, -90f)]
        [TestCase(1f, 1f, 45f)]
        [TestCase(-20f, -20f, -135f)]
        [TestCase(0.01f, 0f, 0f)]
        public void TryGetAngle_UsableDirection_GivesAngleFromPlusX(float x, float y, float expected)
        {
            Assert.That(FacingMath.TryGetAngle(new Vector2(x, y), out float angle), Is.True);
            AssertAngle(expected, angle);
        }

        [TestCase(0f, 0f)]
        [TestCase(1e-5f, -1e-5f)]
        public void TryGetAngle_AboutZero_IsFalse(float x, float y)
        {
            Assert.That(FacingMath.TryGetAngle(new Vector2(x, y), out float angle), Is.False);
            Assert.That(angle, Is.EqualTo(0f));
        }

        // --- TurnToward ---

        [TestCase(0f, 90f, 10f, 10f)]
        [TestCase(0f, -90f, 10f, -10f)]
        [TestCase(170f, -170f, 5f, 175f)]
        [TestCase(-170f, 170f, 5f, -175f)]
        [TestCase(175f, -170f, 10f, -175f)]
        [TestCase(-175f, 170f, 10f, 175f)]
        public void TurnToward_FarTarget_TurnsOneStepTheShortestWay(float current, float target, float step, float expected)
        {
            AssertAngle(expected, FacingMath.TurnToward(current, FromAngle(target), step));
        }

        [TestCase(80f, 90f)]
        [TestCase(175f, -175f)]
        [TestCase(90f, 90f)]
        public void TurnToward_WithinStep_LandsOnTarget(float current, float target)
        {
            AssertAngle(target, FacingMath.TurnToward(current, FromAngle(target), 45f));
        }

        [Test]
        public void TurnToward_FullTurns_StaysInRange()
        {
            float angle = 0f;
            for (int i = 1; i <= 100; i++)
            {
                angle = FacingMath.TurnToward(angle, FromAngle(i * 30f), 30f);

                Assert.That(angle, Is.InRange(-180f, 180f));
                Assert.That(Mathf.DeltaAngle(i * 30f, angle), Is.EqualTo(0f).Within(0.01f));
            }
        }

        [Test]
        public void TurnToward_ZeroDirection_KeepsCurrent()
        {
            Assert.That(FacingMath.TurnToward(37f, Vector2.zero, 10f), Is.EqualTo(37f));
        }

        [TestCase(0f)]
        [TestCase(-5f)]
        public void TurnToward_NoStep_KeepsCurrent(float step)
        {
            Assert.That(FacingMath.TurnToward(37f, Vector2.up, step), Is.EqualTo(37f));
        }

        // --- DirectionOrFallback ---

        [TestCase(2f)]
        [TestCase(0.5f)]
        public void DirectionOrFallback_FastEnough_UsesVelocity(float speed)
        {
            var velocity = new Vector2(speed, 0f);

            Assert.That(FacingMath.DirectionOrFallback(velocity, Vector2.up, 0.5f), Is.EqualTo(velocity));
        }

        [Test]
        public void DirectionOrFallback_TooSlow_UsesFallback()
        {
            Assert.That(FacingMath.DirectionOrFallback(new Vector2(0.1f, 0f), Vector2.up, 0.5f), Is.EqualTo(Vector2.up));
        }

        [Test]
        public void DirectionOrFallback_StoppedWithZeroThreshold_UsesFallback()
        {
            Assert.That(FacingMath.DirectionOrFallback(Vector2.zero, Vector2.up, 0f), Is.EqualTo(Vector2.up));
        }

        [Test]
        public void DirectionOrFallback_BothZero_IsZero()
        {
            Assert.That(FacingMath.DirectionOrFallback(Vector2.zero, Vector2.zero, 0.5f), Is.EqualTo(Vector2.zero));
        }
    }
}
