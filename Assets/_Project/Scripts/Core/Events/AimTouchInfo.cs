using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>State of the finger that aims and fires. The default value means "no finger".</summary>
    public readonly struct AimTouchInfo
    {
        /// <summary>Creates the state of a held aim finger.</summary>
        /// <param name="screenPosition">Finger position in screen pixels.</param>
        public AimTouchInfo(Vector2 screenPosition)
        {
            IsHeld = true;
            ScreenPosition = screenPosition;
        }

        /// <summary>True while the finger is down.</summary>
        public bool IsHeld { get; }

        /// <summary>Finger position in screen pixels. Only meaningful while <see cref="IsHeld"/>.</summary>
        public Vector2 ScreenPosition { get; }
    }
}
