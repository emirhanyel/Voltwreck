using UnityEngine;

namespace Game.Gameplay.Upgrades
{
    /// <summary>One upgrade: texts, icon color, stack limit and effect. Never changed at runtime.</summary>
    [CreateAssetMenu(fileName = "Upgrade", menuName = "Voltwreck/Upgrade Definition")]
    public sealed class UpgradeDefinitionSO : ScriptableObject
    {
        [Tooltip("Stable identifier, unique per upgrade.")]
        [SerializeField] private string _id;

        [SerializeField] private string _displayName;

        [Tooltip("Short: it gets two lines on the card.")]
        [SerializeField] private string _description;

        [Tooltip("White picture on the card, tinted with the color below. Rebuild UI fills it in when it is empty.")]
        [SerializeField] private Sprite _icon;

        [SerializeField] private Color _iconTint = Color.white;

        [Tooltip("How many times it can be picked in one run. 0 = no limit.")]
        [SerializeField, Min(0)] private int _maxStacks = 1;

        [Tooltip("Every offer has at least one of these while one is still available.")]
        [SerializeField] private bool _isDamageUpgrade;

        [SerializeField] private UpgradeEffect _effect;

        /// <summary>Stable identifier, unique per upgrade.</summary>
        public string Id => _id;

        /// <summary>Name on the card.</summary>
        public string DisplayName => _displayName;

        /// <summary>Effect text on the card.</summary>
        public string Description => _description;

        /// <summary>White picture on the card, or null.</summary>
        public Sprite Icon => _icon;

        /// <summary>Color of the icon.</summary>
        public Color IconTint => _iconTint;

        /// <summary>How many times it can be picked in one run; 0 means no limit.</summary>
        public int MaxStacks => _maxStacks;

        /// <summary>Whether it raises the damage output. Every offer has at least one while one is available.</summary>
        public bool IsDamageUpgrade => _isDamageUpgrade;

        /// <summary>What a pick does.</summary>
        public UpgradeEffect Effect => _effect;
    }
}
