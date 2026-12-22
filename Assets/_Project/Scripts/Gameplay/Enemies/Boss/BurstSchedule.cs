using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Pure timing for a number of bursts spread evenly over a duration. The first comes at once.</summary>
    public static class BurstSchedule
    {
        /// <summary>How many of the bursts should have happened by <paramref name="elapsed"/> seconds.</summary>
        public static int DueCount(float elapsed, float duration, int count)
        {
            if (count <= 0 || duration <= 0f)
            {
                return Mathf.Max(0, count);
            }

            return Mathf.Clamp(Mathf.FloorToInt(elapsed * count / duration) + 1, 0, count);
        }
    }
}
