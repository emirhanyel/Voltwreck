using Game.Core.Stats;

namespace Game.Gameplay.Weapons
{
    /// <summary>Runtime weapon stats. Upgrades add modifiers to these; <see cref="Weapon"/> reads them every shot.</summary>
    public sealed class WeaponStats
    {
        private const float BaseProjectileCount = 1f;

        /// <param name="fireRate">Shots per second.</param>
        /// <param name="projectileSpeed">World units per second.</param>
        /// <param name="projectileLifetime">Seconds.</param>
        /// <param name="damage">Damage per hit.</param>
        /// <param name="multishotSpread">Degrees between neighbouring projectiles of one shot.</param>
        public WeaponStats(float fireRate, float projectileSpeed, float projectileLifetime, float damage,
            float multishotSpread = 0f)
        {
            FireRate = new Stat(fireRate);
            ProjectileSpeed = new Stat(projectileSpeed);
            ProjectileLifetime = new Stat(projectileLifetime);
            Damage = new Stat(damage);
            ProjectileCount = new Stat(BaseProjectileCount);
            Pierce = new Stat(0f);
            MultishotSpread = multishotSpread;
        }

        /// <summary>Shots per second.</summary>
        public Stat FireRate { get; }

        /// <summary>World units per second.</summary>
        public Stat ProjectileSpeed { get; }

        /// <summary>Seconds.</summary>
        public Stat ProjectileLifetime { get; }

        /// <summary>Damage per hit.</summary>
        public Stat Damage { get; }

        /// <summary>Projectiles per shot.</summary>
        public Stat ProjectileCount { get; }

        /// <summary>How many enemies a projectile passes through before the one that stops it.</summary>
        public Stat Pierce { get; }

        /// <summary>Degrees between neighbouring projectiles of one shot.</summary>
        public float MultishotSpread { get; }
    }
}
