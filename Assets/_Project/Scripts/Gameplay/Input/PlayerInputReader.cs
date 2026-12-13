using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay.Input
{
    /// <summary>
    /// The only gameplay class that knows about the Input System. Owns the generated
    /// <see cref="Controls"/> wrapper and exposes plain values for the rest of the player to poll.
    /// Touch needs nothing here: OnScreenStick feeds the same gamepad bindings.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private Controls _controls;

        /// <summary>Move input, each axis in -1..1 (keyboard diagonals can reach length ~1.41).</summary>
        public Vector2 Move => _controls.Player.Move.ReadValue<Vector2>();

        /// <summary>True while the fire button / trigger is held.</summary>
        public bool FireHeld => _controls.Player.Fire.IsPressed();

        /// <summary>True on the frame the dash button went down. No dash behaviour uses it yet.</summary>
        public bool DashPressedThisFrame => _controls.Player.Dash.WasPressedThisFrame();

        /// <summary>Latest aim stick value (gamepad or on-screen right stick).</summary>
        public Vector2 AimStick { get; private set; }

        /// <summary>Latest mouse position, in screen pixels.</summary>
        public Vector2 PointerScreenPosition { get; private set; }

        /// <summary>Whether the most recent aim input came from the mouse rather than a stick.</summary>
        public bool LastAimInputWasPointer { get; private set; }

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
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
        }

        private void OnDestroy()
        {
            _controls.Player.Aim.performed -= OnAim;
            _controls.Player.Aim.canceled -= OnAimCanceled;
            _controls.Dispose();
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
