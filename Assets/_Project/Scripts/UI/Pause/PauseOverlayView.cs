using Game.Core.Events;
using Game.UI.Common;
using Game.UI.Touch;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Pause
{
    /// <summary>
    /// Full-screen "PAUSED / TAP TO RESUME" overlay: shown while the run is paused, hidden otherwise.
    /// Clicking or tapping it only raises a channel; the game manager resumes. The small MENU button on top
    /// of it has its own <see cref="ButtonChannelRaiser"/> and takes its clicks before the overlay does.
    /// </summary>
    /// <remarks>
    /// Hidden with a CanvasGroup instead of SetActive, so this component stays enabled and subscribed.
    /// While visible it blocks raycasts, so touches on it never move the player or fire.
    /// uGUI buttons keep working at time scale 0 because UI uses unscaled time. On WebGL, the click on
    /// the overlay also gives the canvas its keyboard focus back.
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
        [SerializeField] private string _pointerText = "CLICK TO RESUME";
        [SerializeField] private string _touchText = "TAP TO RESUME";

        private CanvasGroup _group;
        private bool _isValid;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _isValid = _pauseChanged != null && _resumeRequested != null
                && _resumeButton != null && _messageLabel != null;
            if (!_isValid)
            {
                Debug.LogError($"{nameof(PauseOverlayView)} on '{name}' has unassigned references.", this);
            }

            _group.SetShown(false);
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
                _group.SetShown(false);
                UiSelection.ClearInside(transform);
                return;
            }

            _messageLabel.text = TouchDevice.IsPresent ? _touchText : _pointerText;
            _group.SetShown(true);

            // Lets keyboard/gamepad resume with Submit (Enter, Space, A) where the app still has focus.
            UiSelection.Select(_resumeButton);
        }

        private void OnResumeClicked()
        {
            _resumeRequested.Raise();
        }
    }
}
