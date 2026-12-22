using Game.Core.Events;
using Game.Core.Timing;
using Game.Gameplay.Flow;
using Game.Gameplay.Scoring;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class RunOutcomeLatchTests
    {
        private const float Frame = 0.02f;

        private sealed class FakeTimeScale : ITimeScale
        {
            public float Value { get; set; } = 1f;
        }

        private RunOutcomeLatch _latch;

        [SetUp]
        public void SetUp()
        {
            _latch = new RunOutcomeLatch();
        }

        [Test]
        public void NothingReported_IsUndecided()
        {
            Assert.AreEqual(RunOutcome.None, _latch.Resolve(Frame));
        }

        [Test]
        public void Death_LosesOnce()
        {
            _latch.ReportDeath();

            Assert.AreEqual(RunOutcome.Lost, _latch.Resolve(Frame));
            Assert.AreEqual(RunOutcome.None, _latch.Resolve(Frame));
        }

        [Test]
        public void Win_WinsOnce()
        {
            _latch.ReportWin();

            Assert.AreEqual(RunOutcome.Won, _latch.Resolve(Frame));
            Assert.AreEqual(RunOutcome.None, _latch.Resolve(Frame));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void DeathAndWinInOneFrame_IsAWin_InEitherOrder(bool deathFirst)
        {
            if (deathFirst)
            {
                _latch.ReportDeath();
            }

            _latch.ReportWin();
            if (!deathFirst)
            {
                _latch.ReportDeath();
            }

            Assert.AreEqual(RunOutcome.Won, _latch.Resolve(Frame));
        }

        [Test]
        public void WinAfterALostFrame_StaysLost()
        {
            _latch.ReportDeath();
            _latch.Resolve(Frame);

            _latch.ReportWin();

            Assert.AreEqual(RunOutcome.None, _latch.Resolve(Frame));
        }

        [Test]
        public void BossWin_WaitsForTheDeathMoment_AlsoWhenTheWaveIsReportedCleared()
        {
            _latch.ReportWin(1f);
            _latch.ReportWin(); // the cleared wave, in the same frame

            Assert.AreEqual(RunOutcome.None, _latch.Resolve(0.5f)); // the frame of the kill doesn't count
            Assert.AreEqual(RunOutcome.None, _latch.Resolve(0.5f));
            Assert.AreEqual(RunOutcome.Won, _latch.Resolve(0.6f));
        }

        [Test]
        public void BossWin_IgnoresADeathDuringTheDeathMoment()
        {
            _latch.ReportWin(1f);
            _latch.Resolve(Frame);

            _latch.ReportDeath();

            Assert.AreEqual(RunOutcome.None, _latch.Resolve(0.5f));
            Assert.AreEqual(RunOutcome.Won, _latch.Resolve(0.6f));
        }

        [Test]
        public void BossWin_WaitsWhilePaused()
        {
            _latch.ReportWin(1f);
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(RunOutcome.None, _latch.Resolve(0f));
            }

            Assert.AreEqual(RunOutcome.Won, _latch.Resolve(1f));
        }

        [Test]
        public void TieAppliedToGameFlow_EndsTheRunOnce_AsAWin()
        {
            var killed = ScriptableObject.CreateInstance<EnemyKilledEventChannelSO>();
            var score = new ScoreModel(killed);
            var flow = new GameFlow(score, new FakeTimeScale());
            int ended = 0;
            bool won = false;
            flow.RunEnded += summary =>
            {
                ended++;
                won = summary.Won;
            };
            flow.StartRun();

            _latch.ReportDeath();
            _latch.ReportWin(0.1f);
            for (int i = 0; i < 20; i++)
            {
                RunOutcome outcome = _latch.Resolve(Frame);
                if (outcome == RunOutcome.Won)
                {
                    flow.HandleAllWavesCleared();
                }
                else if (outcome == RunOutcome.Lost)
                {
                    flow.HandlePlayerDied();
                }
            }

            score.Dispose();
            Object.DestroyImmediate(killed);
            Assert.AreEqual(1, ended);
            Assert.IsTrue(won);
        }
    }
}
