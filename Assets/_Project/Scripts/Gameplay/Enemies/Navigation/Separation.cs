using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>Pure math for a light push away from nearby enemies, so groups spread out instead of stacking.</summary>
    public static class Separation
    {
        // Closer than this, two centers have no usable direction between them.
        private const float MinDistance = 1e-4f;

        /// <summary>
        /// Sum of pushes away from each neighbour whose surface is within <paramref name="range"/> of this
        /// body's surface. Each push is weighted 1 when touching or overlapping, falling to 0 at the range. The
        /// result is at most 1 long.
        /// </summary>
        /// <param name="tieBreak">Unit direction used for a neighbour exactly on this enemy's center.</param>
        public static Vector2 Push(
            Vector2 position, float radius, Vector2[] positions, float[] radii, int count, float range, Vector2 tieBreak)
        {
            if (range <= 0f || count <= 0)
            {
                return Vector2.zero;
            }

            Vector2 sum = Vector2.zero;
            for (int i = 0; i < count; i++)
            {
                Vector2 away = position - positions[i];
                float distance = away.magnitude;
                float gap = distance - radius - radii[i];
                if (gap >= range)
                {
                    continue;
                }

                float weight = 1f - Mathf.Max(0f, gap) / range;
                Vector2 direction = distance > MinDistance ? away / distance : tieBreak;
                sum += direction * weight;
            }

            return Vector2.ClampMagnitude(sum, 1f);
        }
    }
}
