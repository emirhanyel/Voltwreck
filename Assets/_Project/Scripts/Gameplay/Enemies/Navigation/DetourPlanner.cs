using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Picks a waypoint around the wall between an enemy and its goal. Plain C#; walls come from an
    /// <see cref="IWallQuery"/>. Call <see cref="Plan"/> on each path check and <see cref="Tick"/> every step.
    /// </summary>
    /// <remarks>
    /// A blocking wall is treated as its bounding box. Its two ends lie along its long axis, and each end
    /// has two corners (pushed out by the body radius plus a margin): one on the enemy's side, one on the
    /// goal's side. The enemy picks the end with the shorter path around it, goes to the near corner,
    /// then to the goal-side corner as soon as it can see it.
    /// The chosen end is kept for a commitment time, and afterwards only a clearly cheaper other end
    /// makes it switch, so an enemy facing the middle of a wall doesn't flip between the two ends.
    /// </remarks>
    public sealed class DetourPlanner
    {
        // Two hits on boxes this close in position and size are the same wall.
        private const float SameWallTolerance = 0.01f;

        private readonly Countdown _commit = new Countdown();
        private readonly float _cornerMargin;
        private readonly float _commitSeconds;
        private readonly float _switchCostRatio;
        private Rect _wall;

        /// <param name="cornerMargin">Clearance from the corners, past the body radius.</param>
        /// <param name="commitSeconds">Seconds a chosen end is kept no matter what.</param>
        /// <param name="switchCostRatio">After that, the other end must cost less than this fraction of the current one.</param>
        public DetourPlanner(float cornerMargin, float commitSeconds, float switchCostRatio)
        {
            _cornerMargin = Mathf.Max(0f, cornerMargin);
            _commitSeconds = Mathf.Max(0f, commitSeconds);
            _switchCostRatio = Mathf.Clamp01(switchCostRatio);
            Reset();
        }

        /// <summary>False when the last plan found a wall between the enemy and the goal.</summary>
        public bool PathClear { get; private set; }

        /// <summary>True while walking around a wall; <see cref="Waypoint"/> is then a corner.</summary>
        public bool HasDetour { get; private set; }

        /// <summary>The corner to walk to. Only meaningful while <see cref="HasDetour"/>.</summary>
        public Vector2 Waypoint { get; private set; }

        /// <summary>The chosen end of the wall: +1 = max side of its long axis (top or right), -1 = min side.</summary>
        public int End { get; private set; }

        /// <summary>Forgets any detour. Call on spawn.</summary>
        public void Reset()
        {
            PathClear = true;
            HasDetour = false;
            End = 0;
            _commit.Start(0f);
        }

        /// <summary>Advances the commitment timer.</summary>
        public void Tick(float deltaTime)
        {
            _commit.Tick(deltaTime);
        }

        /// <summary>Checks the path to <paramref name="goal"/> and updates the detour.</summary>
        /// <param name="bodyRadius">The enemy's radius: corners keep this much clearance (plus the margin).</param>
        /// <param name="castRadius">Radius used for the casts (the body radius minus the skin).</param>
        /// <param name="targetRadius">The goal's radius: the path check ends where the two would touch.</param>
        public void Plan(Vector2 position, Vector2 goal, float bodyRadius, float castRadius, float targetRadius, IWallQuery walls)
        {
            if (walls.IsPathClear(position, goal, castRadius, bodyRadius + targetRadius, out WallHit hit))
            {
                PathClear = true;
                HasDetour = false;
                return;
            }

            PathClear = false;
            Rect wall = hit.WallBounds;
            float inflate = bodyRadius + _cornerMargin;
            int end;

            if (HasDetour && IsSameWall(wall, _wall))
            {
                end = End;
                if (_commit.IsDone)
                {
                    float current = PathCost(wall, end, inflate, position, goal);
                    float other = PathCost(wall, -end, inflate, position, goal);
                    if (other < current * _switchCostRatio && IsReachable(wall, -end, inflate, position, goal, castRadius, walls))
                    {
                        end = -end;
                        _commit.Start(_commitSeconds);
                    }
                }
            }
            else
            {
                end = PathCost(wall, 1, inflate, position, goal) <= PathCost(wall, -1, inflate, position, goal) ? 1 : -1;
                if (!IsReachable(wall, end, inflate, position, goal, castRadius, walls))
                {
                    end = -end;
                    if (!IsReachable(wall, end, inflate, position, goal, castRadius, walls))
                    {
                        // Both ends are closed off (e.g. an outer wall): the caller slides along the wall instead.
                        HasDetour = false;
                        return;
                    }
                }

                _commit.Start(_commitSeconds);
            }

            _wall = wall;
            End = end;
            HasDetour = true;

            Corners(wall, end, inflate, position, goal, out Vector2 near, out Vector2 far);
            Waypoint = far != near && walls.IsPathClear(position, far, castRadius, 0f, out _) ? far : near;
        }

        /// <summary>
        /// The two corners at one end of <paramref name="wall"/>, pushed out by <paramref name="inflate"/>:
        /// <paramref name="near"/> on the side of <paramref name="position"/>, <paramref name="far"/> on the side
        /// of <paramref name="goal"/> (the same corner when both are on one side).
        /// </summary>
        public static void Corners(Rect wall, int end, float inflate, Vector2 position, Vector2 goal, out Vector2 near, out Vector2 far)
        {
            Vector2 center = wall.center;
            if (wall.height > wall.width)
            {
                // Long axis vertical: the ends are top and bottom, the sides left and right.
                float y = end > 0 ? wall.yMax + inflate : wall.yMin - inflate;
                float left = wall.xMin - inflate;
                float right = wall.xMax + inflate;
                near = new Vector2(position.x < center.x ? left : right, y);
                far = new Vector2(goal.x < center.x ? left : right, y);
            }
            else
            {
                float x = end > 0 ? wall.xMax + inflate : wall.xMin - inflate;
                float bottom = wall.yMin - inflate;
                float top = wall.yMax + inflate;
                near = new Vector2(x, position.y < center.y ? bottom : top);
                far = new Vector2(x, goal.y < center.y ? bottom : top);
            }
        }

        /// <summary>Length of the path from <paramref name="position"/> around the given end to <paramref name="goal"/>.</summary>
        public static float PathCost(Rect wall, int end, float inflate, Vector2 position, Vector2 goal)
        {
            Corners(wall, end, inflate, position, goal, out Vector2 near, out Vector2 far);
            return Vector2.Distance(position, near) + Vector2.Distance(near, far) + Vector2.Distance(far, goal);
        }

        private static bool IsReachable(Rect wall, int end, float inflate, Vector2 position, Vector2 goal, float castRadius, IWallQuery walls)
        {
            Corners(wall, end, inflate, position, goal, out Vector2 near, out _);
            return walls.IsPathClear(position, near, castRadius, 0f, out _);
        }

        private static bool IsSameWall(Rect a, Rect b)
        {
            return (a.center - b.center).sqrMagnitude <= SameWallTolerance * SameWallTolerance
                && (a.size - b.size).sqrMagnitude <= SameWallTolerance * SameWallTolerance;
        }
    }
}
