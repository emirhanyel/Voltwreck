using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>Pure math for an unrotated orthographic camera looking at the XY plane.</summary>
    public static class OrthographicView
    {
        /// <summary>Half the width and height the camera sees, in world units.</summary>
        /// <param name="orthographicSize">The camera's orthographic size (half its view height).</param>
        /// <param name="aspect">View width divided by height.</param>
        public static Vector2 HalfSize(float orthographicSize, float aspect)
        {
            return new Vector2(orthographicSize * aspect, orthographicSize);
        }

        /// <summary>World point under a screen position. Returns the camera position for an empty view.</summary>
        /// <param name="screenPosition">Position in screen pixels.</param>
        /// <param name="pixelRect">The camera's view in screen pixels.</param>
        /// <param name="cameraPosition">World position of the camera.</param>
        /// <param name="orthographicSize">The camera's orthographic size.</param>
        public static Vector2 ScreenToWorld(Vector2 screenPosition, Rect pixelRect, Vector2 cameraPosition,
            float orthographicSize)
        {
            if (!(pixelRect.width > 0f) || !(pixelRect.height > 0f))
            {
                return cameraPosition;
            }

            float unitsPerPixel = orthographicSize * 2f / pixelRect.height;
            return cameraPosition + (screenPosition - pixelRect.center) * unitsPerPixel;
        }

        /// <summary>Screen position of a world point; the inverse of <see cref="ScreenToWorld"/>.
        /// Returns the view's center for an orthographic size that is not positive.</summary>
        /// <param name="worldPosition">Point on the XY plane.</param>
        /// <param name="pixelRect">The camera's view in screen pixels.</param>
        /// <param name="cameraPosition">World position of the camera.</param>
        /// <param name="orthographicSize">The camera's orthographic size.</param>
        public static Vector2 WorldToScreen(Vector2 worldPosition, Rect pixelRect, Vector2 cameraPosition,
            float orthographicSize)
        {
            if (!(orthographicSize > 0f))
            {
                return pixelRect.center;
            }

            float pixelsPerUnit = pixelRect.height / (orthographicSize * 2f);
            return pixelRect.center + (worldPosition - cameraPosition) * pixelsPerUnit;
        }
    }
}
