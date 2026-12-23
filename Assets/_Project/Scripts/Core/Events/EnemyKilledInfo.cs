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
            : this(position, scoreValue, Color.white)
        {
        }

        /// <summary>Creates the payload with the color of the enemy's pieces.</summary>
        /// <param name="position">World position where the enemy died.</param>
        /// <param name="scoreValue">Score awarded for the kill.</param>
        /// <param name="shardColor">Tint of the pieces that fly out of the explosion.</param>
        public EnemyKilledInfo(Vector2 position, int scoreValue, Color shardColor)
        {
            ShardColor = shardColor;
            Position = position;
            ScoreValue = scoreValue;
        }

        /// <summary>World position where the enemy died.</summary>
        public Vector2 Position { get; }

        /// <summary>Score awarded for the kill.</summary>
        public int ScoreValue { get; }

        /// <summary>Tint of the pieces that fly out of the explosion.</summary>
        public Color ShardColor { get; }
    }
}
