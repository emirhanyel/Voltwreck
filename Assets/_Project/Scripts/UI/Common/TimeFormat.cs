namespace Game.UI.Common
{
    /// <summary>Formats durations for display.</summary>
    public static class TimeFormat
    {
        private const int TenthsPerSecond = 10;
        private const int TenthsPerMinute = 60 * TenthsPerSecond;

        /// <summary>
        /// Formats tenths of a second as "m:ss.t" (e.g. 759 -> "1:15.9"); minutes are not capped (36000 -> "60:00.0").
        /// Negative values show "0:00.0". Allocates a string: not for per-frame use.
        /// </summary>
        public static string MinutesSecondsTenths(int tenths)
        {
            int total = tenths > 0 ? tenths : 0;
            int rest = total % TenthsPerMinute;
            return string.Format("{0}:{1:00}.{2}", total / TenthsPerMinute, rest / TenthsPerSecond, rest % TenthsPerSecond);
        }
    }
}
