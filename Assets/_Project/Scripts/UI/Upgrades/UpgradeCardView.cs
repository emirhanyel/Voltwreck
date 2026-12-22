using System;
using Game.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Upgrades
{
    /// <summary>One card of the upgrade screen: icon, name, effect and how many the player owns.</summary>
    [DisallowMultipleComponent]
    public sealed class UpgradeCardView : MonoBehaviour
    {
        [SerializeField] private Button _button;

        [Header("Tinted with the upgrade's color")]
        [SerializeField] private Graphic _icon;
        [SerializeField] private Graphic _border;

        [Header("Texts")]
        [SerializeField] private TMP_Text _nameLabel;
        [SerializeField] private TMP_Text _descriptionLabel;
        [SerializeField] private TMP_Text _stacksLabel;

        [Tooltip("TextMeshPro SetText format; {0} is how many the player owns, {1} the limit.")]
        [SerializeField] private string _limitedFormat = "OWNED {0} / {1}";
        [Tooltip("For upgrades without a limit.")]
        [SerializeField] private string _unlimitedFormat = "OWNED {0}";

        private bool _isValid;

        /// <summary>Raised when the card is clicked, tapped or submitted.</summary>
        public event Action<UpgradeCardView> Clicked;

        /// <summary>The card's button, for keyboard and gamepad selection.</summary>
        public Button Button => _button;

        /// <summary>Fills the card.</summary>
        public void Show(UpgradeInfo upgrade)
        {
            _icon.color = upgrade.Tint;
            _border.color = upgrade.Tint;
            // Not FontStyles.UpperCase: it follows the device language, and Turkish turns i into a dotted capital
            // that the font doesn't have.
            _nameLabel.text = upgrade.Name.ToUpperInvariant();
            _descriptionLabel.text = upgrade.Description;
            if (upgrade.IsUnlimited)
            {
                _stacksLabel.SetText(_unlimitedFormat, upgrade.Stacks);
            }
            else
            {
                _stacksLabel.SetText(_limitedFormat, upgrade.Stacks, upgrade.MaxStacks);
            }
        }

        private void Awake()
        {
            _isValid = _button != null && _icon != null && _border != null && _nameLabel != null
                && _descriptionLabel != null && _stacksLabel != null;
            if (!_isValid)
            {
                Debug.LogError($"{nameof(UpgradeCardView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            if (_isValid)
            {
                _button.onClick.RemoveListener(OnClick);
            }
        }

        private void OnClick()
        {
            Clicked?.Invoke(this);
        }
    }
}
