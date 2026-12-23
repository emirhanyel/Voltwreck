using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>Where a shot starts, so that a gun tip poking past a wall never shoots through it.</summary>
    public static class MuzzleOrigin
    {
        /// <summary>
        /// The muzzle's position, or <paramref name="bodyCenter"/> when a wall is between the two (or the muzzle is
        /// inside one): the bullet then hits that wall. Without a muzzle it is always the center.
        /// </summary>
        /// <remarks>
        /// A gun tip reaches past its body's collider, so up against a thin wall it can be on the far side.
        /// Linecast returns a struct, so this doesn't allocate.
        /// </remarks>
        public static Vector2 Resolve(Vector2 bodyCenter, Transform muzzle, LayerMask wallMask)
        {
            if (muzzle == null)
            {
                return bodyCenter;
            }

            Vector2 tip = muzzle.position;
            return Physics2D.Linecast(bodyCenter, tip, wallMask) ? bodyCenter : tip;
        }
    }
}
