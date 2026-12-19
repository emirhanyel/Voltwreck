using Game.Core.Events;
using Game.Services.Display;
using UnityEngine;

namespace Game.Bootstrap
{
    /// <summary>
    /// Hides the system bars again whenever Android may have brought them back: after the back button
    /// (pause and resume) and after returning from Home. Does nothing on other platforms.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SystemBarsController : MonoBehaviour
    {
        [Tooltip("Raised when the run is paused or resumed.")]
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;

        private ISystemBars _systemBars;

        private void Awake()
        {
            _systemBars = SystemBarsFactory.Create(Application.platform);
            if (_pauseChanged == null)
            {
                Debug.LogError($"{nameof(SystemBarsController)} on '{name}' has no Pause Changed channel.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _pauseChanged.OnEventRaised += OnPauseChanged;
            Application.focusChanged += OnFocusChanged;
            _systemBars.Hide();
        }

        private void OnDisable()
        {
            if (_pauseChanged != null)
            {
                _pauseChanged.OnEventRaised -= OnPauseChanged;
            }

            Application.focusChanged -= OnFocusChanged;
        }

        // Unity message: false when the app returns from the background.
        private void OnApplicationPause(bool paused)
        {
            if (!paused && enabled)
            {
                _systemBars.Hide();
            }
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (hasFocus)
            {
                _systemBars.Hide();
            }
        }

        private void OnPauseChanged(PauseReason reason)
        {
            _systemBars.Hide();
        }
    }
}
