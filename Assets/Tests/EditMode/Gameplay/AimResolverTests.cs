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
