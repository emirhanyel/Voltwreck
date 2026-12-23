using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Pure angle math for a sprite that spins at a constant speed.</summary>
    public static class SpinMath
    {
        private const float FullTurnDegrees = 360f;

        /// <summary>The next angle, wrapped to 0..360 so it can't grow and lose precision.</summary>
        public static float Advance(float angle, float degreesPerSecond, float deltaTime)
        {
            return Mathf.Repeat(angle + degreesPerSecond * deltaTime, FullTurnDegrees);
        }
    }
}
