using Game.UI.Layout;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    public class SafeAreaMathTests
    {
        private static void AssertVector(Vector2 expected, Vector2 actual)
        {
            Assert.AreEqual(expected.x, actual.x, 1e-5f, "x");
            Assert.AreEqual(expected.y, actual.y, 1e-5f, "y");
        }

        [Test]
        public void FullScreenSafeArea_GivesFullAnchors()
        {
            SafeAreaMath.ToAnchors(new Rect(0, 0, 2400, 1080), new Vector2(2400, 1080), out Vector2 min, out Vector2 max);

            AssertVector(Vector2.zero, min);
            AssertVector(Vector2.one, max);
        }

        [Test]
        public void LandscapeNotchOnLeft_InsetsLeftAnchor()
        {
            // 2400x1080 landscape phone with a 120 px notch on the left and 60 px gesture bar at the bottom.
            SafeAreaMath.ToAnchors(new Rect(120, 60, 2280, 1020), new Vector2(2400, 1080), out Vector2 min, out Vector2 max);

            AssertVector(new Vector2(0.05f, 60f / 1080f), min);
            AssertVector(Vector2.one, max);
        }

        [Test]
        public void LandscapeNotchOnRight_InsetsRightAnchor()
        {
            // The same phone flipped: the notch moves to the other side.
            SafeAreaMath.ToAnchors(new Rect(0, 60, 2280, 1020), new Vector2(2400, 1080), out Vector2 min, out Vector2 max);

            AssertVector(new Vector2(0f, 60f / 1080f), min);
            AssertVector(new Vector2(0.95f, 1f), max);
        }

        [Test]
        public void SafeAreaOutsideScreen_IsClamped()
        {
            SafeAreaMath.ToAnchors(new Rect(-10, -10, 3000, 2000), new Vector2(2400, 1080), out Vector2 min, out Vector2 max);

            AssertVector(Vector2.zero, min);
            AssertVector(Vector2.one, max);
        }

        [TestCase(0f, 1080f)]
        [TestCase(2400f, 0f)]
        public void ZeroScreenSize_GivesFullAnchors(float width, float height)
        {
            SafeAreaMath.ToAnchors(new Rect(10, 10, 100, 100), new Vector2(width, height), out Vector2 min, out Vector2 max);

            AssertVector(Vector2.zero, min);
            AssertVector(Vector2.one, max);
        }
    }
}
