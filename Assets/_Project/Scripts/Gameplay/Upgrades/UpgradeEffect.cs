using System;
using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Upgrades
{
    /// <summary>The effect of an upgrade, as edited in its asset. Applied by <see cref="UpgradeApplier"/>.</summary>
    [Serializable]
    public struct UpgradeEffect
    {
        [SerializeField] private UpgradeEffectKind _kind;

        [Tooltip("The stat to change. Not used by Heal.")]
        [SerializeField] private UpgradeStat _stat;

        [Tooltip("Flat adds the amount. PercentAdd adds up between stacks: 0.2 three times is +60%. Not used by Heal.")]
        [SerializeField] private StatModifierType _modifierType;

        [Tooltip("Percentages as fractions (0.2 = +20%). For Heal, the HP restored.")]
        [SerializeField] private float _amount;

        /// <summary>What happens on a pick.</summary>
        public UpgradeEffectKind Kind => _kind;

        /// <summary>The stat to change. Not used by <see cref="UpgradeEffectKind.Heal"/>.</summary>
        public UpgradeStat Stat => _stat;

        /// <summary>How the stat changes. Not used by <see cref="UpgradeEffectKind.Heal"/>.</summary>
        public StatModifierType ModifierType => _modifierType;

        /// <summary>Stat change (a fraction for percentages), or HP restored.</summary>
        public float Amount => _amount;
    }
}
