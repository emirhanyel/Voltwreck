using System;
using Game.Core.Events;
using Game.UI.Common;
using Game.UI.Touch;
using TMPro;
using UnityEngine;

namespace Game.UI.Upgrades
{
    /// <summary>
    /// The upgrade screen between waves: the player's HP and one card per offered upgrade. Visible during the
    /// UpgradeSelect phase. A pick only raises a channel with the card's index; gameplay applies it.
    /// </summary>
    /// <remarks>
    /// Uses unscaled time, because the run is frozen (time scale 0). The cards work only after the slide, so
    /// a player still tapping to shoot doesn't pick one by accident. The offer and the phase change arrive in
    /// the same frame in either order, so neither handler depends on the other.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class UpgradeSelectView : MonoBehaviour
    {
        [Header("Channels")]
        [SerializeField] private UpgradeOfferedEventChannelSO _upgradeOffered;
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;
        [Tooltip("Raised with the index of the picked card.")]
        [SerializeField] private IntEventChannelSO _upgradeChosen;

        [Header("Widgets")]
        [Tooltip("The part that slides. The dimmed background around it only fades.")]
        [SerializeField] private RectTransform _window;
        [SerializeField] private TMP_Text _healthLabel;
        [Tooltip("TextMeshPro SetText format; {0} is the current HP, {1} the maximum.")]
        [SerializeField] private string _healthFormat = "HP {0} / {1}";
        [Tooltip("Left to right. Cards without an upgrade are hidden.")]
        [SerializeField] private UpgradeCardView[] _cards = new UpgradeCardView[0];

        [Header("Slide")]
        [SerializeField, Min(0.01f)] private float _slideDuration = 0.35f;
        [Tooltip("How far below its place it starts, in canvas units.")]
        [SerializeField, Min(0f)] private float _slideDistance = 240f;

        private CanvasGroup _group;
        private Vector2 _restPosition;
        private float _slideTime;
        private bool _isSliding;
        private bool _isValid;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            _isValid = _upgradeOffered != null && _phaseChanged != null && _upgradeChosen != null
                && _window != null && _healthLabel != null && _cards.Length > 0 && Array.IndexOf(_cards, null) < 0;
            if (!_isValid)
            {
                Debug.LogError($"{nameof(UpgradeSelectView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _restPosition = _window.anchoredPosition;
        }

        private void OnEnable()
        {
            _upgradeOffered.OnEventRaised += OnUpgradeOffered;
            _phaseChanged.OnEventRaised += OnPhaseChanged;
            for (int i = 0; i < _cards.Length; i++)
            {
                _cards[i].Clicked += OnCardClicked;
            }
        }

        private void OnDisable()
        {
            if (!_isValid)
            {
                return;
            }

            _upgradeOffered.OnEventRaised -= OnUpgradeOffered;
            _phaseChanged.OnEventRaised -= OnPhaseChanged;
            for (int i = 0; i < _cards.Length; i++)
            {
                _cards[i].Clicked -= OnCardClicked;
            }
        }

        private void Update()
        {
            if (!_isSliding)
            {
                return;
            }

            _slideTime += Time.unscaledDeltaTime;
            ApplySlide(_slideTime / _slideDuration);
            if (_slideTime >= _slideDuration)
            {
                _isSliding = false;
                _group.interactable = true;

                // The selected card is highlighted, which would look like a recommendation on a phone.
                if (!TouchDevice.IsPresent)
                {
                    UiSelection.Select(_cards[0].Button);
                }
            }
        }

        private void OnUpgradeOffered(UpgradeOffer offer)
        {
            // Ceil like the HUD, so a sliver of HP left never reads as 0.
            _healthLabel.SetText(_healthFormat, Mathf.Ceil(offer.Health.Current), Mathf.Ceil(offer.Health.Max));
            for (int i = 0; i < _cards.Length; i++)
            {
                bool isUsed = i < offer.Cards.Count;
                _cards[i].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    _cards[i].Show(offer.Cards[i]);
                }
            }
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            if (phase == GamePhase.UpgradeSelect)
            {
                _group.SetShown(true);
                _group.interactable = false; // until the slide ends
                _slideTime = 0f;
                _isSliding = true;
                ApplySlide(0f);
                return;
            }

            _isSliding = false;
            _group.SetShown(false);
            UiSelection.ClearInside(transform);
        }

        private void OnCardClicked(UpgradeCardView card)
        {
            _upgradeChosen.Raise(Array.IndexOf(_cards, card));
        }

        private void ApplySlide(float progress)
        {
            float eased = UiEase.OutCubic(progress);
            _group.alpha = eased;
            _window.anchoredPosition = _restPosition + Vector2.down * (_slideDistance * (1f - eased));
        }
    }
}
