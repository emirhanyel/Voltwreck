using Game.UI.Touch;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    public class FloatingStickMathTests
    {
        private const float Tolerance = 1e-4f;

        // A 2400 x 1080 phone with a 100 px notch on the left.
        private static readonly Rect SafeArea = new Rect(100f, 0f, 2300f, 1080f);

        private static void AssertVector(Vector2 expected, Vector2 actual)
        {
            Assert.That(actual.x, Is.EqualTo(expected.x).Within(Tolerance), "x");
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(Tolerance), "y");
        }

        [TestCase(0f, true)]
        [TestCase(1249f, true)]
        [TestCase(1250f, false)]
        [TestCase(2400f, false)]
        public void IsLeftHalf_SplitsAtTheMiddleOfTheSafeArea(float x, bool expected)
        {
            Assert.AreEqual(expected, FloatingStickMath.IsLeftHalf(new Vector2(x, 500f), SafeArea));
        }

        [Test]
        public void Value_AtOrigin_IsZero()
        {
            AssertVector(Vector2.zero, FloatingStickMath.Value(SafeArea.center, SafeArea.center, 130f));
        }

        [Test]
        public void Value_IsProportionalInsideTheRange()
        {
            AssertVector(new Vector2(0.5f, 0f),
                FloatingStickMath.Value(new Vector2(200f, 200f), new Vector2(265f, 200f), 130f));
        }

        [Test]
        public void Value_BeyondTheRange_HasLengthOne()
        {
            AssertVector(new Vector2(0.6f, -0.8f),
                FloatingStickMath.Value(Vector2.zero, new Vector2(600f, -800f), 130f));
        }

        [TestCase(0f)]
        [TestCase(-5f)]
        public void Value_NonPositiveRange_IsZero(float range)
        {
            AssertVector(Vector2.zero, FloatingStickMath.Value(Vector2.zero, Vector2.one, range));
        }

        [Test]
        public void ClampCircle_Inside_IsUnchanged()
        {
            AssertVector(new Vector2(500f, 500f), FloatingStickMath.ClampCircle(new Vector2(500f, 500f), 160f, SafeArea));
        }

        [Test]
        public void ClampCircle_InNotchCorner_MovesFullyInside()
        {
            AssertVector(new Vector2(260f, 160f), FloatingStickMath.ClampCircle(new Vector2(20f, 10f), 160f, SafeArea));
        }

        [Test]
        public void ClampCircle_LargerThanTheArea_IsCentered()
        {
            AssertVector(new Vector2(50f, 25f), FloatingStickMath.ClampCircle(Vector2.zero, 160f, new Rect(0f, 0f, 100f, 50f)));
        }
    }
}
