using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>Pure rules of the segmented HP bar.</summary>
    public static class HealthSegments
    {
        private const float WarningLimit = 0.5f;
        private const float CriticalLimit = 0.25f;

        // Absorbs float error, so exactly 70% of 10 segments is 7 and not 8.
        private const float Tolerance = 1e-4f;

        /// <summary>
        /// How many segments are lit. Rounds up, so any HP left shows at least one segment and only 0 HP
        /// shows none.
        /// </summary>
        /// <param name="normalized">HP ratio, 0..1.</param>
        /// <param name="segmentCount">Segments in the bar.</param>
        public static int FilledCount(float normalized, int segmentCount)
        {
            if (!(normalized > 0f) || segmentCount <= 0)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.CeilToInt(normalized * segmentCount - Tolerance), 1, segmentCount);
        }

        /// <summary>Color group for an HP ratio. Exactly 50% is already a warning, exactly 25% critical.</summary>
        public static HealthTone Tone(float normalized)
        {
            if (normalized > WarningLimit)
            {
                return HealthTone.Healthy;
            }

            return normalized > CriticalLimit ? HealthTone.Warning : HealthTone.Critical;
        }
    }
}
