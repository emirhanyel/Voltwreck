using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Navigation;
using NUnit.Framework;
using UnityEngine;
using S = Game.Tests.EditMode.Gameplay.Navigation.TestNavigationSettings;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    public class NavigationSteeringTests
    {
        private const float Tolerance = 1e-4f;
        private const float Step = 0.02f;
        private const float Speed = 3f;
        private const float PlayerRadius = 0.5f;
        private const int MaxNeighbours = 8;

        private static NavigationSteering Create(FakeNavigationWorld world, float radius, float firstCheckDelay = 0f)
        {
            var steering = new NavigationSteering(S.Default, world, world, MaxNeighbours);
            steering.SetBodyRadius(radius);
            steering.SetTargetRadius(PlayerRadius);
            steering.Reset(firstCheckDelay, Vector2.up, 1);
            return steering;
        }

        [Test]
        public void Update_QueriesOnlyOnCheckSteps_AboutTenTimesPerSecond()
        {
            var world = new FakeNavigationWorld().WithArena().AddWall(FakeNavigationWorld.ThinWall);
            NavigationSteering steering = Create(world, 0.5f);
            int checks = 0;

            for (int i = 0; i < 100; i++) // 2 seconds
            {
                world.ResetCounts();
                steering.Update(Step, new Vector2(2f, 0f), new Vector2(7f, 0f));
                steering.Refine(new Vector2(2f, 0f), new Vector2(Speed, 0f), Speed, out _);

                if (steering.CheckedThisStep)
                {
                    checks++;
                    Assert.That(world.QueryCount, Is.GreaterThan(0));
                }
                else
                {
                    Assert.That(world.QueryCount, Is.EqualTo(0), $"step {i} queried without a check");
                }
            }

            Assert.That(checks, Is.InRange(19, 21));
        }

        [Test]
        public void Reset_DifferentDelays_CheckOnDifferentSteps()
        {
            var world = new FakeNavigationWorld();
            NavigationSteering early = Create(world, 0.5f, firstCheckDelay: 0.01f);
            NavigationSteering late = Create(world, 0.5f, firstCheckDelay: 0.07f);

            early.Update(Step, Vector2.zero, Vector2.one);
            late.Update(Step, Vector2.zero, Vector2.one);

            Assert.That(early.CheckedThisStep, Is.True);
            Assert.That(late.CheckedThisStep, Is.False);
        }

        [Test]
        public void Waypoint_WithoutWall_FollowsMovingGoalBetweenChecks()
        {
            var world = new FakeNavigationWorld();
            NavigationSteering steering = Create(world, 0.5f);
            steering.Update(Step, Vector2.zero, new Vector2(5f, 0f));

            steering.Update(Step, Vector2.zero, new Vector2(5f, 1f));

            Assert.That(steering.CheckedThisStep, Is.False);
            Assert.That(steering.Waypoint, Is.EqualTo(new Vector2(5f, 1f)));
        }

        [Test]
        public void LineOfFire_UsesShotRadiusNotBodyRadius()
        {
            // Just above Wall_Thin's top (y = 2): too low for the body, high enough for a bullet.
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            NavigationSteering steering = Create(world, 0.5f);
            steering.SetLineOfFireRadius(0.15f);

            steering.Update(Step, new Vector2(2f, 2.3f), new Vector2(6f, 2.3f));

            Assert.That(steering.HasClearPath, Is.False);
            Assert.That(steering.HasLineOfFire, Is.True);
        }

        [Test]
        public void LineOfFire_ZeroRadius_FollowsClearPath()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            NavigationSteering steering = Create(world, 0.5f);

            steering.Update(Step, new Vector2(2f, 0f), new Vector2(6f, 0f));

            Assert.That(steering.HasClearPath, Is.False);
            Assert.That(steering.HasLineOfFire, Is.False);
        }

        [Test]
        public void Refine_NearbyEnemy_PushesAwayWithoutExceedingSpeed()
        {
            var world = new FakeNavigationWorld().AddNeighbour(new Vector2(1f, 0f), 0.5f);
            NavigationSteering steering = Create(world, 0.5f);
            steering.Update(Step, Vector2.zero, new Vector2(0f, 10f));

            Vector2 still = steering.Refine(Vector2.zero, Vector2.zero, Speed, out _);
            Vector2 moving = steering.Refine(Vector2.zero, new Vector2(0f, Speed), Speed, out _);

            Assert.That(still.x, Is.EqualTo(-S.SeparationWeight * Speed).Within(Tolerance));
            Assert.That(moving.magnitude, Is.LessThanOrEqualTo(Speed + Tolerance));
            Assert.That(moving.x, Is.LessThan(0f));
        }

        [TestCase(0.45f)]
        [TestCase(1.0f)]
        public void Chaser_StartingBehindThinWall_WalksAroundToThePlayer(float radius)
        {
            var world = new FakeNavigationWorld().WithArena().AddWall(FakeNavigationWorld.ThinWall);
            NavigationSteering steering = Create(world, radius);
            var player = new Vector2(7f, 0f);
            var position = new Vector2(3.95f - radius, 0.1f); // touching Wall_Thin's left face
            Rect wallInterior = Shrink(FakeNavigationWorld.ThinWall, -(radius - S.CastSkin));

            bool reached = false;
            for (int i = 0; i < 500 && !reached; i++) // 10 seconds
            {
                steering.Update(Step, position, player);
                Vector2 desired = ChaserSteering.DesiredVelocity(position, steering.Waypoint, Speed);
                position += steering.Refine(position, desired, Speed, out _) * Step;

                Assert.That(wallInterior.Contains(position), Is.False, $"walked into Wall_Thin at step {i}: {position}");
                reached = Vector2.Distance(position, player) <= radius + PlayerRadius + 0.05f;
            }

            Assert.That(reached, Is.True, $"stuck at {position}");
        }

        // Negative amounts grow the rect.
        private static Rect Shrink(Rect r, float by) => new Rect(r.xMin + by, r.yMin + by, r.width - 2f * by, r.height - 2f * by);
    }
}
