using Game.Core.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay.Input
{
    /// <summary>
    /// The only gameplay class that knows about the Input System. Owns the generated
    /// <see cref="Controls"/> wrapper and exposes plain values for the rest of the player to poll.
    /// The on-screen move stick needs nothing here: it feeds the same gamepad bindings. The aiming finger
    /// arrives through a channel, because the UI decides which finger aims.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [Tooltip("Raised by the touch controls. Optional: without it touch aiming does nothing.")]
        [SerializeField] private AimTouchEventChannelSO _aimTouchChanged;

        [Tooltip("Raised when a mouse press starts on UI, and when it ends. Optional: without it UI clicks also fire.")]
        [SerializeField] private BoolEventChannelSO _mouseBlockedChanged;

        private Controls _controls;
        private bool _isMouseBlocked;

        /// <summary>Move input, each axis in -1..1 (keyboard diagonals can reach length ~1.41).</summary>
        public Vector2 Move => _controls.Player.Move.ReadValue<Vector2>();

        /// <summary>True while the fire button / trigger is held. A mouse press that started on UI doesn't count.</summary>
        public bool FireHeld => _controls.Player.Fire.IsPressed() && !(_isMouseBlocked && IsFiringWithMouse);

        /// <summary>True on the frame the dash button went down. No dash behaviour uses it yet.</summary>
        public bool DashPressedThisFrame => _controls.Player.Dash.WasPressedThisFrame();

        /// <summary>Latest aim stick value (gamepad right stick).</summary>
        public Vector2 AimStick { get; private set; }

        /// <summary>Latest mouse position, in screen pixels.</summary>
        public Vector2 PointerScreenPosition { get; private set; }

        /// <summary>Whether the most recent aim input came from the mouse rather than a stick.</summary>
        public bool LastAimInputWasPointer { get; private set; }

        /// <summary>The finger that aims and fires, if any.</summary>
        public AimTouchInfo AimTouch { get; private set; }

        private bool IsFiringWithMouse => _controls.Player.Fire.activeControl?.device is Mouse;

        private void Awake()
        {
            _controls = new Controls();
            // Aim is a PassThrough action: every change from every bound control arrives here,
            // so we can tell the mouse from the stick (a Value action would keep only the
            // largest-magnitude control, and mouse pixels always beat a stick's 0..1).
            _controls.Player.Aim.performed += OnAim;
            _controls.Player.Aim.canceled += OnAimCanceled;
        }

        private void OnEnable()
        {
            _controls.Player.Enable();
            if (_aimTouchChanged != null)
            {
                _aimTouchChanged.OnEventRaised += OnAimTouchChanged;
            }

            if (_mouseBlockedChanged != null)
            {
                _mouseBlockedChanged.OnEventRaised += OnMouseBlockedChanged;
            }
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
            if (_aimTouchChanged != null)
            {
                _aimTouchChanged.OnEventRaised -= OnAimTouchChanged;
            }

            if (_mouseBlockedChanged != null)
            {
                _mouseBlockedChanged.OnEventRaised -= OnMouseBlockedChanged;
            }

            AimTouch = default;
            _isMouseBlocked = false;
        }

        private void OnDestroy()
        {
            _controls.Player.Aim.performed -= OnAim;
            _controls.Player.Aim.canceled -= OnAimCanceled;
            _controls.Dispose();
        }

        private void OnAimTouchChanged(AimTouchInfo touch)
        {
            AimTouch = touch;
        }

        private void OnMouseBlockedChanged(bool isBlocked)
        {
            _isMouseBlocked = isBlocked;
        }

        private void OnAim(InputAction.CallbackContext context)
        {
            Vector2 value = context.ReadValue<Vector2>();
            if (context.control.device is Mouse)
            {
                PointerScreenPosition = value;
                LastAimInputWasPointer = true;
            }
            else
            {
                AimStick = value;
                LastAimInputWasPointer = false;
            }
        }

        private void OnAimCanceled(InputAction.CallbackContext context)
        {
            // Canceled fires when the action is disabled or a control resets; a stick must not stay "pushed".
            if (!(context.control.device is Mouse))
            {
                AimStick = Vector2.zero;
            }
        }
    }
}
