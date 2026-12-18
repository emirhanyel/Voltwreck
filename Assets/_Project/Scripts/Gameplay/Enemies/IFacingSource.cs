using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Tells <see cref="EnemyFacing"/> where an enemy wants to look. Implemented by the enemy's motor,
    /// which knows what it is doing; how fast the sprite turns is up to EnemyFacing.
    /// </summary>
    public interface IFacingSource
    {
        /// <summary>World direction to face, of any length. Zero means "keep the current facing".</summary>
        Vector2 FacingDirection { get; }
    }
}
