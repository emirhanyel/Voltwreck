using System;
using Game.Core.Events;
using Game.Diagnostics;
using NUnit.Framework;

namespace Game.Tests.EditMode.Diagnostics
{
    public class FrameLogTests
    {
        private const float Limit = 0.025f;

        [Test]
        public void Stats_AverageIsFramesPerTotalTime()
        {
            // The average of 100 and 25 FPS would be 62.5.
            FrameStats stats = FrameStats.Calculate(new[] { 0.01f, 0.04f }, Limit);

            Assert.AreEqual(40.0, stats.AverageFps, 0.001);
            Assert.AreEqual(0.04, stats.LongestSeconds, 0.0001);
        }

        [TestCase(1, 1)]
        [TestCase(99, 1)]
        [TestCase(100, 1)]
        [TestCase(101, 2)]
        [TestCase(1000, 10)]
        public void Stats_OnePercentLow_UsesTheSlowestFramesRoundedUp(int frames, int slowFrames)
        {
            // Exactly that many frames are slow. Taking one more or one less would change the result.
            float[] seconds = new float[frames];
            Array.Fill(seconds, 0.01f);
            for (int i = 0; i < slowFrames; i++)
            {
                seconds[i * 2] = 0.05f;
            }

            FrameStats stats = FrameStats.Calculate(seconds, Limit);

            Assert.AreEqual(20.0, stats.OnePercentLowFps, 0.001);
        }

        [Test]
        public void Stats_Missed_CountsOnlyFramesAboveTheLimit()
        {
            FrameStats stats = FrameStats.Calculate(new[] { 0.0167f, 0.0175f, Limit, 0.0334f }, Limit);

            Assert.AreEqual(1, stats.Missed);
            Assert.AreEqual(25.0, stats.MissedPercent, 0.001);
        }

        [Test]
        public void Stats_WithoutFrames_AreZero()
        {
            FrameStats stats = FrameStats.Calculate(ReadOnlySpan<float>.Empty, Limit);

            Assert.AreEqual(0, stats.Frames);
            Assert.AreEqual(0.0, stats.AverageFps);
            Assert.AreEqual(0.0, stats.OnePercentLowFps);
            Assert.AreEqual(0.0, stats.MissedPercent);
        }

        [Test]
        public void Stats_DoNotReorderTheFrames()
        {
            var seconds = new[] { 0.03f, 0.01f, 0.02f };
            FrameStats.Calculate(seconds, Limit);
            Assert.AreEqual(new[] { 0.03f, 0.01f, 0.02f }, seconds);
        }

        [Test]
        public void Log_KeepsWavesApart_AndTheRunTogether()
        {
            var log = new FrameLog(10, 5);
            log.Add(1f, 9, 9); // before the first wave: ignored
            log.BeginWave(1);
            log.Add(0.01f, 3, 1);
            log.Add(0.01f, 2, 8);
            log.BeginWave(2);
            log.Add(0.04f, 5, 0);

            Assert.AreEqual(2, log.WaveCount);
            Assert.AreEqual(3, log.FrameCount);
            Assert.AreEqual(100.0, log.Calculate(log.GetWave(0), Limit).AverageFps, 0.01);
            Assert.AreEqual(25.0, log.Calculate(log.GetWave(1), Limit).AverageFps, 0.01);
            Assert.AreEqual(50.0, log.Calculate(log.GetRun(), Limit).AverageFps, 0.01);

            Assert.AreEqual(3, log.GetWave(0).PeakEnemies);
            Assert.AreEqual(8, log.GetWave(0).PeakProjectiles);
            Assert.AreEqual(5, log.GetRun().PeakEnemies);
            Assert.AreEqual(8, log.GetRun().PeakProjectiles);
        }

        [Test]
        public void Log_WhenFull_KeepsWhatItHasAndSaysSo()
        {
            var log = new FrameLog(2, 5);
            log.BeginWave(1);
            log.Add(0.01f, 1, 1);
            log.Add(0.01f, 1, 1);
            Assert.IsFalse(log.IsTruncated);

            log.Add(0.5f, 7, 7);
            log.BeginWave(2);

            Assert.IsTrue(log.IsTruncated);
            Assert.AreEqual(2, log.FrameCount);
            Assert.AreEqual(1, log.WaveCount);
            Assert.AreEqual(1, log.GetRun().PeakEnemies);
        }

        [Test]
        public void Log_TooManyWaves_AreNotMixedIntoTheLastOne()
        {
            var log = new FrameLog(5, 1);
            log.BeginWave(1);
            log.BeginWave(2);
            log.Add(0.01f, 1, 1);

            Assert.IsTrue(log.IsTruncated);
            Assert.AreEqual(0, log.GetWave(0).Count);
        }

        [Test]
        public void Gate_CountsOnlyFramesThatWerePlayingFromStartToEnd()
        {
            var gate = new PlayFrameGate();
            Assert.IsFalse(gate.AcceptLastFrame(), "loading");

            gate.SetPhase(GamePhase.Playing);
            Assert.IsFalse(gate.AcceptLastFrame(), "the frame of the switch");
            Assert.IsTrue(gate.AcceptLastFrame());
            Assert.IsTrue(gate.AcceptLastFrame());
        }

        [TestCase(GamePhase.Menu)]
        [TestCase(GamePhase.Paused)]
        [TestCase(GamePhase.UpgradeSelect)]
        [TestCase(GamePhase.GameOver)]
        [TestCase(GamePhase.None)]
        public void Gate_LeavesOutEveryOtherPhase_AndTheFrameAfterIt(GamePhase phase)
        {
            var gate = new PlayFrameGate();
            gate.SetPhase(GamePhase.Playing);
            gate.AcceptLastFrame();

            gate.SetPhase(phase);
            Assert.IsFalse(gate.AcceptLastFrame());
            Assert.IsFalse(gate.AcceptLastFrame());

            gate.SetPhase(GamePhase.Playing);
            Assert.IsFalse(gate.AcceptLastFrame());
            Assert.IsTrue(gate.AcceptLastFrame());
        }

        [Test]
        public void Gate_PausedAndResumedInOneFrame_LeavesThatFrameOut()
        {
            var gate = new PlayFrameGate();
            gate.SetPhase(GamePhase.Playing);
            gate.AcceptLastFrame();

            gate.SetPhase(GamePhase.Paused);
            gate.SetPhase(GamePhase.Playing);

            Assert.IsFalse(gate.AcceptLastFrame());
            Assert.IsTrue(gate.AcceptLastFrame());
        }
    }
}
