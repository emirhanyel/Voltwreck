using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="ProjectileHitEventChannelSO"/>: where a projectile hit something and which
    /// way the surface faces, for effects and audio that must not reference gameplay types.
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct ProjectileHitInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="position">World position of the impact.</param>
        /// <param name="normal">Direction the hit surface faces.</param>
        public ProjectileHitInfo(Vector2 position, Vector2 normal)
        {
            Position = position;
            Normal = normal;
        }

        /// <summary>World position of the impact.</summary>
        public Vector2 Position { get; }

        /// <summary>Direction the hit surface faces (away from the surface).</summary>
        public Vector2 Normal { get; }
    }
}
