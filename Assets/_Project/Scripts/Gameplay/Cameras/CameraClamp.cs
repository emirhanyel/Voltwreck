using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>Pure math that keeps a camera's view inside a rectangle.</summary>
    public static class CameraClamp
    {
        /// <summary>
        /// Nearest camera position that shows nothing outside the bounds. On an axis where the view is
        /// larger than the bounds, the camera is centered on them instead.
        /// </summary>
        /// <param name="position">Wanted camera position.</param>
        /// <param name="viewHalfSize">Half the view's width and height, in world units.</param>
        /// <param name="bounds">World area to stay inside.</param>
        public static Vector2 Clamp(Vector2 position, Vector2 viewHalfSize, Rect bounds)
        {
            return new Vector2(
                ClampAxis(position.x, viewHalfSize.x, bounds.xMin, bounds.xMax),
                ClampAxis(position.y, viewHalfSize.y, bounds.yMin, bounds.yMax));
        }

        private static float ClampAxis(float value, float halfSize, float min, float max)
        {
            return max - min <= halfSize * 2f
                ? (min + max) * 0.5f
                : Mathf.Clamp(value, min + halfSize, max - halfSize);
        }
    }
}
