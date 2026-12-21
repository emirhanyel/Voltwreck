using UnityEngine;

namespace Game.UI.Touch
{
    /// <summary>
    /// Pure math for the part of the screen where a finger moves the player. It ends at the arena's left
    /// wall, so touches inside the arena aim, but keeps a minimum width so there is room for the thumb.
    /// </summary>
    public static class MoveZone
    {
        /// <summary>Screen x where the move zone ends, in pixels.</summary>
        /// <param name="safeArea">Usable part of the screen, in pixels.</param>
        /// <param name="arenaLeftEdge">Screen x of the arena's left wall. NaN = not known yet.</param>
        /// <param name="minWidthFraction">Minimum width as a fraction (0..1) of the safe area's width.</param>
        public static float RightEdge(Rect safeArea, float arenaLeftEdge, float minWidthFraction)
        {
            float minimum = safeArea.xMin + safeArea.width * Mathf.Clamp01(minWidthFraction);
            return arenaLeftEdge > minimum ? arenaLeftEdge : minimum; // false for NaN
        }

        /// <summary>Whether a touch lands in the move zone. Parameters as in <see cref="RightEdge"/>.</summary>
        public static bool Contains(Vector2 position, Rect safeArea, float arenaLeftEdge, float minWidthFraction)
        {
            return position.x < RightEdge(safeArea, arenaLeftEdge, minWidthFraction);
        }
    }
}
