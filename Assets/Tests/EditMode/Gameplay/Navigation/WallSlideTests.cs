using Game.Gameplay.Enemies.Navigation;
using NUnit.Framework;
using UnityEngine;
using S = Game.Tests.EditMode.Gameplay.Navigation.TestNavigationSettings;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    public class WallSlideTests
    {
        private const float Tolerance = 1e-3f;
        private const float CastRadius = 0.4f;

        private static WallSlide Probe(FakeNavigationWorld world, Vector2 position, Vector2 velocity, int side = 1)
        {
            var slide = new WallSlide();
            slide.Reset(side);
            slide.Probe(position, CastRadius, velocity, S.LookAhead, world);
            return slide;
        }

        [Test]
        public void NoWallAhead_LeavesVelocity()
        {
            var world = new FakeNavigationWorld().WithArena();
            var velocity = new Vector2(3f, 0f);
            WallSlide slide = Probe(world, Vector2.zero, velocity);

            Assert.That(slide.Apply(ref velocity), Is.True);
            Assert.That(slide.HasWall, Is.False);
            Assert.That(velocity, Is.EqualTo(new Vector2(3f, 0f)));
        }

        [Test]
        public void HeadOnIntoOuterWall_SlidesAlongItAtSameSpeed()
        {
            var world = new FakeNavigationWorld().WithArena();
            var velocity = new Vector2(3f, 0f);
            WallSlide slide = Probe(world, new Vector2(9f, 0f), velocity);

            Assert.That(slide.Apply(ref velocity), Is.True);
            Assert.That(velocity.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(Mathf.Abs(velocity.y), Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void AngledIntoWall_SlidesTheWayItWasGoing()
        {
            var world = new FakeNavigationWorld().WithArena();
            var velocity = new Vector2(3f, 1f);
            WallSlide slide = Probe(world, new Vector2(9f, 0f), velocity, side: -1);

            slide.Apply(ref velocity);

            Assert.That(velocity.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(velocity.y, Is.GreaterThan(0f));
        }

        [Test]
        public void IntoCorner_EscapesAlongTheFreeWall()
        {
            // Backing into the top-right corner (inner edges x = 9.5, y = 5.5).
            var world = new FakeNavigationWorld().WithArena();
            var velocity = new Vector2(3f, 3f);
            WallSlide slide = Probe(world, new Vector2(9f, 5f), velocity);

            Assert.That(slide.Apply(ref velocity), Is.True);
            Assert.That(slide.IsDeadEnd, Is.False);
            Assert.That(velocity.magnitude, Is.EqualTo(Mathf.Sqrt(18f)).Within(Tolerance));
            Assert.That(velocity.x < 0f || velocity.y < 0f, Is.True, $"moves out of the corner, got {velocity}");
        }

        [Test]
        public void MovingAwayFromProbedWall_LeavesVelocity()
        {
            var world = new FakeNavigationWorld().WithArena();
            WallSlide slide = Probe(world, new Vector2(9f, 0f), new Vector2(3f, 0f));
            var away = new Vector2(-3f, 0.5f);

            slide.Apply(ref away);

            Assert.That(away, Is.EqualTo(new Vector2(-3f, 0.5f)));
        }

        [Test]
        public void DeadEnd_ReturnsFalseAndStops()
        {
            // A pocket open only to the bottom.
            var world = new FakeNavigationWorld()
                .AddWall(FakeNavigationWorld.Box(new Vector2(0f, 0.75f), new Vector2(2f, 0.5f)))
                .AddWall(FakeNavigationWorld.Box(new Vector2(-0.75f, 0f), new Vector2(0.5f, 2f)))
                .AddWall(FakeNavigationWorld.Box(new Vector2(0.75f, 0f), new Vector2(0.5f, 2f)));
            var velocity = new Vector2(0f, 3f);
            WallSlide slide = Probe(world, Vector2.zero, velocity);

            Assert.That(slide.Apply(ref velocity), Is.False);
            Assert.That(slide.IsDeadEnd, Is.True);
            Assert.That(velocity, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void TouchingWall_MovingAlongIt_IsNotBlocked()
        {
            // Body (radius 0.45) resting against the right wall; the cast radius leaves the skin free.
            var world = new FakeNavigationWorld().WithArena();
            var velocity = new Vector2(0f, 3f);
            WallSlide slide = Probe(world, new Vector2(9.5f - 0.45f, 0f), velocity);

            Assert.That(slide.HasWall, Is.False);
        }
    }
}
