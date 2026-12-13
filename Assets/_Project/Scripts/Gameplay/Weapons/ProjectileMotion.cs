using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>Pure movement math for straight-flying projectiles.</summary>
    public static class ProjectileMotion
    {
        /// <summary>Distance covered in one frame. Never negative.</summary>
        public static float StepDistance(float speed, float deltaTime)
        {
            float distance = speed * deltaTime;
            return distance > 0f ? distance : 0f;
        }

        /// <summary>
        /// Moves <paramref name="position"/> by <paramref name="distance"/> along <paramref name="direction"/>
        /// (normalized here). A zero direction leaves the position unchanged.
        /// </summary>
        public static Vector2 Advance(Vector2 position, Vector2 direction, float distance)
        {
            float sqrMagnitude = direction.sqrMagnitude;
            if (sqrMagnitude <= 0f)
            {
                return position;
            }

            return position + direction / Mathf.Sqrt(sqrMagnitude) * distance;
        }
    }
}
