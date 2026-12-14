using System.Collections.Generic;
using Game.Core.Events;
using Game.Core.Timing;
using Game.Gameplay.Flow;
using Game.Gameplay.Scoring;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class GameFlowTests
    {
        // Stands in for Time.timeScale, which tests must not change.
        private sealed class FakeTimeScale : ITimeScale
        {
            public float Value { get; set; } = 0.5f; // neither 0 nor 1, so every write is visible
        }

        private EnemyKilledEventChannelSO _killed;
        private ScoreModel _score;
        private FakeTimeScale _time;
        private GameFlow _flow;
        private List<RunSummary> _runsEnded;

        [SetUp]
        public void SetUp()
        {
            _killed = ScriptableObject.CreateInstance<EnemyKilledEventChannelSO>();
            _score = new ScoreModel(_killed);
            _time = new FakeTimeScale();
            _flow = new GameFlow(_score, _time);
            _runsEnded = new List<RunSummary>();
            _flow.RunEnded += s => _runsEnded.Add(s);
        }

        [TearDown]
        public void TearDown()
        {
            _score.Dispose();
            Object.DestroyImmediate(_killed);
        }

        private void Kill(int scoreValue)
        {
            _killed.Raise(new EnemyKilledInfo(Vector2.zero, scoreValue));
        }

        [Test]
        public void BeforeStart_NoState()
        {
            Assert.IsNull(_flow.CurrentState);
            Assert.IsFalse(_flow.IsPlaying);
            Assert.IsFalse(_flow.IsGameOver);
        }

        [Test]
        public void StartRun_EntersPlaying_AtNormalSpeed()
        {
            _flow.StartRun();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void Playing_CountsKills_AndTicksClock()
        {
            _flow.StartRun();

            Kill(10);
            _flow.Tick(1.5f);
            _flow.Tick(0.5f);

            Assert.AreEqual(10, _score.Score);
            Assert.AreEqual(2f, _flow.ElapsedSeconds, 1e-5f);
        }

        [Test]
        public void PlayerDied_WhilePlaying_GoesToGameOver_FreezesTime_AndPublishesSummary()
        {
            _flow.StartRun();
            Kill(10);
            Kill(15);
            _flow.Tick(42f);

            _flow.HandlePlayerDied();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.AreEqual(25, _runsEnded[0].Score);
            Assert.AreEqual(2, _runsEnded[0].Kills);
            Assert.AreEqual(42f, _runsEnded[0].DurationSeconds, 1e-5f);
        }

        [Test]
        public void PlayerDied_Twice_EndsRunOnce()
        {
            _flow.StartRun();

            _flow.HandlePlayerDied();
            _flow.HandlePlayerDied();

            Assert.AreEqual(1, _runsEnded.Count);
        }

        [Test]
        public void PlayerDied_BeforeStart_IsIgnored()
        {
            _flow.HandlePlayerDied();

            Assert.IsNull(_flow.CurrentState);
            Assert.IsEmpty(_runsEnded);
        }

        [Test]
        public void GameOver_StopsScoringAndClock()
        {
            _flow.StartRun();
            _flow.Tick(3f);
            _flow.HandlePlayerDied();

            Kill(100);
            _flow.Tick(10f);

            Assert.AreEqual(0, _score.Score);
            Assert.AreEqual(3f, _flow.ElapsedSeconds, 1e-5f);
        }

        [Test]
        public void Shutdown_FromGameOver_RestoresNormalSpeed()
        {
            _flow.StartRun();
            _flow.HandlePlayerDied();

            _flow.Shutdown();

            Assert.IsNull(_flow.CurrentState);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void StartRun_AfterGameOver_ResetsScoreAndClock_AndUnfreezes()
        {
            _flow.StartRun();
            Kill(10);
            _flow.Tick(5f);
            _flow.HandlePlayerDied();

            _flow.StartRun();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
            Assert.AreEqual(0, _score.Score);
            Assert.AreEqual(0, _score.Kills);
            Assert.AreEqual(0f, _flow.ElapsedSeconds);
        }

        [Test]
        public void AllWavesCleared_WhilePlaying_EndsRunAsWin_FreezesTime()
        {
            _flow.StartRun();
            Kill(10);
            _flow.Tick(30f);

            _flow.HandleAllWavesCleared();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.IsTrue(_flow.IsWon);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsTrue(_runsEnded[0].Won);
            Assert.AreEqual(10, _runsEnded[0].Score);
            Assert.AreEqual(30f, _runsEnded[0].DurationSeconds, 1e-5f);
        }

        [Test]
        public void PlayerDied_EndsRunAsLoss()
        {
            _flow.StartRun();

            _flow.HandlePlayerDied();

            Assert.IsFalse(_flow.IsWon);
            Assert.IsFalse(_runsEnded[0].Won);
        }

        [Test]
        public void AllWavesCleared_AfterDeath_IsIgnored()
        {
            _flow.StartRun();
            _flow.HandlePlayerDied();

            _flow.HandleAllWavesCleared();

            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsFalse(_flow.IsWon);
        }

        [Test]
        public void PlayerDied_AfterWin_IsIgnored()
        {
            _flow.StartRun();
            _flow.HandleAllWavesCleared();

            _flow.HandlePlayerDied();

            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsTrue(_flow.IsWon);
        }

        [Test]
        public void AllWavesCleared_BeforeStart_IsIgnored()
        {
            _flow.HandleAllWavesCleared();

            Assert.IsNull(_flow.CurrentState);
            Assert.IsFalse(_flow.IsWon);
            Assert.IsEmpty(_runsEnded);
        }

        [Test]
        public void StartRun_AfterWin_ResetsWon()
        {
            _flow.StartRun();
            _flow.HandleAllWavesCleared();

            _flow.StartRun();
            _flow.HandlePlayerDied();

            Assert.IsFalse(_flow.IsWon);
            Assert.IsFalse(_runsEnded[1].Won);
        }

        [Test]
        public void StartRun_RaisesScoreChangedWithZero()
        {
            int score = -1;
            _score.Changed += (s, _) => score = s;

            _flow.StartRun();

            Assert.AreEqual(0, score);
        }
    }
}
