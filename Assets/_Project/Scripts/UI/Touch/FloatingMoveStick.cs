using UnityEngine;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace Game.UI.Touch
{
    /// <summary>
    /// The move stick that appears under the thumb. It writes to a virtual gamepad's left stick, the same
    /// control the old fixed stick used, so the dead zone and the movement code don't know the difference.
    /// </summary>
    /// <remarks>
    /// <see cref="TouchInputRouter"/> decides which finger drives it. Put it on an object that stays active,
    /// not on the ring, because the ring is switched off while no finger moves.
    /// Expects a Screen Space - Overlay canvas, where world positions are screen pixels.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class FloatingMoveStick : OnScreenControl
    {
        [Tooltip("Background circle. Moves to the touch point.")]
        [SerializeField] private RectTransform _ring;

        [Tooltip("Child of the ring, anchored to its center. Follows the finger.")]
        [SerializeField] private RectTransform _knob;

        [Tooltip("Finger distance for full speed, in canvas units.")]
        [SerializeField, Min(1f)] private float _range = 130f;

        [InputControl(layout = "Vector2")]
        [SerializeField] private string _controlPath = "<Gamepad>/leftStick";

        private Canvas _canvas;
        private Vector2 _value;

        protected override string controlPathInternal
        {
            get => _controlPath;
            set => _controlPath = value;
        }

        /// <summary>Shows the stick where the finger went down and applies the finger's offset.</summary>
        /// <param name="start">Where the finger went down, in pixels.</param>
        /// <param name="position">Where the finger is now, in pixels.</param>
        /// <param name="safeArea">The drawn ring stays inside this area, in pixels.</param>
        public void Hold(Vector2 start, Vector2 position, Rect safeArea)
        {
            if (!isActiveAndEnabled)
            {
                return; // missing references, already reported in Awake
            }

            float scale = _canvas.scaleFactor;
            SetValue(FloatingStickMath.Value(start, position, _range * scale));

            // Only the drawing is clamped. Clamping the origin too would push the stick by itself
            // when the thumb lands next to the notch or the screen edge.
            float radius = _ring.rect.width * 0.5f * scale;
            _ring.position = FloatingStickMath.ClampCircle(start, radius, safeArea);
            _knob.anchoredPosition = _value * _range;
            SetVisible(true);
        }

        /// <summary>Centers and hides the stick.</summary>
        public void Release()
        {
            SetValue(Vector2.zero);
            SetVisible(false);
        }

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
            if (_ring == null || _knob == null || _canvas == null)
            {
                Debug.LogError($"{nameof(FloatingMoveStick)} on '{name}' has unassigned references or no Canvas.", this);
                enabled = false;
                return;
            }

            _canvas = _canvas.rootCanvas;
            SetVisible(false);
        }

        protected override void OnDisable()
        {
            base.OnDisable(); // also resets or removes the virtual control
            _value = Vector2.zero;
            SetVisible(false);
        }

        private void SetValue(Vector2 value)
        {
            if (value != _value)
            {
                _value = value;
                SendValueToControl(value);
            }
        }

        private void SetVisible(bool visible)
        {
            if (_ring != null && _ring.gameObject.activeSelf != visible)
            {
                _ring.gameObject.SetActive(visible);
            }
        }
    }
}
