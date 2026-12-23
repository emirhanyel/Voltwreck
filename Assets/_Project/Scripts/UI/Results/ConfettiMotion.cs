using UnityEngine;

namespace Game.UI.Results
{
    /// <summary>Pure flight of one piece of confetti: thrown, slowed down by the air, then sinking.</summary>
    public static class ConfettiMotion
    {
        /// <summary>Distance from the start after some seconds, in the units of the arguments.</summary>
        /// <param name="velocity">Speed at the start, per second.</param>
        /// <param name="gravity">Downward acceleration, per second squared.</param>
        /// <param name="drag">How fast the air stops it, per second. Must be greater than 0.</param>
        /// <param name="time">Seconds since the start.</param>
        public static Vector2 Offset(Vector2 velocity, float gravity, float drag, float time)
        {
            // The exact solution of "acceleration = gravity - drag x velocity", so the path doesn't depend on
            // the frame rate. It ends up sinking at a constant gravity / drag.
            float sinkSpeed = gravity / drag;
            float flown = (1f - Mathf.Exp(-drag * time)) / drag;
            return new Vector2(velocity.x * flown, (velocity.y + sinkSpeed) * flown - sinkSpeed * time);
        }
    }
}
