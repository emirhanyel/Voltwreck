using System;
using System.Collections.Generic;
using Game.Core.Events;
using Game.UI.Common;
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
        [SerializeField] private Image _icon;
        [Tooltip("Borders, badge ring and the face of the PICK strip.")]
        [SerializeField] private Graphic[] _tinted = new Graphic[0];
        [Tooltip("Gets a weak version of the color.")]
        [SerializeField] private Graphic _badge;
        [SerializeField, Range(0f, 1f)] private float _badgeAlpha = 0.1f;
        [Tooltip("Gets a dark version of the color.")]
        [SerializeField] private Graphic _pickLip;

        [Header("Texts")]
        [SerializeField] private TMP_Text _nameLabel;
        [SerializeField] private TMP_Text _descriptionLabel;

        [Header("Diamonds")]
        [Tooltip("The first diamond. The others are copies of it; a layout group on the parent places them.")]
        [SerializeField] private Image _pipTemplate;
        [SerializeField] private Color _availableColor = Color.gray;

        private readonly List<Image> _pips = new List<Image>();
        private bool _isValid;

        /// <summary>Raised when the card is clicked, tapped or submitted.</summary>
        public event Action<UpgradeCardView> Clicked;

        /// <summary>The card's button, for keyboard and gamepad selection.</summary>
        public Button Button => _button;

        /// <summary>Fills the card.</summary>
        public void Show(UpgradeInfo upgrade)
        {
            _icon.sprite = upgrade.Icon;
            _icon.enabled = upgrade.Icon != null; // without a sprite it would be a white square
            _icon.color = upgrade.Tint;
            for (int i = 0; i < _tinted.Length; i++)
            {
                _tinted[i].color = upgrade.Tint;
            }

            Color weak = upgrade.Tint;
            weak.a = _badgeAlpha;
            _badge.color = weak;
            _pickLip.color = LipColor.Of(upgrade.Tint);

            // Not FontStyles.UpperCase: it follows the device language, and Turkish turns i into a dotted capital
            // that the font doesn't have.
            _nameLabel.text = upgrade.Name.ToUpperInvariant();
            _descriptionLabel.text = upgrade.Description;
            ShowPips(upgrade);
        }

        // A few times per run, while the game is frozen: creating a missing diamond is fine.
        private void ShowPips(UpgradeInfo upgrade)
        {
            if (_pips.Count == 0)
            {
                _pips.Add(_pipTemplate);
            }

            int count = StackPips.Count(upgrade.MaxStacks);
            while (_pips.Count < count)
            {
                _pips.Add(Instantiate(_pipTemplate, _pipTemplate.transform.parent));
            }

            for (int i = 0; i < _pips.Count; i++)
            {
                _pips[i].gameObject.SetActive(i < count);
                _pips[i].color = StackPips.IsOwned(i, upgrade.Stacks) ? upgrade.Tint : _availableColor;
            }
        }

        private void Awake()
        {
            _isValid = _button != null && _icon != null && _badge != null && _pickLip != null && _nameLabel != null
                && _descriptionLabel != null && _pipTemplate != null && Array.IndexOf(_tinted, null) < 0;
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
