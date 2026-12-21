using Game.Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Game.UI.Pointer
{
    /// <summary>
    /// Tells gameplay when a left mouse press belongs to the UI, so clicking a button doesn't fire a shot.
    /// The rule lives in <see cref="MousePressGate"/>. Touches are handled by the touch controls instead.
    /// </summary>
    /// <remarks>
    /// Runs before the default order, so the player already knows on the frame of the press.
    /// </remarks>
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class MousePressRouter : MonoBehaviour
    {
        [Tooltip("Raised with true when a left press starts on UI, and with false when it is released.")]
        [SerializeField] private BoolEventChannelSO _mouseBlockedChanged;

        private readonly MousePressGate _gate = new MousePressGate();
        private bool _lastBlocked;

        private void Awake()
        {
            if (_mouseBlockedChanged == null)
            {
                Debug.LogError($"{nameof(MousePressRouter)} on '{name}' has no channel.", this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            _gate.Tick(false, false, false);
            Publish();
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            bool pressed = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool held = mouse != null && mouse.leftButton.isPressed;
            _gate.Tick(pressed, held, pressed && IsOverUi());
            Publish();
        }

        private static bool IsOverUi()
        {
            EventSystem eventSystem = EventSystem.current;
            return eventSystem != null && eventSystem.IsPointerOverGameObject();
        }

        private void Publish()
        {
            if (_gate.IsBlocked != _lastBlocked)
            {
                _lastBlocked = _gate.IsBlocked;
                _mouseBlockedChanged.Raise(_lastBlocked);
            }
        }
    }
}
