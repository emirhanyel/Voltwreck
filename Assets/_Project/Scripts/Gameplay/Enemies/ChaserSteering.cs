using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Pure steering math for enemies that run straight at a target.</summary>
    public static class ChaserSteering
    {
        // Closer than this the direction is meaningless (and normalizing would divide by ~0).
        private const float MinDistanceSqr = 1e-6f;

        /// <summary>
        /// Velocity pointing from <paramref name="position"/> at <paramref name="target"/> with length
        /// <paramref name="speed"/>. Zero when already on the target.
        /// </summary>
        public static Vector2 DesiredVelocity(Vector2 position, Vector2 target, float speed)
        {
            Vector2 toTarget = target - position;
            float sqrDistance = toTarget.sqrMagnitude;
            if (sqrDistance <= MinDistanceSqr)
            {
                return Vector2.zero;
            }

            return toTarget / Mathf.Sqrt(sqrDistance) * speed;
        }

        /// <summary>
        /// Moves <paramref name="current"/> toward <paramref name="desired"/>, changing it by at most
        /// <paramref name="maxAcceleration"/> × <paramref name="deltaTime"/>. This gives chasers inertia:
        /// they curve toward a moving target instead of snapping, and recover after being pushed.
        /// </summary>
        public static Vector2 Steer(Vector2 current, Vector2 desired, float maxAcceleration, float deltaTime)
        {
            float maxChange = maxAcceleration * deltaTime;
            if (maxChange <= 0f)
            {
                return current;
            }

            return current + Vector2.ClampMagnitude(desired - current, maxChange);
        }
    }
}
