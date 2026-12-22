using Game.Gameplay.Enemies.Navigation;
using NUnit.Framework;
using UnityEngine;
using S = Game.Tests.EditMode.Gameplay.Navigation.TestNavigationSettings;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    public class DetourPlannerTests
    {
        private const float Tolerance = 1e-4f;
        private const float Radius = 0.5f;
        private const float TargetRadius = 0.5f;

        // Wall_Thin spans x 3.95..4.05, y -2..2.
        private const float ThinLeft = 3.95f;
        private const float ThinRight = 4.05f;
        private const float ThinTop = 2f;
        private const float ThinBottom = -2f;

        private static DetourPlanner Create() => new DetourPlanner(S.CornerMargin, S.CommitSeconds, S.SwitchCostRatio, S.CornerArriveDistance);

        private static void Plan(DetourPlanner planner, Vector2 position, Vector2 goal, IWallQuery walls, float radius = Radius)
        {
            planner.Plan(position, goal, radius, radius - S.CastSkin, TargetRadius, walls);
        }

        private static float Inflate(float radius) => radius + S.CornerMargin;

        [Test]
        public void Plan_NoWallInTheWay_PathIsClearWithoutDetour()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();

            Plan(planner, new Vector2(0f, 4f), new Vector2(8f, 4f), world);

            Assert.That(planner.PathClear, Is.True);
            Assert.That(planner.HasDetour, Is.False);
        }

        [Test]
        public void Plan_ThinWallBetween_GoesToNearCornerOfCheaperEnd()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();

            // Both slightly above the wall's middle: the top end is shorter.
            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);

            Assert.That(planner.PathClear, Is.False);
            Assert.That(planner.HasDetour, Is.True);
            Assert.That(planner.End, Is.EqualTo(1));
            Assert.That(planner.Waypoint.x, Is.EqualTo(ThinLeft - Inflate(Radius)).Within(Tolerance));
            Assert.That(planner.Waypoint.y, Is.EqualTo(ThinTop + Inflate(Radius)).Within(Tolerance));
        }

        [Test]
        public void Plan_BelowTheMiddle_PicksBottomEnd()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();

            Plan(planner, new Vector2(2f, -0.5f), new Vector2(6f, -0.5f), world);

            Assert.That(planner.End, Is.EqualTo(-1));
            Assert.That(planner.Waypoint.y, Is.EqualTo(ThinBottom - Inflate(Radius)).Within(Tolerance));
        }

        [Test]
        public void Plan_AtNearCorner_GoesToGoalSideCornerOnceVisible()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            var nearCorner = new Vector2(ThinLeft - Inflate(Radius), ThinTop + Inflate(Radius));

            Plan(planner, nearCorner, new Vector2(6f, 0.5f), world);

            Assert.That(planner.HasDetour, Is.True);
            Assert.That(planner.Waypoint.x, Is.EqualTo(ThinRight + Inflate(Radius)).Within(Tolerance));
            Assert.That(planner.Waypoint.y, Is.EqualTo(ThinTop + Inflate(Radius)).Within(Tolerance));
        }

        [Test]
        public void Plan_CheaperEndFlipsDuringCommitment_KeepsChosenEnd()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.2f), new Vector2(6f, 0.2f), world);
            Assert.That(planner.End, Is.EqualTo(1), "setup");

            // The player crosses the middle: the bottom end is now (slightly) shorter.
            planner.Tick(S.CommitSeconds * 0.5f);
            Plan(planner, new Vector2(2f, -1.5f), new Vector2(6f, -1.5f), world);

            Assert.That(planner.End, Is.EqualTo(1));
        }

        [Test]
        public void Plan_AfterCommitment_SlightlyCheaperOtherEnd_KeepsChosenEnd()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.2f), new Vector2(6f, 0.2f), world);

            planner.Tick(S.CommitSeconds + 0.1f);
            Plan(planner, new Vector2(2f, -0.2f), new Vector2(6f, -0.2f), world);

            Assert.That(planner.End, Is.EqualTo(1), "hysteresis: the bottom isn't clearly shorter");
        }

        [Test]
        public void Plan_AfterCommitment_ClearlyCheaperOtherEnd_Switches()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.2f), new Vector2(6f, 0.2f), world);

            planner.Tick(S.CommitSeconds + 0.1f);
            Plan(planner, new Vector2(2f, -1.5f), new Vector2(6f, -1.5f), world);

            Assert.That(planner.End, Is.EqualTo(-1));
        }

        [Test]
        public void Plan_CheaperEndClosedOff_UsesOtherEnd()
        {
            // A wide block over Wall_Thin's top end.
            var world = new FakeNavigationWorld()
                .AddWall(FakeNavigationWorld.ThinWall)
                .AddWall(FakeNavigationWorld.Box(new Vector2(4f, 3f), new Vector2(3f, 1f)));
            var planner = Create();

            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);

            Assert.That(planner.HasDetour, Is.True);
            Assert.That(planner.End, Is.EqualTo(-1));
        }

        [Test]
        public void Plan_BothEndsClosedOff_ReportsBlockedWithoutDetour()
        {
            var world = new FakeNavigationWorld()
                .AddWall(FakeNavigationWorld.ThinWall)
                .AddWall(FakeNavigationWorld.Box(new Vector2(4f, 3f), new Vector2(3f, 1f)))
                .AddWall(FakeNavigationWorld.Box(new Vector2(4f, -3f), new Vector2(3f, 1f)));
            var planner = Create();

            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);

            Assert.That(planner.PathClear, Is.False);
            Assert.That(planner.HasDetour, Is.False);
        }

        [Test]
        public void Plan_PathClearsAgain_DropsDetour()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);

            Plan(planner, new Vector2(4.8f, 2.75f), new Vector2(6f, 0.5f), world);

            Assert.That(planner.PathClear, Is.True);
            Assert.That(planner.HasDetour, Is.False);
        }

        [Test]
        public void Plan_BossRadius_KeepsCornersFurtherOut()
        {
            const float bossRadius = 1f;
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();

            Plan(planner, new Vector2(1f, 0.5f), new Vector2(7f, 0.5f), world, bossRadius);

            Assert.That(planner.HasDetour, Is.True);
            Assert.That(planner.Waypoint.x, Is.EqualTo(ThinLeft - Inflate(bossRadius)).Within(Tolerance));
            Assert.That(planner.Waypoint.y, Is.EqualTo(ThinTop + Inflate(bossRadius)).Within(Tolerance));
        }

        [Test]
        public void Plan_PlayerHuggingOuterWall_IsNotBlocked()
        {
            var world = new FakeNavigationWorld().WithArena();
            var planner = Create();

            // Player touching the right wall (inner edge 9.5).
            Plan(planner, new Vector2(6f, 0f), new Vector2(9.5f - TargetRadius, 0f), world);

            Assert.That(planner.PathClear, Is.True);
        }

        [Test]
        public void Plan_GoalComesBackToThisSide_GoesStraightAtIt()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);
            Assert.That(planner.HasDetour, Is.True);

            // Hugging the wall: the path grazes it, but there is no corner to round any more.
            Plan(planner, new Vector2(ThinLeft - Radius, 1.9f), new Vector2(ThinLeft - TargetRadius + 0.02f, -1.5f), world);

            Assert.That(planner.PathClear, Is.True);
            Assert.That(planner.HasDetour, Is.False);
        }

        [Test]
        public void Reset_ForgetsDetour()
        {
            var world = new FakeNavigationWorld().AddWall(FakeNavigationWorld.ThinWall);
            var planner = Create();
            Plan(planner, new Vector2(2f, 0.5f), new Vector2(6f, 0.5f), world);

            planner.Reset();

            Assert.That(planner.HasDetour, Is.False);
            Assert.That(planner.PathClear, Is.True);
        }
    }
}
