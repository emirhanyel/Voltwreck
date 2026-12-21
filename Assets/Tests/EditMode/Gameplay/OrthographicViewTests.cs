using Game.Gameplay.Cameras;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class OrthographicViewTests
    {
        private const float Tolerance = 1e-4f;
        private const float Size = 5f;

        // 200 x 100 pixels showing 20 x 10 units: 10 pixels per unit.
        private static readonly Rect View = new Rect(0f, 0f, 200f, 100f);

        private static void AssertVector(Vector2 expected, Vector2 actual)
        {
            Assert.That(actual.x, Is.EqualTo(expected.x).Within(Tolerance), "x");
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(Tolerance), "y");
        }

        [Test]
        public void HalfSize_UsesTheAspectForTheWidth()
        {
            AssertVector(new Vector2(14f, 7f), OrthographicView.HalfSize(7f, 2f));
        }

        [TestCase(3f, -2f, 100f, 50f)]
        [TestCase(-7f, -7f, 0f, 0f)]
        [TestCase(-9f, -2f, -20f, 50f)] // off screen to the left
        public void WorldToScreen_MapsUnitsAroundTheCamera(float worldX, float worldY, float x, float y)
        {
            AssertVector(new Vector2(x, y),
                OrthographicView.WorldToScreen(new Vector2(worldX, worldY), View, new Vector2(3f, -2f), Size));
        }

        [Test]
        public void WorldToScreen_WithoutSize_IsTheViewCenter()
        {
            AssertVector(View.center, OrthographicView.WorldToScreen(Vector2.one, View, Vector2.zero, 0f));
        }

        [TestCase(100f, 50f, 3f, -2f)]
        [TestCase(0f, 0f, -7f, -7f)]
        [TestCase(200f, 100f, 13f, 3f)]
        [TestCase(110f, 50f, 4f, -2f)]
        public void ScreenToWorld_MapsPixelsAroundTheCamera(float x, float y, float worldX, float worldY)
        {
            Vector2 world = OrthographicView.ScreenToWorld(new Vector2(x, y), View, new Vector2(3f, -2f), Size);

            AssertVector(new Vector2(worldX, worldY), world);
        }

        [Test]
        public void ScreenToWorld_OffsetView_IsRelativeToItsCenter()
        {
            var view = new Rect(50f, 20f, 200f, 100f);

            AssertVector(Vector2.zero, OrthographicView.ScreenToWorld(new Vector2(150f, 70f), view, Vector2.zero, Size));
        }

        [Test]
        public void ScreenToWorld_EmptyView_ReturnsTheCameraPosition()
        {
            AssertVector(Vector2.one, OrthographicView.ScreenToWorld(new Vector2(5f, 5f), default, Vector2.one, Size));
        }

        [Test]
        public void ScreenToWorld_MatchesUnitysCamera()
        {
            var gameObject = new GameObject("Camera");
            try
            {
                var camera = gameObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 7f;
                camera.transform.position = new Vector3(1.5f, -0.5f, -10f);
                Rect view = camera.pixelRect;
                Vector2 screen = view.min + Vector2.Scale(view.size, new Vector2(0.8f, 0.3f));

                Vector2 expected = camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
                Vector2 actual = OrthographicView.ScreenToWorld(screen, view, camera.transform.position, 7f);

                Assert.That(Vector2.Distance(expected, actual), Is.LessThan(1e-2f));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }
    }
}
