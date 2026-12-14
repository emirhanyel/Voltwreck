namespace Game.UI.Common
{
    /// <summary>Formats durations for display.</summary>
    public static class TimeFormat
    {
        /// <summary>
        /// Formats seconds as "m:ss" (e.g. 75.9 -> "1:15"); minutes are not capped (3600 -> "60:00").
        /// Fractions are dropped; negative or NaN values show "0:00". Allocates a string: not for per-frame use.
        /// </summary>
        public static string MinutesSeconds(float seconds)
        {
            int total = seconds > 0f ? (int)seconds : 0;
            return string.Format("{0}:{1:00}", total / 60, total % 60);
        }
    }
}
