using System;
using Game.Core.Stats;
using Game.Gameplay.Weapons;

namespace Game.Gameplay.Player
{
    /// <summary>The player's runtime stats, built from a <see cref="PlayerConfigSO"/> at spawn.</summary>
    public sealed class PlayerStats
    {
        public PlayerStats(float maxHealth, float moveSpeed, WeaponStats weapon)
        {
            MaxHealth = new Stat(maxHealth);
            MoveSpeed = new Stat(moveSpeed);
            HealthPerKill = new Stat(0f);
            Weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
        }

        /// <summary>Hit points.</summary>
        public Stat MaxHealth { get; }

        /// <summary>World units per second.</summary>
        public Stat MoveSpeed { get; }

        /// <summary>HP restored by each kill.</summary>
        public Stat HealthPerKill { get; }

        public WeaponStats Weapon { get; }

        /// <summary>Creates fresh stats (no modifiers) from the config's base values.</summary>
        public static PlayerStats FromConfig(PlayerConfigSO config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var weapon = new WeaponStats(config.FireRate, config.ProjectileSpeed, config.ProjectileLifetime, config.Damage,
                config.MultishotSpread);
            return new PlayerStats(config.MaxHealth, config.MoveSpeed, weapon);
        }
    }
}
