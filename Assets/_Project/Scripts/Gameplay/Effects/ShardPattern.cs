using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>Pure math for a burst: directions spread evenly over a full circle.</summary>
    public static class ShardPattern
    {
        private const float FullTurnDegrees = 360f;

        /// <summary>Unit direction of one piece.</summary>
        /// <param name="index">0-based index of the piece.</param>
        /// <param name="count">Pieces in the burst.</param>
        /// <param name="startAngle">Direction of the first piece in degrees; random, so bursts differ.</param>
        public static Vector2 Direction(int index, int count, float startAngle)
        {
            float radians = (startAngle + FullTurnDegrees * index / Mathf.Max(1, count)) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }
    }
}
