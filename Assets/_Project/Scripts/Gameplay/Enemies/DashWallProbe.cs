using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Finds a wall right ahead of a dashing body, shared by the Charger and the boss. It sweeps the body's own
    /// collider shape, so no radius is duplicated.
    /// </summary>
    public sealed class DashWallProbe
    {
        // Enough to find a facing wall when the sweep touches several colliders.
        private const int MaxWallHits = 4;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[MaxWallHits];
        private readonly Rigidbody2D _body;
        private ContactFilter2D _filter;

        public DashWallProbe(Rigidbody2D body, LayerMask wallMask)
        {
            _body = body;
            _filter = new ContactFilter2D();
            _filter.SetLayerMask(wallMask);
            _filter.useTriggers = false;
        }

        /// <summary>Whether a wall blocks the next step.</summary>
        /// <param name="direction">Unit dash direction.</param>
        /// <param name="step">Distance of the next step.</param>
        public bool IsWallAhead(Vector2 direction, float step)
        {
            int count = _body.Cast(direction, _filter, _hits, step + Physics2D.defaultContactOffset);
            for (int i = 0; i < count; i++)
            {
                // Only walls facing the dash count; one touched from behind doesn't block it.
                if (Vector2.Dot(_hits[i].normal, direction) < 0f)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
