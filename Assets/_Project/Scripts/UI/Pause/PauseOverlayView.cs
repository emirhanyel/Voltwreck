using Game.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI.Pause
{
    /// <summary>
    /// Full-screen "CLICK TO PLAY" / "TAP TO RESUME" overlay: shown while the run is paused, hidden
    /// otherwise. Clicking or tapping anywhere on it only raises a channel; the game manager resumes.
    /// </summary>
    /// <remarks>
    /// Hidden with a CanvasGroup instead of SetActive, so this component stays enabled and subscribed.
    /// While visible it blocks raycasts, so the HUD and on-screen sticks under it get no input.
    /// uGUI buttons keep working at time scale 0 because UI uses unscaled time. On WebGL, the click on
    /// the overlay is also what gives the canvas keyboard focus.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class PauseOverlayView : MonoBehaviour
    {
        [Header("Channels")]
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;
        [SerializeField] private VoidEventChannelSO _resumeRequested;

        [Header("Widgets")]
        [Tooltip("Full-screen button on the dark backdrop.")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private TMP_Text _messageLabel;

        [Header("Messages")]
        [SerializeField] private string _firstStartPointerText = "CLICK TO PLAY";
        [SerializeField] private string _firstStartTouchText = "TAP TO PLAY";
        [SerializeField] private string _focusLostPointerText = "PAUSED\nCLICK TO RESUME";
        [SerializeField] private string _focusLostTouchText = "PAUSED\nTAP TO RESUME";

        private CanvasGroup _group;
        private bool _isValid;
        private bool _isTouch;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _isValid = _pauseChanged != null && _resumeRequested != null
                && _resumeButton != null && _messageLabel != null;
            if (!_isValid)
            {
                Debug.LogError($"{nameof(PauseOverlayView)} on '{name}' has unassigned references.", this);
            }

            // Same rule as TouchControlsVisibility: phones, tablets and mobile browsers say "tap".
            _isTouch = Application.isMobilePlatform || Touchscreen.current != null;
            SetVisible(false);
        }

        private void OnEnable()
        {
            if (!_isValid)
            {
                return;
            }

            _pauseChanged.OnEventRaised += OnPauseChanged;
            _resumeButton.onClick.AddListener(OnResumeClicked);
        }

        private void OnDisable()
        {
            if (!_isValid)
            {
                return;
            }

            _pauseChanged.OnEventRaised -= OnPauseChanged;
            _resumeButton.onClick.RemoveListener(OnResumeClicked);
        }

        private void OnPauseChanged(PauseReason reason)
        {
            if (reason == PauseReason.None)
            {
                SetVisible(false);
                return;
            }

            _messageLabel.text = GetMessage(reason);
            SetVisible(true);

            // Lets keyboard/gamepad resume with Submit (Enter, Space, A) where the app still has focus.
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
            }
        }

        private string GetMessage(PauseReason reason)
        {
            if (reason == PauseReason.FirstStart)
            {
                return _isTouch ? _firstStartTouchText : _firstStartPointerText;
            }

            return _isTouch ? _focusLostTouchText : _focusLostPointerText;
        }

        private void OnResumeClicked()
        {
            _resumeRequested.Raise();
        }

        private void SetVisible(bool visible)
        {
            _group.alpha = visible ? 1f : 0f;
            _group.interactable = visible;
            _group.blocksRaycasts = visible;

            // Don't leave the hidden button selected, or Submit would keep "clicking" it.
            // (Explicit null checks: the ?. operator skips Unity's destroyed-object check.)
            if (!visible && _resumeButton != null && EventSystem.current != null
                && EventSystem.current.currentSelectedGameObject == _resumeButton.gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
