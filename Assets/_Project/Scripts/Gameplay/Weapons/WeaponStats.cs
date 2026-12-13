using Game.Core.Stats;

namespace Game.Gameplay.Weapons
{
    /// <summary>Runtime weapon stats. Upgrades add modifiers to these; <see cref="Weapon"/> reads them every shot.</summary>
    public sealed class WeaponStats
    {
        public WeaponStats(float fireRate, float projectileSpeed, float projectileLifetime, float damage)
        {
            FireRate = new Stat(fireRate);
            ProjectileSpeed = new Stat(projectileSpeed);
            ProjectileLifetime = new Stat(projectileLifetime);
            Damage = new Stat(damage);
        }

        /// <summary>Shots per second.</summary>
        public Stat FireRate { get; }

        /// <summary>World units per second.</summary>
        public Stat ProjectileSpeed { get; }

        /// <summary>Seconds.</summary>
        public Stat ProjectileLifetime { get; }

        /// <summary>Damage per hit.</summary>
        public Stat Damage { get; }
    }
}
