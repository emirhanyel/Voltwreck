using Game.Core.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Turns the Android back button (or back gesture) into a PauseRequested channel. The game flow
    /// decides what it means: it pauses while playing and is ignored in every other state.
    /// </summary>
    /// <remarks>
    /// Unity reports Android back as the keyboard's Escape key. Only listens on Android, and in the Editor
    /// for testing with Esc; on WebGL, Esc belongs to the browser (it leaves fullscreen).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class BackButtonRelay : MonoBehaviour
    {
        private const string BackBinding = "<Keyboard>/escape";

        [Tooltip("Raised when the player presses Android back.")]
        [SerializeField] private VoidEventChannelSO _pauseRequested;

        private InputAction _back;

        private void Awake()
        {
            if (_pauseRequested == null)
            {
                Debug.LogError($"{nameof(BackButtonRelay)} on '{name}' has no Pause Requested channel.", this);
                enabled = false;
                return;
            }

            if (Application.platform != RuntimePlatform.Android && !Application.isEditor)
            {
                enabled = false;
                return;
            }

            _back = new InputAction("Back", InputActionType.Button, BackBinding);
            _back.performed += OnBack;
        }

        private void OnEnable()
        {
            _back?.Enable();
        }

        private void OnDisable()
        {
            _back?.Disable();
        }

        private void OnDestroy()
        {
            if (_back == null)
            {
                return;
            }

            _back.performed -= OnBack;
            _back.Dispose();
        }

        private void OnBack(InputAction.CallbackContext context)
        {
            _pauseRequested.Raise();
        }
    }
}
