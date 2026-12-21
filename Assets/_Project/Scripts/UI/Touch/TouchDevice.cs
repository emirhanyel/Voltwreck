using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.UI.Touch
{
    /// <summary>The one rule for "is this a touch device": phones, tablets and mobile browsers.</summary>
    public static class TouchDevice
    {
        /// <summary>True if the player is expected to use touch.</summary>
        public static bool IsPresent => Application.isMobilePlatform || Touchscreen.current != null;
    }
}
