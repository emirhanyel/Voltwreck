using System;
using System.Collections.Generic;
using System.Globalization;

namespace Game.Diagnostics
{
    /// <summary>Writes a run as text: one short line per row, because logcat cuts off long messages.</summary>
    public static class PerformanceReport
    {
        /// <summary>Starts every line, to filter the log by.</summary>
        public const string Tag = "VoltwreckPerf";

        private const string RowFormat = "{0,-5}{1,8}{2,8}{3,9}{4,12}{5,16}{6,9}{7,7}";
        private const double BytesPerMegabyte = 1024.0 * 1024.0;
        private const double MillisecondsPerSecond = 1000.0;

        /// <summary>Builds the lines. The same on every device, whatever its language.</summary>
        /// <param name="log">The recorded run.</param>
        /// <param name="conditions">What it was measured on.</param>
        /// <param name="missedLimitSeconds">A frame that takes longer than this has missed its target.</param>
        public static IReadOnlyList<string> Build(FrameLog log, RunConditions conditions, float missedLimitSeconds)
        {
            var lines = new List<string>
            {
                Line("{0} | {1} | {2} | {3} | {4:0.#} Hz | {5}", conditions.Version,
                    conditions.IsDevelopmentBuild ? "DEVELOPMENT BUILD, too slow to compare" : "release",
                    conditions.Backend, conditions.Device, conditions.RefreshRate, conditions.Won ? "WON" : "LOST"),
                Line(RowFormat, "wave", "frames", "avg", "1% low", "longest", "missed", "enemies", "shots"),
            };

            for (int i = 0; i < log.WaveCount; i++)
            {
                WaveFrames wave = log.GetWave(i);
                lines.Add(Row(wave.Number.ToString(CultureInfo.InvariantCulture), log, wave, missedLimitSeconds));
            }

            lines.Add(Row("run", log, log.GetRun(), missedLimitSeconds));
            lines.Add(Line("memory peak {0}, managed {1}, GC {2}", Megabytes(conditions.PeakMemory),
                Megabytes(conditions.PeakManagedMemory), conditions.Collections));
            lines.Add(Line("missed = longer than {0:0.0} ms. Not measured, needs a development build: "
                + "allocations per frame, graphics memory", missedLimitSeconds * MillisecondsPerSecond));
            if (log.IsTruncated)
            {
                lines.Add(Line("WARNING: the run was too long, its end is missing"));
            }

            return lines;
        }

        private static string Row(string name, FrameLog log, WaveFrames part, float missedLimitSeconds)
        {
            FrameStats stats = log.Calculate(part, missedLimitSeconds);
            return Line(RowFormat, name, stats.Frames, Number(stats.AverageFps), Number(stats.OnePercentLowFps),
                Number(stats.LongestSeconds * MillisecondsPerSecond) + " ms",
                stats.Missed.ToString(CultureInfo.InvariantCulture) + " (" + Number(stats.MissedPercent) + "%)",
                part.PeakEnemies, part.PeakProjectiles);
        }

        private static string Number(double value)
        {
            return value.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private static string Megabytes(long bytes)
        {
            return bytes > 0 ? (bytes / BytesPerMegabyte).ToString("0", CultureInfo.InvariantCulture) + " MB" : "n/a";
        }

        private static string Line(string format, params object[] values)
        {
            return Tag + " | " + string.Format(CultureInfo.InvariantCulture, format, values);
        }
    }
}
