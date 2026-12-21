using System.Collections.Generic;
using Game.Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.UI.Touch
{
    /// <summary>
    /// Reads the touchscreen and sends each finger where it belongs: the move finger to the
    /// <see cref="FloatingMoveStick"/>, the aim finger to a channel. The rules live in
    /// <see cref="TouchRoleTracker"/> and <see cref="MoveZone"/>.
    /// </summary>
    /// <remarks>
    /// Lives in UI because it must ask the EventSystem whether a touch started on a button or overlay.
    /// Only reads real touches, never the mouse. In the Editor, test with the Device Simulator.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TouchInputRouter : MonoBehaviour
    {
        // The Input System's Touchscreen has 10 touch slots.
        private const int MaxFingers = 10;

        [SerializeField] private FloatingMoveStick _moveStick;

        [Tooltip("Raised when the aiming finger is pressed, dragged or lifted.")]
        [SerializeField] private AimTouchEventChannelSO _aimTouch;

        [Header("Move zone")]
        [Tooltip("Raised with the screen x of the arena's left wall. Optional: without it the minimum width is used.")]
        [SerializeField] private FloatEventChannelSO _arenaLeftEdgeChanged;

        [Tooltip("The move zone ends at the arena's left wall, but is never narrower than this part of the safe area.")]
        [SerializeField, Range(0f, 1f)] private float _minMoveZoneFraction = 0.2f;

        private readonly TouchRoleTracker _tracker = new TouchRoleTracker(MaxFingers);
        private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();
        private PointerEventData _pointerData;
        private AimTouchInfo _lastAim;
        private bool _isFirstUpdate;
        private float _arenaLeftEdge = float.NaN; // not known yet

        private void Awake()
        {
            if (_moveStick == null || _aimTouch == null)
            {
                Debug.LogError($"{nameof(TouchInputRouter)} on '{name}' has unassigned references.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _isFirstUpdate = true;
            if (_arenaLeftEdgeChanged != null)
            {
                _arenaLeftEdgeChanged.OnEventRaised += OnArenaLeftEdgeChanged;
            }
        }

        private void OnDisable()
        {
            if (_arenaLeftEdgeChanged != null)
            {
                _arenaLeftEdgeChanged.OnEventRaised -= OnArenaLeftEdgeChanged;
            }

            _tracker.ReleaseAll();
            if (_moveStick != null)
            {
                _moveStick.Release();
            }

            if (_aimTouch != null)
            {
                SetAim(default);
            }
        }

        private void Update()
        {
            // Frozen = paused or game over, the same rule as PlayerController. Fingers already down
            // when the scene (re)loads are ignored too.
            bool canControl = Time.deltaTime > 0f && !_isFirstUpdate;
            _isFirstUpdate = false;

            Rect safeArea = Screen.safeArea;
            TrackFingers(canControl, safeArea);
            if (!canControl)
            {
                _tracker.ReleaseAll();
            }

            if (_tracker.TryGet(TouchRole.Move, out Vector2 start, out Vector2 position))
            {
                _moveStick.Hold(start, position, safeArea);
            }
            else
            {
                _moveStick.Release();
            }

            bool isAiming = _tracker.TryGet(TouchRole.Aim, out _, out Vector2 aimPosition);
            SetAim(isAiming ? new AimTouchInfo(aimPosition) : default);
        }

        private void OnArenaLeftEdgeChanged(float screenX)
        {
            _arenaLeftEdge = screenX;
        }

        private void TrackFingers(bool canControl, Rect safeArea)
        {
            _tracker.BeginFrame();
            Touchscreen screen = Touchscreen.current;
            if (screen == null)
            {
                _tracker.RemoveLifted();
                return;
            }

            // Two passes: free the roles of lifted fingers before giving roles to new ones.
            for (int i = 0; i < screen.touches.Count; i++)
            {
                TouchControl touch = screen.touches[i];
                if (touch.isInProgress)
                {
                    _tracker.TryUpdate(touch.touchId.ReadValue(), touch.position.ReadValue());
                }
            }

            _tracker.RemoveLifted();

            for (int i = 0; i < screen.touches.Count; i++)
            {
                TouchControl touch = screen.touches[i];
                if (!touch.isInProgress)
                {
                    continue;
                }

                int id = touch.touchId.ReadValue();
                Vector2 position = touch.position.ReadValue();
                if (!_tracker.TryUpdate(id, position))
                {
                    Vector2 start = touch.startPosition.ReadValue();
                    bool isInMoveZone = MoveZone.Contains(start, safeArea, _arenaLeftEdge, _minMoveZoneFraction);
                    _tracker.Add(id, start, position, isInMoveZone, canControl && !IsOverUi(start));
                }
            }
        }

        // Raycasts directly instead of IsPointerOverGameObject, which only knows a new touch after the
        // EventSystem's own Update, and that may run after this one.
        private bool IsOverUi(Vector2 screenPosition)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            _pointerData ??= new PointerEventData(eventSystem);
            _pointerData.position = screenPosition;
            eventSystem.RaycastAll(_pointerData, _raycastResults);
            return _raycastResults.Count > 0;
        }

        private void SetAim(AimTouchInfo aim)
        {
            if (aim.IsHeld != _lastAim.IsHeld || aim.ScreenPosition != _lastAim.ScreenPosition)
            {
                _lastAim = aim;
                _aimTouch.Raise(aim);
            }
        }
    }
}
