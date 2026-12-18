using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Turns Unity's application focus/pause callbacks into a FocusLost channel, so the game flow
    /// (and later audio, etc.) can react without knowing about Unity's application lifecycle.
    /// </summary>
    /// <remarks>
    /// <c>Application.focusChanged(false)</c> covers WebGL canvas/window blur, tab switches and Alt-Tab;
    /// <c>OnApplicationPause(true)</c> covers Android/iOS going to the background. Both can fire for
    /// the same event, which is fine: pausing twice is ignored. Regaining focus raises nothing on purpose,
    /// because on WebGL the player must click to give the canvas keyboard focus again.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ApplicationFocusRelay : MonoBehaviour
    {
        [Tooltip("Raised when the app loses focus or is backgrounded.")]
        [SerializeField] private VoidEventChannelSO _focusLost;

        private void Awake()
        {
            if (_focusLost == null)
            {
                Debug.LogError($"{nameof(ApplicationFocusRelay)} on '{name}' has no Focus Lost channel.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            // focusChanged is a static event: it outlives this object, so always unsubscribe in OnDisable.
            Application.focusChanged += OnFocusChanged;
        }

        private void OnDisable()
        {
            Application.focusChanged -= OnFocusChanged;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && enabled)
            {
                _focusLost.Raise();
            }
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (!hasFocus)
            {
                _focusLost.Raise();
            }
        }
    }
}
