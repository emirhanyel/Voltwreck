using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Turns a velocity that runs into a wall into one along it, so an enemy backing away or rounding a
    /// corner slides instead of pushing. Plain C#: <see cref="Probe"/> casts on path checks, and
    /// <see cref="Apply"/> reuses that result every step without casting.
    /// </summary>
    /// <remarks>
    /// Of the two directions along the wall it keeps the one it used last (its side) when the velocity hits
    /// the wall head-on, so it doesn't jitter between them. In a corner the preferred side is blocked by the
    /// other wall and it takes the free one. When both are blocked it reports a dead end.
    /// </remarks>
    public sealed class WallSlide
    {
        // Slower than this (squared), a velocity has no direction worth probing.
        private const float MinSpeedSqr = 1e-6f;

        // |dot(direction, tangent)| below this counts as head-on: the side stays as it was.
        private const float HeadOnDot = 0.1f;

        private Vector2 _normal;
        private Vector2 _tangent;
        private int _side = 1;

        /// <summary>True when the last probe found a wall ahead.</summary>
        public bool HasWall { get; private set; }

        /// <summary>True when the last probe found walls ahead and on both sides.</summary>
        public bool IsDeadEnd { get; private set; }

        /// <summary>Forgets the wall and sets the preferred side (+1 or -1). Call on spawn.</summary>
        public void Reset(int side)
        {
            HasWall = false;
            IsDeadEnd = false;
            _side = side >= 0 ? 1 : -1;
        }

        /// <summary>Looks <paramref name="lookAhead"/> along <paramref name="velocity"/> for a wall and, if found, which way along it is free.</summary>
        public void Probe(Vector2 position, float castRadius, Vector2 velocity, float lookAhead, IWallQuery walls)
        {
            HasWall = false;
            IsDeadEnd = false;

            float speedSqr = velocity.sqrMagnitude;
            if (speedSqr < MinSpeedSqr || lookAhead <= 0f)
            {
                return;
            }

            Vector2 direction = velocity / Mathf.Sqrt(speedSqr);
            if (!walls.CircleCast(position, castRadius, direction, lookAhead, out WallHit hit))
            {
                return;
            }

            HasWall = true;
            _normal = hit.Normal;

            var tangent = new Vector2(-_normal.y, _normal.x);
            float along = Vector2.Dot(direction, tangent);
            if (Mathf.Abs(along) > HeadOnDot)
            {
                _side = along > 0f ? 1 : -1;
            }

            Vector2 preferred = tangent * _side;
            if (!walls.CircleCast(position, castRadius, preferred, lookAhead, out _))
            {
                _tangent = preferred;
                return;
            }

            if (!walls.CircleCast(position, castRadius, -preferred, lookAhead, out _))
            {
                _tangent = -preferred;
                _side = -_side;
                return;
            }

            IsDeadEnd = true;
        }

        /// <summary>
        /// Redirects <paramref name="velocity"/> along the probed wall at the same speed if it moves into it.
        /// Velocities away from the wall are left alone.
        /// </summary>
        /// <returns>False at a dead end; the velocity is then zero.</returns>
        public bool Apply(ref Vector2 velocity)
        {
            if (!HasWall || Vector2.Dot(velocity, _normal) >= 0f)
            {
                return true;
            }

            if (IsDeadEnd)
            {
                velocity = Vector2.zero;
                return false;
            }

            velocity = _tangent * velocity.magnitude;
            return true;
        }
    }
}
