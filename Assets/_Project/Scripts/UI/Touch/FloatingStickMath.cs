using UnityEngine;

namespace Game.UI.Touch
{
    /// <summary>Pure math for the floating move stick. All positions are in screen pixels.</summary>
    public static class FloatingStickMath
    {
        /// <summary>Whether a touch lands on the left half of the usable area.</summary>
        public static bool IsLeftHalf(Vector2 position, Rect area)
        {
            return position.x < area.center.x;
        }

        /// <summary>Stick value for a finger: its offset from the origin, full (length 1) at the range.</summary>
        /// <param name="origin">Where the finger went down.</param>
        /// <param name="position">Where the finger is now.</param>
        /// <param name="range">Offset that means fully pushed. Not positive gives zero.</param>
        public static Vector2 Value(Vector2 origin, Vector2 position, float range)
        {
            return range > 0f ? Vector2.ClampMagnitude((position - origin) / range, 1f) : Vector2.zero;
        }

        /// <summary>
        /// Moves a circle's center so the whole circle is inside the area, or centers it on an axis
        /// where it doesn't fit.
        /// </summary>
        public static Vector2 ClampCircle(Vector2 center, float radius, Rect area)
        {
            return new Vector2(
                ClampAxis(center.x, radius, area.xMin, area.xMax),
                ClampAxis(center.y, radius, area.yMin, area.yMax));
        }

        private static float ClampAxis(float value, float radius, float min, float max)
        {
            return max - min < radius * 2f
                ? (min + max) * 0.5f
                : Mathf.Clamp(value, min + radius, max - radius);
        }
    }
}
