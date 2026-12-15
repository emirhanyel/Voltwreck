using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>Everything needed to launch one pooled <see cref="Projectile"/>. A struct, so raising it doesn't allocate.</summary>
    public readonly struct ProjectileLaunchRequest
    {
        public ProjectileLaunchRequest(Vector2 position, Vector2 direction, float speed, float lifetime, float damage)
        {
            Position = position;
            Direction = direction;
            Speed = speed;
            Lifetime = lifetime;
            Damage = damage;
        }

        /// <summary>World start position.</summary>
        public Vector2 Position { get; }

        /// <summary>Flight direction (normalized by the projectile).</summary>
        public Vector2 Direction { get; }

        /// <summary>World units per second.</summary>
        public float Speed { get; }

        /// <summary>Seconds before it disappears if it hits nothing.</summary>
        public float Lifetime { get; }

        /// <summary>Damage dealt to the <see cref="Combat.IDamageable"/> it hits.</summary>
        public float Damage { get; }
    }
}
