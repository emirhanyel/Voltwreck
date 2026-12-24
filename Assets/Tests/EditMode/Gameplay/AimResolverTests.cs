using Game.Core.Events;
using Game.Editor.Ui;
using Game.Gameplay.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class AimResolverTests
    {
        private const float Tolerance = 1e-4f;
        private const float Deadzone = 0.2f;
        private const float AutoFire = 0.5f;

        private AimResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _resolver = new AimResolver(Deadzone, AutoFire);
        }

        private static void AssertDirection(Vector2 expected, Vector2 actual)
        {
            Assert.That(actual.x, Is.EqualTo(expected.x).Within(Tolerance), "x");
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(Tolerance), "y");
        }

        // --- Source selection ---

        [Test]
        public void SelectSource_PointerInput_SwitchesToPointer()
        {
            Assert.That(_resolver.SelectSource(AimSource.Stick, true, Vector2.zero), Is.EqualTo(AimSource.Pointer));
        }

        [Test]
        public void SelectSource_StickPastDeadzone_SwitchesToStick()
        {
            Assert.That(_resolver.SelectSource(AimSource.Pointer, false, new Vector2(0.5f, 0f)), Is.EqualTo(AimSource.Stick));
        }

        [Test]
        public void SelectSource_StickDrift_KeepsPointer()
        {
            Assert.That(_resolver.SelectSource(AimSource.Pointer, false, new Vector2(0.05f, 0.05f)), Is.EqualTo(AimSource.Pointer));
        }

        [Test]
        public void SelectSource_StickReleased_KeepsStick()
        {
            Assert.That(_resolver.SelectSource(AimSource.Stick, false, Vector2.zero), Is.EqualTo(AimSource.Stick));
        }

        // --- Pointer ---

        [Test]
        public void Resolve_Pointer_PointsFromOriginToPointer()
        {
            AimResult result = _resolver.Resolve(AimSource.Pointer, Vector2.zero, new Vector2(3f, 5f),
                new Vector2(3f, 1f), Vector2.zero, Vector2.right);

            AssertDirection(Vector2.up, result.Direction);
            Assert.That(result.AutoFire, Is.False);
        }

        [Test]
        public void Resolve_PointerOnOrigin_KeepsPreviousDirection()
        {
            AimResult result = _resolver.Resolve(AimSource.Pointer, Vector2.zero, new Vector2(2f, 2f),
                new Vector2(2f, 2f), Vector2.zero, Vector2.down);

            AssertDirection(Vector2.down, result.Direction);
        }

        [Test]
        public void Resolve_Pointer_IgnoresStickForAutoFire()
        {
            AimResult result = _resolver.Resolve(AimSource.Pointer, Vector2.right, Vector2.up,
                Vector2.zero, Vector2.zero, Vector2.right);

            Assert.That(result.AutoFire, Is.False);
        }

        [TestCase(float.PositiveInfinity, 0f)]
        [TestCase(0f, float.NegativeInfinity)]
        [TestCase(float.PositiveInfinity, float.PositiveInfinity)]
        [TestCase(float.NaN, 0f)]
        [TestCase(0f, float.NaN)]
        public void IsValidPointer_NotFinite_IsFalse(float x, float y)
        {
            Assert.IsFalse(AimResolver.IsValidPointer(new Vector2(x, y)));
        }

        [TestCase(0f, 0f)]
        [TestCase(-50f, 4000f)] // outside the window, but a real place
        public void IsValidPointer_Finite_IsTrue(float x, float y)
        {
            Assert.IsTrue(AimResolver.IsValidPointer(new Vector2(x, y)));
        }

        // The component with a real camera: Unity's "out of view frustum" error would fail the test.
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        [TestCase(float.NaN)]
        public void PlayerAim_PointerNotFinite_KeepsTheLastDirection_AndOtherInputStillWorks(float bad)
        {
            var cameraObject = new GameObject("Camera", typeof(Camera));
            var player = new GameObject("Player");
            try
            {
                cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                var camera = cameraObject.GetComponent<Camera>();
                camera.orthographic = true;
                var aim = player.AddComponent<PlayerAim>();
                SerializedWiring.Set(aim, "_camera", camera);
                SerializedWiring.Set(aim, "_weaponPivot", player.transform);
                aim.Initialize(Deadzone, AutoFire);
                var outside = new Vector2(bad, bad);

                aim.Tick(Vector2.zero, true, camera.WorldToScreenPoint(Vector3.up), default, Vector2.zero);
                AssertDirection(Vector2.up, aim.Direction);

                aim.Tick(Vector2.zero, true, outside, default, Vector2.right);
                AssertDirection(Vector2.up, aim.Direction);
                Assert.IsFalse(aim.AutoFire);

                var finger = new AimTouchInfo(camera.WorldToScreenPoint(Vector3.left));
                aim.Tick(Vector2.zero, true, outside, finger, Vector2.zero);
                AssertDirection(Vector2.left, aim.Direction);
                Assert.IsTrue(aim.AutoFire, "touch");

                aim.Tick(Vector2.down, false, outside, default, Vector2.zero);
                AssertDirection(Vector2.down, aim.Direction);
                Assert.IsTrue(aim.AutoFire, "stick");
            }
            finally
            {
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(cameraObject);
            }
        }

        // --- Stick ---

        [Test]
        public void Resolve_StickPastDeadzone_UsesNormalizedStick()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, new Vector2(0f, -0.3f), Vector2.zero,
                Vector2.zero, Vector2.right, Vector2.right);

            AssertDirection(Vector2.down, result.Direction);
        }

        [Test]
        public void Resolve_StickBelowAutoFire_DoesNotAutoFire()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, new Vector2(0.3f, 0f), Vector2.zero,
                Vector2.zero, Vector2.zero, Vector2.right);

            Assert.That(result.AutoFire, Is.False);
        }

        [Test]
        public void Resolve_StickAtAutoFireThreshold_AutoFires()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, new Vector2(0f, AutoFire), Vector2.zero,
                Vector2.zero, Vector2.zero, Vector2.right);

            Assert.That(result.AutoFire, Is.True);
        }

        [Test]
        public void Resolve_IdleStick_FacesMoveDirection()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, new Vector2(0.05f, 0f), Vector2.zero,
                Vector2.zero, new Vector2(-1f, 0f), Vector2.up);

            AssertDirection(Vector2.left, result.Direction);
            Assert.That(result.AutoFire, Is.False);
        }

        [Test]
        public void Resolve_IdleStickNoMove_KeepsPreviousDirection()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, Vector2.zero, Vector2.zero,
                Vector2.zero, Vector2.zero, new Vector2(0f, 2f));

            AssertDirection(Vector2.up, result.Direction);
        }

        [Test]
        public void Resolve_NoPreviousDirection_DefaultsToRight()
        {
            AimResult result = _resolver.Resolve(AimSource.Stick, Vector2.zero, Vector2.zero,
                Vector2.zero, Vector2.zero, Vector2.zero);

            AssertDirection(Vector2.right, result.Direction);
        }

        [Test]
        public void Resolve_ZeroDeadzone_ZeroStick_DoesNotProduceNaN()
        {
            var resolver = new AimResolver(0f, 0f);

            AimResult result = resolver.Resolve(AimSource.Stick, Vector2.zero, Vector2.zero,
                Vector2.zero, Vector2.zero, Vector2.left);

            AssertDirection(Vector2.left, result.Direction);
        }

        // --- Touch ---

        [Test]
        public void Resolve_Touch_PointsAtFingerAndFires()
        {
            AimResult result = _resolver.Resolve(AimSource.Touch, Vector2.zero, new Vector2(3f, -2f),
                new Vector2(3f, 1f), Vector2.right, Vector2.right);

            AssertDirection(Vector2.down, result.Direction);
            Assert.IsTrue(result.AutoFire);
        }

        [Test]
        public void Resolve_TouchOnThePlayer_KeepsDirectionAndFires()
        {
            AimResult result = _resolver.Resolve(AimSource.Touch, Vector2.zero, Vector2.one,
                Vector2.one, Vector2.zero, Vector2.up);

            AssertDirection(Vector2.up, result.Direction);
            Assert.IsTrue(result.AutoFire);
        }

        // --- Angle ---

        [TestCase(1f, 0f, 0f)]
        [TestCase(0f, 1f, 90f)]
        [TestCase(-1f, 0f, 180f)]
        [TestCase(0f, -1f, -90f)]
        public void ToAngleDegrees_CardinalDirections(float x, float y, float expected)
        {
            Assert.That(AimResolver.ToAngleDegrees(new Vector2(x, y)), Is.EqualTo(expected).Within(Tolerance));
        }
    }
}
