using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>Pure top-down movement math.</summary>
    public static class TopDownMovement
    {
        /// <summary>
        /// Velocity for a move input. The input is clamped to length 1, so diagonal keyboard input
        /// (length ~1.41) is not faster than a stick pushed fully in one direction, while a
        /// half-pushed stick still moves at half speed.
        /// </summary>
        public static Vector2 Velocity(Vector2 moveInput, float speed)
        {
            return Vector2.ClampMagnitude(moveInput, 1f) * speed;
        }
    }
}
