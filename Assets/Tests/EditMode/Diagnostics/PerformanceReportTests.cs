using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Game.Diagnostics;
using NUnit.Framework;

namespace Game.Tests.EditMode.Diagnostics
{
    public class PerformanceReportTests
    {
        private const float Limit = 0.025f;
        private const long Megabyte = 1024 * 1024;

        private CultureInfo _culture;

        // Turkish writes 59,9 instead of 59.9.
        [SetUp]
        public void SetUp()
        {
            _culture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = _culture;
        }

        [Test]
        public void Report_HasOneTaggedLinePerRow()
        {
            IReadOnlyList<string> lines = PerformanceReport.Build(CreateLog(), new RunConditions
            {
                Version = "0.4.0-perf",
                Backend = "IL2CPP",
                Device = "phone",
                RefreshRate = 60.0,
                Won = true,
                PeakMemory = 310 * Megabyte,
                PeakManagedMemory = 9 * Megabyte,
                Collections = 3,
            }, Limit);

            Assert.AreEqual(7, lines.Count);
            foreach (string line in lines)
            {
                StringAssert.StartsWith("VoltwreckPerf | ", line);
                StringAssert.DoesNotContain("\n", line);
            }

            Assert.AreEqual("VoltwreckPerf | 0.4.0-perf | release | IL2CPP | phone | 60 Hz | WON", lines[0]);
            Assert.AreEqual("VoltwreckPerf | 1 1 80.0 80.0 12.5 ms 0 (0.0%) 4 2", Squeeze(lines[2]));
            Assert.AreEqual("VoltwreckPerf | 2 1 20.0 20.0 50.0 ms 1 (100.0%) 1 6", Squeeze(lines[3]));
            Assert.AreEqual("VoltwreckPerf | run 2 32.0 20.0 50.0 ms 1 (50.0%) 4 6", Squeeze(lines[4]));
            Assert.AreEqual("VoltwreckPerf | memory peak 310 MB, managed 9 MB, GC 3", lines[5]);
            StringAssert.Contains("longer than 25.0 ms", lines[6]);
        }

        [Test]
        public void Report_ColumnsLineUpWithTheHeader()
        {
            IReadOnlyList<string> lines = PerformanceReport.Build(CreateLog(), default, Limit);
            for (int i = 2; i <= 4; i++)
            {
                Assert.AreEqual(lines[1].Length, lines[i].Length, lines[i]);
            }
        }

        [Test]
        public void Report_SaysWhatIsMissing()
        {
            var log = new FrameLog(1, 1);
            log.BeginWave(1);
            log.Add(0.01f, 0, 0);
            log.Add(0.01f, 0, 0);

            string text = string.Join("\n",
                PerformanceReport.Build(log, new RunConditions { IsDevelopmentBuild = true }, Limit));

            StringAssert.Contains("memory peak n/a, managed n/a", text);
            StringAssert.Contains("DEVELOPMENT BUILD", text);
            StringAssert.Contains("LOST", text);
            StringAssert.Contains("WARNING", text);
        }

        private static FrameLog CreateLog()
        {
            var log = new FrameLog(10, 5);
            log.BeginWave(1);
            log.Add(0.0125f, 4, 2);
            log.BeginWave(2);
            log.Add(0.05f, 1, 6);
            return log;
        }

        private static string Squeeze(string line)
        {
            return System.Text.RegularExpressions.Regex.Replace(line, " +", " ");
        }
    }
}
