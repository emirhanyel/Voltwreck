using System;

namespace Game.Diagnostics
{
    /// <summary>The numbers of a series of frames.</summary>
    public readonly struct FrameStats
    {
        private const int FramesPerSlowFrame = 100; // 1% low

        private FrameStats(int frames, double averageFps, double onePercentLowFps, double longestSeconds, int missed)
        {
            Frames = frames;
            AverageFps = averageFps;
            OnePercentLowFps = onePercentLowFps;
            LongestSeconds = longestSeconds;
            Missed = missed;
        }

        /// <summary>How many frames there were.</summary>
        public int Frames { get; }

        /// <summary>Frames divided by total time. Not the average of FPS values, which would hide slow frames.</summary>
        public double AverageFps { get; }

        /// <summary>The average FPS of the slowest 1% of the frames, rounded up to at least one frame.</summary>
        public double OnePercentLowFps { get; }

        /// <summary>The longest frame in seconds.</summary>
        public double LongestSeconds { get; }

        /// <summary>Frames that took longer than the limit.</summary>
        public int Missed { get; }

        /// <summary>Missed frames in percent.</summary>
        public double MissedPercent => Frames > 0 ? 100.0 * Missed / Frames : 0.0;

        /// <summary>Calculates the numbers. The frames keep their order. All zero when there are none.</summary>
        /// <param name="seconds">The time of each frame.</param>
        /// <param name="missedLimitSeconds">A frame that takes longer than this has missed its target.</param>
        public static FrameStats Calculate(ReadOnlySpan<float> seconds, float missedLimitSeconds)
        {
            int count = seconds.Length;
            if (count == 0)
            {
                return default;
            }

            float[] sorted = seconds.ToArray();
            Array.Sort(sorted); // fastest first

            int slowCount = (count + FramesPerSlowFrame - 1) / FramesPerSlowFrame;
            double total = 0.0;
            double slowTotal = 0.0;
            int missed = 0;
            for (int i = 0; i < count; i++)
            {
                total += sorted[i];
                if (i >= count - slowCount)
                {
                    slowTotal += sorted[i];
                }

                if (sorted[i] > missedLimitSeconds)
                {
                    missed++;
                }
            }

            return new FrameStats(count, ToFps(count, total), ToFps(slowCount, slowTotal), sorted[count - 1], missed);
        }

        private static double ToFps(int frames, double seconds)
        {
            return seconds > 0.0 ? frames / seconds : 0.0;
        }
    }
}
