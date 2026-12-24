using Game.Core.Events;
using UnityEngine;

namespace Game.UI.Menu
{
    /// <summary>
    /// Plays the main menu's opening each time the menu appears, then lets the hero float. When things happen is in
    /// <see cref="MenuOpeningTiming"/>.
    /// </summary>
    /// <remarks>
    /// Only moves pictures: PLAY's touch area is outside the part that fades in, so a tap works from the first frame.
    /// Uses unscaled time, so it doesn't depend on whether the game behind the menu runs.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class MenuOpening : MonoBehaviour
    {
        // The first frame after loading can be long; without a cap it would skip the opening.
        private const float MaxStep = 0.05f;

        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        [SerializeField] private RectTransform _title;
        [Tooltip("How far left of its place the title starts, in canvas units.")]
        [SerializeField, Min(0f)] private float _titleDistance = 1000f;

        [SerializeField] private RectTransform _hero;
        [Tooltip("How far the hero floats up and down, in canvas units.")]
        [SerializeField, Min(0f)] private float _bobHeight = 10f;

        [Tooltip("The visible part of the PLAY button, not its touch area.")]
        [SerializeField] private CanvasGroup _playVisual;
        [Tooltip("The same for the SETTINGS button, which appears together with PLAY. Optional.")]
        [SerializeField] private CanvasGroup _settingsVisual;

        private Vector2 _titleRest;
        private Vector2 _heroRest;
        private float _time;
        private bool _isOpen;

        private void Awake()
        {
            if (_phaseChanged == null || _title == null || _hero == null || _playVisual == null)
            {
                Debug.LogError($"{nameof(MenuOpening)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _titleRest = _title.anchoredPosition;
            _heroRest = _hero.anchoredPosition;
        }

        private void OnEnable()
        {
            _phaseChanged.OnEventRaised += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (_phaseChanged != null)
            {
                _phaseChanged.OnEventRaised -= OnPhaseChanged;
            }
        }

        private void Update()
        {
            if (_isOpen)
            {
                _time += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
                Apply();
            }
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            _isOpen = phase == GamePhase.Menu;
            if (_isOpen)
            {
                _time = 0f;
                Apply();
            }
        }

        private void Apply()
        {
            _title.anchoredPosition = _titleRest + Vector2.left * (_titleDistance * (1f - MenuOpeningTiming.Title(_time)));

            float scale = MenuOpeningTiming.Hero(_time);
            _hero.localScale = new Vector3(scale, scale, 1f);
            _hero.anchoredPosition = _heroRest + Vector2.up * (_bobHeight * MenuOpeningTiming.Bob(_time));

            float play = MenuOpeningTiming.Play(_time);
            ApplyButton(_playVisual, play);
            if (_settingsVisual != null)
            {
                ApplyButton(_settingsVisual, play);
            }
        }

        private static void ApplyButton(CanvasGroup visual, float progress)
        {
            visual.alpha = progress;
            visual.transform.localScale = new Vector3(progress, progress, 1f);
        }
    }
}
