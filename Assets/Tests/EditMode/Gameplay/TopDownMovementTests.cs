using Game.Gameplay.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class TopDownMovementTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Velocity_FullInput_EqualsSpeed()
        {
            Vector2 velocity = TopDownMovement.Velocity(Vector2.right, 6f);

            Assert.That(velocity.x, Is.EqualTo(6f).Within(Tolerance));
            Assert.That(velocity.y, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void Velocity_KeyboardDiagonal_NotFasterThanSpeed()
        {
            Vector2 velocity = TopDownMovement.Velocity(new Vector2(1f, 1f), 6f);

            Assert.That(velocity.magnitude, Is.EqualTo(6f).Within(Tolerance));
        }

        [Test]
        public void Velocity_HalfStick_HalfSpeed()
        {
            Vector2 velocity = TopDownMovement.Velocity(new Vector2(0f, 0.5f), 6f);

            Assert.That(velocity.magnitude, Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Velocity_NoInput_IsZero()
        {
            Assert.That(TopDownMovement.Velocity(Vector2.zero, 6f), Is.EqualTo(Vector2.zero));
        }
    }
}
