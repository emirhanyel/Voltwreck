using Game.Gameplay.Player;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Pure angle math for turning a sprite (drawn facing +X) toward a direction.</summary>
    public static class FacingMath
    {
        // Shorter than this, a vector has no usable direction.
        private const float MinDirectionSqr = 1e-6f;

        /// <summary>
        /// Z rotation in degrees that points +X along <paramref name="direction"/> (any length).
        /// False, with 0 degrees, when the vector is about zero.
        /// </summary>
        public static bool TryGetAngle(Vector2 direction, out float degrees)
        {
            if (direction.sqrMagnitude <= MinDirectionSqr)
            {
                degrees = 0f;
                return false;
            }

            degrees = AimResolver.ToAngleDegrees(direction);
            return true;
        }

        /// <summary>
        /// Turns <paramref name="current"/> toward <paramref name="direction"/> the shortest way round, by at
        /// most <paramref name="maxStep"/> degrees and without overshooting. The result is within -180..180.
        /// An about-zero direction or a step of 0 or less returns <paramref name="current"/> unchanged.
        /// </summary>
        public static float TurnToward(float current, Vector2 direction, float maxStep)
        {
            if (maxStep <= 0f || !TryGetAngle(direction, out float target))
            {
                return current;
            }

            // DeltaAngle from 0 wraps the result, so it can't grow while turning round and round.
            return Mathf.DeltaAngle(0f, Mathf.MoveTowardsAngle(current, target, maxStep));
        }

        /// <summary>
        /// <paramref name="velocity"/> when it is at least <paramref name="minSpeed"/> fast, otherwise
        /// <paramref name="fallback"/>: the direction of a nearly stopped body is mostly noise.
        /// </summary>
        public static Vector2 DirectionOrFallback(Vector2 velocity, Vector2 fallback, float minSpeed)
        {
            float sqrSpeed = velocity.sqrMagnitude;
            return sqrSpeed > MinDirectionSqr && sqrSpeed >= minSpeed * minSpeed ? velocity : fallback;
        }
    }
}
