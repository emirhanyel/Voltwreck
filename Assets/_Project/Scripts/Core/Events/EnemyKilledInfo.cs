using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="EnemyKilledEventChannelSO"/>: what listeners (score, VFX, wave tracking)
    /// need to know about a kill, without referencing gameplay types.
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct EnemyKilledInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="position">World position where the enemy died.</param>
        /// <param name="scoreValue">Score awarded for the kill.</param>
        public EnemyKilledInfo(Vector2 position, int scoreValue)
        {
            Position = position;
            ScoreValue = scoreValue;
        }

        /// <summary>World position where the enemy died.</summary>
        public Vector2 Position { get; }

        /// <summary>Score awarded for the kill.</summary>
        public int ScoreValue { get; }
    }
}
