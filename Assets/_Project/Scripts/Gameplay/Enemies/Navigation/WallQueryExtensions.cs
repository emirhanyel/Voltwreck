using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>Path checks built on <see cref="IWallQuery"/>.</summary>
    public static class WallQueryExtensions
    {
        // Shorter than this, a path has no usable direction.
        private const float MinDistance = 1e-4f;

        /// <summary>
        /// Whether a circle of <paramref name="castRadius"/> can sweep from <paramref name="from"/> toward
        /// <paramref name="to"/>, stopping <paramref name="endInset"/> short of it.
        /// </summary>
        /// <remarks>
        /// The inset is the caster's radius plus the target's: the sweep ends where the two would touch, so a
        /// wall right behind the target (a player hugging a wall) doesn't count as blocking the path.
        /// </remarks>
        /// <param name="strict">Grazing a wall counts as blocked too.</param>
        public static bool IsPathClear(this IWallQuery walls, Vector2 from, Vector2 to, float castRadius, float endInset, out WallHit hit,
            bool strict = false)
        {
            Vector2 offset = to - from;
            float distance = offset.magnitude;
            float length = distance - endInset;
            if (distance < MinDistance || length <= 0f)
            {
                hit = default;
                return true;
            }

            return !walls.CircleCast(from, castRadius, offset / distance, length, out hit, strict);
        }
    }
}
