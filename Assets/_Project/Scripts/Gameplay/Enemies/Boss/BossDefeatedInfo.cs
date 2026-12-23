using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Payload of <see cref="BossDefeatedEventChannelSO"/>: how long the death moment lasts and what it shows.</summary>
    public readonly struct BossDefeatedInfo
    {
        public BossDefeatedInfo(Vector2 position, float radius, float seconds, int explosions, SpriteRenderer look,
            Color shardColor)
        {
            Position = position;
            Radius = radius;
            Seconds = seconds;
            Explosions = explosions;
            Look = look;
            ShardColor = shardColor;
        }

        /// <summary>Where the boss died.</summary>
        public Vector2 Position { get; }

        /// <summary>The boss's body radius.</summary>
        public float Radius { get; }

        /// <summary>Seconds between the kill and the victory panel.</summary>
        public float Seconds { get; }

        /// <summary>Explosions during that time.</summary>
        public int Explosions { get; }

        /// <summary>The boss's renderer, to copy its look. Read it only during the event: the boss then goes back to its pool.</summary>
        public SpriteRenderer Look { get; }

        /// <summary>Tint of the pieces that fly out of each explosion.</summary>
        public Color ShardColor { get; }
    }
}
