using UnityEngine;

namespace Game.UI.Layout
{
    /// <summary>Pure math for <see cref="SafeAreaFitter"/>, split out so it can be unit tested.</summary>
    public static class SafeAreaMath
    {
        /// <summary>
        /// Converts a safe area in screen pixels to normalized RectTransform anchors (0..1).
        /// Returns the full screen (0,0)-(1,1) when the screen size is not positive.
        /// </summary>
        /// <param name="safeArea">Safe area in pixels, as <c>Screen.safeArea</c> gives it.</param>
        /// <param name="screenSize">Screen width and height in pixels.</param>
        /// <param name="anchorMin">Bottom-left anchor.</param>
        /// <param name="anchorMax">Top-right anchor.</param>
        public static void ToAnchors(Rect safeArea, Vector2 screenSize, out Vector2 anchorMin, out Vector2 anchorMax)
        {
            if (!(screenSize.x > 0f) || !(screenSize.y > 0f))
            {
                anchorMin = Vector2.zero;
                anchorMax = Vector2.one;
                return;
            }

            anchorMin = new Vector2(
                Mathf.Clamp01(safeArea.xMin / screenSize.x),
                Mathf.Clamp01(safeArea.yMin / screenSize.y));
            anchorMax = new Vector2(
                Mathf.Clamp01(safeArea.xMax / screenSize.x),
                Mathf.Clamp01(safeArea.yMax / screenSize.y));
        }
    }
}
