using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Settings
{
    /// <summary>A slider that also tells when a change is finished: once per drag or tap, and per arrow key step.</summary>
    /// <remarks>
    /// Extends Slider instead of sitting next to it: with two components, the order in which Unity calls their
    /// pointer handlers would depend on their order on the object.
    /// </remarks>
    public sealed class VolumeSlider : Slider
    {
        private bool _isHeld;

        /// <summary>Raised after the last value change of one move.</summary>
        public event Action Released;

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button == PointerEventData.InputButton.Left && IsActive() && IsInteractable())
            {
                _isHeld = true;
            }
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (_isHeld && eventData.button == PointerEventData.InputButton.Left)
            {
                _isHeld = false;
                Released?.Invoke();
            }
        }

        // Arrow keys and gamepad: there is nothing to let go of, so every step counts.
        public override void OnMove(AxisEventData eventData)
        {
            float before = value;
            base.OnMove(eventData);
            if (value != before)
            {
                Released?.Invoke();
            }
        }
    }
}
