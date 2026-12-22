using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>The first wall a circle cast ran into.</summary>
    public readonly struct WallHit
    {
        public WallHit(Vector2 point, Vector2 normal, float distance, Rect wallBounds)
        {
            Point = point;
            Normal = normal;
            Distance = distance;
            WallBounds = wallBounds;
        }

        /// <summary>Contact point on the wall.</summary>
        public Vector2 Point { get; }

        /// <summary>Wall surface normal at the contact, pointing back toward the caster.</summary>
        public Vector2 Normal { get; }

        /// <summary>How far the circle travelled before touching the wall.</summary>
        public float Distance { get; }

        /// <summary>Axis-aligned bounds of the wall that was hit, used to find its ends.</summary>
        public Rect WallBounds { get; }
    }

    /// <summary>
    /// Sweeps a circle against the walls. The navigation logic sees walls only through this interface,
    /// so it runs on Physics2D in the game and on a fake in tests.
    /// </summary>
    /// <remarks>
    /// Implementations report only walls the cast moves into: a hit whose normal does not clearly oppose
    /// the cast direction (a wall it touches from behind, or one it only grazes) is ignored, so an enemy
    /// resting against a wall can still move away from or along it. A strict cast also reports grazes: use it
    /// where cutting a corner matters.
    /// </remarks>
    public interface IWallQuery
    {
        /// <param name="origin">Start of the sweep (the circle's center).</param>
        /// <param name="radius">Circle radius.</param>
        /// <param name="direction">Unit sweep direction.</param>
        /// <param name="distance">Sweep length.</param>
        /// <param name="hit">The nearest blocking wall, when the method returns true.</param>
        /// <param name="strict">Also report walls the sweep only grazes.</param>
        /// <returns>True if a wall blocks the sweep.</returns>
        bool CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, out WallHit hit, bool strict = false);
    }
}
