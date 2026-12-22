using System.Collections.Generic;
using Game.Gameplay.Enemies.Navigation;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    /// <summary>
    /// Walls as boxes and neighbours as circles, answered without Physics2D. A circle cast is a segment
    /// against the box grown by the radius: exact on the faces, slightly conservative at corners.
    /// Like <see cref="EnemyNavigator"/>, it reports only walls the cast moves into.
    /// </summary>
    internal sealed class FakeNavigationWorld : IWallQuery, INeighbourQuery
    {
        private const float Parallel = 1e-6f;
        private const float StrictGrazeTolerance = 0.001f;

        private readonly List<Rect> _walls = new List<Rect>();
        private readonly List<Vector2> _neighbourPositions = new List<Vector2>();
        private readonly List<float> _neighbourRadii = new List<float>();
        private readonly float _grazeTolerance;

        public FakeNavigationWorld(float grazeTolerance = 0.3f)
        {
            _grazeTolerance = grazeTolerance;
        }

        public int CastCount { get; private set; }
        public int NeighbourQueryCount { get; private set; }
        public int QueryCount => CastCount + NeighbourQueryCount;

        /// <summary>Wall_Thin as in the Sandbox scene: 0.1 x 4 at (4, 0).</summary>
        public static Rect ThinWall => Box(new Vector2(4f, 0f), new Vector2(0.1f, 4f));

        /// <summary>Box from center and size.</summary>
        public static Rect Box(Vector2 center, Vector2 size) => new Rect(center - size * 0.5f, size);

        /// <summary>The 4 outer walls of the Sandbox arena (inner edges at x = ±9.5, y = ±5.5).</summary>
        public FakeNavigationWorld WithArena()
        {
            AddWall(Box(new Vector2(0f, 6f), new Vector2(20f, 1f)));
            AddWall(Box(new Vector2(0f, -6f), new Vector2(20f, 1f)));
            AddWall(Box(new Vector2(10f, 0f), new Vector2(1f, 12f)));
            AddWall(Box(new Vector2(-10f, 0f), new Vector2(1f, 12f)));
            return this;
        }

        public FakeNavigationWorld AddWall(Rect wall)
        {
            _walls.Add(wall);
            return this;
        }

        public FakeNavigationWorld AddNeighbour(Vector2 position, float radius)
        {
            _neighbourPositions.Add(position);
            _neighbourRadii.Add(radius);
            return this;
        }

        public void ResetCounts()
        {
            CastCount = 0;
            NeighbourQueryCount = 0;
        }

        public bool CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, out WallHit hit, bool strict = false)
        {
            CastCount++;
            float tolerance = strict ? StrictGrazeTolerance : _grazeTolerance;
            hit = default;
            float best = float.MaxValue;
            bool found = false;

            foreach (Rect wall in _walls)
            {
                if (!SegmentVsBox(origin, direction, distance, Grow(wall, radius), out float t, out Vector2 normal))
                {
                    continue;
                }

                if (Vector2.Dot(normal, direction) > -tolerance || t >= best)
                {
                    continue;
                }

                best = t;
                found = true;
                hit = new WallHit(origin + direction * t - normal * radius, normal, t, wall);
            }

            return found;
        }

        public int FindNeighbours(Vector2 position, float radius, Vector2[] positions, float[] radii)
        {
            NeighbourQueryCount++;
            int written = 0;
            for (int i = 0; i < _neighbourPositions.Count && written < positions.Length; i++)
            {
                if (Vector2.Distance(position, _neighbourPositions[i]) - _neighbourRadii[i] < radius)
                {
                    positions[written] = _neighbourPositions[i];
                    radii[written] = _neighbourRadii[i];
                    written++;
                }
            }

            return written;
        }

        private static Rect Grow(Rect r, float by) => new Rect(r.xMin - by, r.yMin - by, r.width + 2f * by, r.height + 2f * by);

        // Slab test. Returns the entry distance along the segment and the face normal there.
        private static bool SegmentVsBox(Vector2 origin, Vector2 direction, float length, Rect box, out float t, out Vector2 normal)
        {
            float enter = float.NegativeInfinity;
            float exit = float.PositiveInfinity;
            normal = Vector2.zero;

            for (int axis = 0; axis < 2; axis++)
            {
                float o = origin[axis];
                float d = direction[axis];
                float min = axis == 0 ? box.xMin : box.yMin;
                float max = axis == 0 ? box.xMax : box.yMax;

                if (Mathf.Abs(d) < Parallel)
                {
                    if (o < min || o > max)
                    {
                        t = 0f;
                        return false;
                    }

                    continue;
                }

                float t1 = (min - o) / d;
                float t2 = (max - o) / d;
                Vector2 faceNormal = axis == 0 ? new Vector2(d > 0f ? -1f : 1f, 0f) : new Vector2(0f, d > 0f ? -1f : 1f);
                float near = Mathf.Min(t1, t2);
                float far = Mathf.Max(t1, t2);
                if (near > enter)
                {
                    enter = near;
                    normal = faceNormal;
                }

                exit = Mathf.Min(exit, far);
            }

            t = Mathf.Max(0f, enter);
            return enter <= exit && exit >= 0f && enter <= length;
        }
    }
}
