using Game.Gameplay.Cameras;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class CameraClampTests
    {
        private const float Tolerance = 1e-4f;

        // 40 x 20, centered on (5, 0).
        private static readonly Rect Bounds = new Rect(-15f, -10f, 40f, 20f);

        private static void AssertClamp(Vector2 expected, Vector2 position, Vector2 halfView, Rect bounds)
        {
            Vector2 actual = CameraClamp.Clamp(position, halfView, bounds);
            Assert.That(actual.x, Is.EqualTo(expected.x).Within(Tolerance), "x");
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(Tolerance), "y");
        }

        [Test]
        public void Inside_IsUnchanged()
        {
            AssertClamp(new Vector2(6f, -2f), new Vector2(6f, -2f), new Vector2(8f, 5f), Bounds);
        }

        [TestCase(-100f, -100f, -7f, -5f)]
        [TestCase(100f, 100f, 17f, 5f)]
        public void Outside_StopsWhereTheViewTouchesTheEdge(float x, float y, float expectedX, float expectedY)
        {
            AssertClamp(new Vector2(expectedX, expectedY), new Vector2(x, y), new Vector2(8f, 5f), Bounds);
        }

        [Test]
        public void ViewWiderThanBounds_CentersOnlyThatAxis()
        {
            AssertClamp(new Vector2(5f, 3f), new Vector2(-12f, 3f), new Vector2(25f, 5f), Bounds);
        }

        [Test]
        public void ViewTallerThanBounds_CentersOnlyThatAxis()
        {
            AssertClamp(new Vector2(6f, 0f), new Vector2(6f, 9f), new Vector2(8f, 11f), Bounds);
        }

        [Test]
        public void ViewExactlyTheBounds_IsCentered()
        {
            AssertClamp(new Vector2(5f, 0f), new Vector2(50f, 50f), new Vector2(20f, 10f), Bounds);
        }

        [Test]
        public void CurrentArena_OnA20By9Phone_IsCentered()
        {
            Vector2 halfView = OrthographicView.HalfSize(7f, 20f / 9f);

            AssertClamp(Vector2.zero, new Vector2(9f, -5f), halfView, new Rect(-10.5f, -6.5f, 21f, 13f));
        }
    }
}
