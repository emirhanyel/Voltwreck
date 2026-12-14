using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Waves
{
    /// <summary>Chooses where an enemy appears: away from the player, so it doesn't spawn on top of them.</summary>
    public static class SpawnPointPicker
    {
        /// <summary>
        /// Picks a random point at least <paramref name="minDistance"/> from the player. If none is that
        /// far, picks the farthest point. Allocates nothing.
        /// </summary>
        /// <param name="points">Candidate positions.</param>
        /// <param name="playerPosition">Position to keep away from.</param>
        /// <param name="minDistance">Smallest allowed distance to the player.</param>
        /// <param name="random">Source of randomness (seed it for repeatable results).</param>
        /// <returns>Index into <paramref name="points"/>, or -1 if it is empty.</returns>
        /// <exception cref="ArgumentNullException">points or random is null.</exception>
        public static int Pick(IReadOnlyList<Vector2> points, Vector2 playerPosition, float minDistance, System.Random random)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            float minSqr = minDistance > 0f ? minDistance * minDistance : 0f;
            int eligible = 0;
            int farthest = -1;
            float farthestSqr = -1f;

            for (int i = 0; i < points.Count; i++)
            {
                float sqr = (points[i] - playerPosition).sqrMagnitude;
                if (sqr >= minSqr)
                {
                    eligible++;
                }

                if (sqr > farthestSqr)
                {
                    farthestSqr = sqr;
                    farthest = i;
                }
            }

            if (eligible == 0)
            {
                return farthest; // -1 when there are no points
            }

            // Second pass: return the k-th eligible point, so no list of candidates is needed.
            int k = random.Next(eligible);
            for (int i = 0; i < points.Count; i++)
            {
                if ((points[i] - playerPosition).sqrMagnitude >= minSqr)
                {
                    if (k == 0)
                    {
                        return i;
                    }

                    k--;
                }
            }

            return farthest; // unreachable
        }
    }
}
