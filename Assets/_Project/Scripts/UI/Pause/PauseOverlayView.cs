using Game.Core.Events;
using Game.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Pause
{
    /// <summary>
    /// The pause screen: shown while the run is paused, hidden otherwise. Its buttons (RESUME, RESTART, MENU and
    /// the dark backdrop, which also resumes) raise channels through <see cref="ButtonChannelRaiser"/>s; the game
    /// manager does the rest.
    /// </summary>
    /// <remarks>
    /// Hidden with a CanvasGroup instead of SetActive, so this component stays enabled and subscribed.
    /// While visible it blocks raycasts, so touches on it never move the player or fire.
    /// uGUI buttons keep working at time scale 0 because UI uses unscaled time. On WebGL, any click on
    /// the screen also gives the canvas its keyboard focus back.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class PauseOverlayView : MonoBehaviour
    {
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;
        [Tooltip("Selected for keyboard and gamepad.")]
        [SerializeField] private Button _resumeButton;

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            if (_pauseChanged == null || _resumeButton == null)
            {
                Debug.LogError($"{nameof(PauseOverlayView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _pauseChanged.OnEventRaised += OnPauseChanged;
        }

        private void OnDisable()
        {
            if (_pauseChanged != null)
            {
                _pauseChanged.OnEventRaised -= OnPauseChanged;
            }
        }

        private void OnPauseChanged(PauseReason reason)
        {
            if (reason == PauseReason.None)
            {
                _group.SetShown(false);
                UiSelection.ClearInside(transform);
                return;
            }

            _group.SetShown(true);

            // Lets keyboard/gamepad resume with Submit (Enter, Space, A) where the app still has focus.
            UiSelection.Select(_resumeButton);
        }
    }
}
