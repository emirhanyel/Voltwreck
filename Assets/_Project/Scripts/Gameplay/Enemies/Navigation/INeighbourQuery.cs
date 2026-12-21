using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>Finds other enemies close to a point, for separation.</summary>
    public interface INeighbourQuery
    {
        /// <summary>
        /// Fills <paramref name="positions"/> and <paramref name="radii"/> with the enemies (not the caller
        /// itself) whose body overlaps the circle around <paramref name="position"/>.
        /// </summary>
        /// <returns>How many entries were written; at most the array length.</returns>
        int FindNeighbours(Vector2 position, float radius, Vector2[] positions, float[] radii);
    }
}
