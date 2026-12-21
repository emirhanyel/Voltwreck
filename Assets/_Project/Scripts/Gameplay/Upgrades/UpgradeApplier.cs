using System;
using Game.Core.Stats;
using Game.Gameplay.Combat;
using Game.Gameplay.Player;

namespace Game.Gameplay.Upgrades
{
    /// <summary>Applies upgrade effects to one player's runtime stats and HP. Plain C#.</summary>
    public sealed class UpgradeApplier
    {
        private readonly PlayerStats _stats;
        private readonly HealthModel _health;

        /// <summary>Creates the applier.</summary>
        public UpgradeApplier(PlayerStats stats, HealthModel health)
        {
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _health = health ?? throw new ArgumentNullException(nameof(health));
        }

        /// <summary>Applies one stack of an upgrade.</summary>
        public void Apply(UpgradeDefinitionSO upgrade)
        {
            UpgradeEffect effect = upgrade.Effect;
            switch (effect.Kind)
            {
                case UpgradeEffectKind.StatModifier:
                    GetStat(effect.Stat).AddModifier(new StatModifier(effect.ModifierType, effect.Amount, upgrade));
                    break;
                case UpgradeEffectKind.Heal:
                    _health.Heal(effect.Amount); // never above the maximum
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(upgrade), effect.Kind, "Unknown upgrade effect.");
            }
        }

        private Stat GetStat(UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.FireRate: return _stats.Weapon.FireRate;
                case UpgradeStat.Damage: return _stats.Weapon.Damage;
                case UpgradeStat.MaxHealth: return _stats.MaxHealth;
                case UpgradeStat.MoveSpeed: return _stats.MoveSpeed;
                case UpgradeStat.ProjectileCount: return _stats.Weapon.ProjectileCount;
                case UpgradeStat.Pierce: return _stats.Weapon.Pierce;
                case UpgradeStat.HealthPerKill: return _stats.HealthPerKill;
                default: throw new ArgumentOutOfRangeException(nameof(stat), stat, "Unknown upgrade stat.");
            }
        }
    }
}
