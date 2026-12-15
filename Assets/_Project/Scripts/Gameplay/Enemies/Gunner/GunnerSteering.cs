using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Where a target is relative to a preferred distance band.</summary>
    public enum RangeBand
    {
        TooClose,
        InBand,
        TooFar,
    }

    /// <summary>
    /// Pure steering math for enemies that hold a distance band around a target: back away when too
    /// close, approach when too far, strafe sideways inside the band. Combine with
    /// <see cref="ChaserSteering.Steer"/> for acceleration-limited movement.
    /// </summary>
    public static class GunnerSteering
    {
        // Closer than this the direction is meaningless (and normalizing would divide by ~0).
        private const float MinDistanceSqr = 1e-6f;

        /// <summary>Classifies <paramref name="distance"/> against [min, max]. Both bounds count as in the band.</summary>
        public static RangeBand Classify(float distance, float minDistance, float maxDistance)
        {
            if (distance < minDistance)
            {
                return RangeBand.TooClose;
            }

            return distance > maxDistance ? RangeBand.TooFar : RangeBand.InBand;
        }

        /// <summary>
        /// The velocity the enemy wants: away from or toward <paramref name="target"/> at
        /// <paramref name="speed"/>, or, inside the band, perpendicular to the target direction at
        /// <paramref name="strafeSpeed"/>. <paramref name="strafeSign"/> &gt;= 0 strafes clockwise around the
        /// target (to the left, seen from the enemy facing it), &lt; 0 counter-clockwise. Zero when on top of the target.
        /// </summary>
        public static Vector2 DesiredVelocity(
            Vector2 position, Vector2 target, float minDistance, float maxDistance,
            float speed, float strafeSpeed, int strafeSign)
        {
            Vector2 toTarget = target - position;
            float sqrDistance = toTarget.sqrMagnitude;
            if (sqrDistance <= MinDistanceSqr)
            {
                return Vector2.zero;
            }

            float distance = Mathf.Sqrt(sqrDistance);
            Vector2 direction = toTarget / distance;

            switch (Classify(distance, minDistance, maxDistance))
            {
                case RangeBand.TooClose:
                    return -direction * speed;
                case RangeBand.TooFar:
                    return direction * speed;
                default:
                    // The target direction rotated +90° (to the enemy's left) circles the target clockwise.
                    var perpendicular = new Vector2(-direction.y, direction.x);
                    return (strafeSign >= 0 ? perpendicular : -perpendicular) * strafeSpeed;
            }
        }
    }
}
