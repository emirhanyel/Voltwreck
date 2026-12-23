using UnityEngine;

namespace Game.UI.Common
{
    /// <summary>Easing curves for small UI animations. Input is the progress 0..1 and is clamped.</summary>
    public static class UiEase
    {
        // Overshoots by about 10%; the usual value for this curve.
        private const float BackStrength = 1.70158f;

        /// <summary>0 to 1, fast at first and slowing down at the end.</summary>
        public static float OutCubic(float progress)
        {
            float left = 1f - Mathf.Clamp01(progress);
            return 1f - left * left * left;
        }

        /// <summary>0 to 1, going slightly past 1 before it settles.</summary>
        public static float OutBack(float progress)
        {
            float left = Mathf.Clamp01(progress) - 1f;
            return 1f + (BackStrength + 1f) * left * left * left + BackStrength * left * left;
        }

        /// <summary>0 to 1 and back to 0, e.g. for a label that briefly grows.</summary>
        public static float Pulse(float progress)
        {
            float t = Mathf.Clamp01(progress);
            return 4f * t * (1f - t);
        }
    }
}
