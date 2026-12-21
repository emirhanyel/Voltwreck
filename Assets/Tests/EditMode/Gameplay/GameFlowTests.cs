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

        // ---- Pause / resume ----

        private List<PauseReason> RecordPauseChanges()
        {
            var changes = new List<PauseReason>();
            _flow.PauseChanged += r => changes.Add(r);
            return changes;
        }

        [Test]
        public void Pause_WhilePlaying_FreezesTime_AndRaisesReasonOnce()
        {
            _flow.StartRun();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.FocusLost);

            Assert.IsTrue(_flow.IsPaused);
            Assert.IsFalse(_flow.IsPlaying);
            Assert.AreEqual(PauseReason.FocusLost, _flow.PauseReason);
            Assert.AreEqual(0f, _time.Value);
            CollectionAssert.AreEqual(new[] { PauseReason.FocusLost }, changes);
        }

        [Test]
        public void Resume_ReturnsToPlaying_KeepsRun_AndRaisesNone()
        {
            _flow.StartRun();
            Kill(10);
            _flow.Tick(4f);
            _flow.Pause(PauseReason.FocusLost);
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Resume();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
            Assert.AreEqual(1f, _time.Value);
            Assert.AreEqual(10, _score.Score);
            Assert.AreEqual(1, _score.Kills);
            Assert.AreEqual(4f, _flow.ElapsedSeconds, 1e-5f);
            CollectionAssert.AreEqual(new[] { PauseReason.None }, changes);
        }

        [Test]
        public void Resume_ThenScoringAndClockContinue()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);
            _flow.Resume();

            Kill(5);
            _flow.Tick(2f);

            Assert.AreEqual(5, _score.Score);
            Assert.AreEqual(2f, _flow.ElapsedSeconds, 1e-5f);
        }

        [Test]
        public void FocusLostTwice_PausesOnce()
        {
            _flow.StartRun();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.FocusLost);
            _flow.Pause(PauseReason.FocusLost);

            Assert.IsTrue(_flow.IsPaused);
            Assert.AreEqual(1, changes.Count);
        }

        [Test]
        public void Pause_InMenu_IsIgnored()
        {
            _flow.StartRun(openMenu: true);
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.FocusLost);
            _flow.Pause(PauseReason.UserRequested);
            _flow.Resume();

            Assert.IsTrue(_flow.IsInMenu);
            Assert.AreEqual(0f, _time.Value);
            Assert.IsEmpty(changes);
        }

        // ---- Player request (Android back) ----

        [Test]
        public void UserRequestedPause_WhilePlaying_Pauses_AndCanResume()
        {
            _flow.StartRun();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.UserRequested);
            Assert.IsTrue(_flow.IsPaused);
            Assert.AreEqual(0f, _time.Value);

            _flow.Resume();
            Assert.IsTrue(_flow.IsPlaying);
            CollectionAssert.AreEqual(new[] { PauseReason.UserRequested, PauseReason.None }, changes);
        }

        [Test]
        public void UserRequestedPause_WhilePaused_KeepsFirstReason()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.UserRequested);

            Assert.IsTrue(_flow.IsPaused);
            Assert.AreEqual(PauseReason.FocusLost, _flow.PauseReason);
            Assert.IsEmpty(changes);
        }

        [Test]
        public void UserRequestedPause_InGameOver_IsIgnored()
        {
            _flow.StartRun();
            _flow.HandlePlayerDied();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.UserRequested);

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(0f, _time.Value);
            Assert.IsEmpty(changes);
        }

        [Test]
        public void Pause_WithReasonNone_IsIgnored()
        {
            _flow.StartRun();

            _flow.Pause(PauseReason.None);

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void Resume_WhilePlaying_DoesNothing()
        {
            _flow.StartRun();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Resume();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.IsEmpty(changes);
        }

        [Test]
        public void PauseAndResume_BeforeStart_AreIgnored()
        {
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.FocusLost);
            _flow.Resume();

            Assert.IsNull(_flow.CurrentState);
            Assert.AreEqual(0.5f, _time.Value); // untouched
            Assert.IsEmpty(changes);
        }

        [Test]
        public void Pause_InGameOver_IsIgnored_StaysFrozen()
        {
            _flow.StartRun();
            _flow.HandlePlayerDied();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Pause(PauseReason.FocusLost);

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsEmpty(changes);
        }

        [Test]
        public void Resume_InGameOver_IsIgnored_StaysFrozen()
        {
            _flow.StartRun();
            _flow.HandlePlayerDied();
            List<PauseReason> changes = RecordPauseChanges();

            _flow.Resume();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsEmpty(changes);
        }

        [Test]
        public void StartRun_InMenu_IsFrozen_ThenPlayStartsPlaying()
        {
            List<PauseReason> changes = RecordPauseChanges();

            _flow.StartRun(openMenu: true);
            _flow.Tick(5f);
            Kill(100);

            Assert.IsTrue(_flow.IsInMenu);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(0f, _flow.ElapsedSeconds);
            Assert.AreEqual(0, _score.Score);

            _flow.Play();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
            Assert.IsEmpty(changes); // the menu is not a pause
        }

        [Test]
        public void PlayerDiedOrWon_InMenu_AreIgnored()
        {
            _flow.StartRun(openMenu: true);

            _flow.HandlePlayerDied();
            _flow.HandleAllWavesCleared();

            Assert.IsTrue(_flow.IsInMenu);
            Assert.IsEmpty(_runsEnded);
        }

        [Test]
        public void Play_OutsideMenu_IsIgnored()
        {
            _flow.Play();
            Assert.IsNull(_flow.CurrentState);

            _flow.StartRun();
            _flow.Pause(PauseReason.UserRequested);
            _flow.Play();
            Assert.IsTrue(_flow.IsPaused);

            _flow.HandlePlayerDied();
            _flow.Play();
            Assert.IsTrue(_flow.IsGameOver);
        }

        [Test]
        public void Shutdown_FromMenu_RestoresNormalSpeed()
        {
            _flow.StartRun(openMenu: true);

            _flow.Shutdown();

            Assert.IsNull(_flow.CurrentState);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void PhaseChanged_ReportsEveryStateInOrder()
        {
            var phases = new List<GamePhase>();
            _flow.PhaseChanged += phases.Add;
            Assert.AreEqual(GamePhase.None, _flow.Phase);

            _flow.StartRun(openMenu: true);
            _flow.Play();
            _flow.Pause(PauseReason.UserRequested);
            _flow.Resume();
            _flow.HandlePlayerDied();
            Assert.AreEqual(GamePhase.GameOver, _flow.Phase);
            _flow.Shutdown();

            CollectionAssert.AreEqual(new[]
            {
                GamePhase.Menu, GamePhase.Playing, GamePhase.Paused, GamePhase.Playing, GamePhase.GameOver, GamePhase.None,
            }, phases);
        }

        [Test]
        public void Summary_HasLatestWaveAndHealth_AlsoHealthReportedBeforeTheRun()
        {
            _flow.SetHealth(new HealthInfo(100f, 120f)); // the player reports its HP in Start, maybe before the flow
            _flow.StartRun();
            _flow.SetWave(new WaveInfo(1, 5));
            _flow.SetWave(new WaveInfo(3, 5));

            _flow.HandleAllWavesCleared();

            Assert.AreEqual(3, _runsEnded[0].Wave.Number);
            Assert.AreEqual(5, _runsEnded[0].Wave.Total);
            Assert.AreEqual(100f, _runsEnded[0].Health.Current);
            Assert.AreEqual(120f, _runsEnded[0].Health.Max);
        }

        [Test]
        public void Paused_DoesNotTickClock_OrCountKills()
        {
            _flow.StartRun();
            _flow.Tick(1f);
            _flow.Pause(PauseReason.FocusLost);

            _flow.Tick(5f);
            Kill(100);

            Assert.AreEqual(1f, _flow.ElapsedSeconds, 1e-5f);
            Assert.AreEqual(0, _score.Score);
        }

        [Test]
        public void PlayerDied_WhilePaused_EndsRunAsLoss_AndClearsPause()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);
            List<PauseReason> changes = RecordPauseChanges();

            _flow.HandlePlayerDied();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(0f, _time.Value);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.IsFalse(_runsEnded[0].Won);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
            CollectionAssert.AreEqual(new[] { PauseReason.None }, changes);
        }

        [Test]
        public void AllWavesCleared_WhilePaused_EndsRunAsWin()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);

            _flow.HandleAllWavesCleared();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.IsTrue(_runsEnded[0].Won);
        }

        [Test]
        public void Shutdown_WhilePaused_RestoresNormalSpeed_AndClearsPause()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);

            _flow.Shutdown();

            Assert.IsNull(_flow.CurrentState);
            Assert.AreEqual(1f, _time.Value);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
        }

        [Test]
        public void StartRun_WhilePaused_ResetsRun_AndStartsPlaying()
        {
            _flow.StartRun();
            Kill(10);
            _flow.Pause(PauseReason.FocusLost);

            _flow.StartRun();

            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
            Assert.AreEqual(0, _score.Score);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
        }

        private const float StopSeconds = 0.04f;
        private const float StopScale = 0.05f;

        private void StartRunWithHitStop()
        {
            _flow.StartRun();
            _flow.RequestHitStop(StopSeconds, StopScale);
        }

        [Test]
        public void HitStop_SlowsTime_ThenRestoresNormalSpeed()
        {
            StartRunWithHitStop();
            Assert.AreEqual(StopScale, _time.Value);

            _flow.TickHitStop(0.03f);
            Assert.AreEqual(StopScale, _time.Value);

            _flow.TickHitStop(0.02f);
            Assert.AreEqual(1f, _time.Value);
            Assert.IsTrue(_flow.IsPlaying);
        }

        [Test]
        public void HitStop_RequestedAgain_DoesNotAddUp()
        {
            StartRunWithHitStop();
            _flow.RequestHitStop(StopSeconds, StopScale);
            _flow.RequestHitStop(0.01f, StopScale);

            _flow.TickHitStop(0.03f);
            Assert.AreEqual(StopScale, _time.Value, "a shorter request must not cut the stop short");

            _flow.TickHitStop(0.011f);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void HitStop_WithZeroDuration_DoesNothing()
        {
            _flow.StartRun();
            _flow.RequestHitStop(0f, StopScale);
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void Pause_DuringHitStop_StaysFrozen_AndResumesAtNormalSpeed()
        {
            StartRunWithHitStop();
            _flow.Pause(PauseReason.FocusLost);
            Assert.AreEqual(0f, _time.Value);

            _flow.TickHitStop(1f);
            Assert.AreEqual(0f, _time.Value);

            _flow.Resume();
            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void PlayerDied_DuringHitStop_StaysFrozen()
        {
            StartRunWithHitStop();
            _flow.HandlePlayerDied();
            _flow.TickHitStop(1f);
            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void AllWavesCleared_DuringHitStop_StaysFrozen()
        {
            StartRunWithHitStop();
            _flow.HandleAllWavesCleared();
            _flow.TickHitStop(1f);
            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void HitStop_WhilePausedOrGameOver_IsIgnored()
        {
            _flow.StartRun(true);
            _flow.RequestHitStop(StopSeconds, StopScale);
            Assert.AreEqual(0f, _time.Value);

            _flow.HandlePlayerDied();
            _flow.RequestHitStop(StopSeconds, StopScale);
            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void HitStop_BeforeStart_IsIgnored()
        {
            float before = _time.Value;
            _flow.RequestHitStop(StopSeconds, StopScale);
            _flow.TickHitStop(1f);
            Assert.AreEqual(before, _time.Value);
        }

        [Test]
        public void Shutdown_DuringHitStop_RestoresNormalSpeed()
        {
            StartRunWithHitStop();
            _flow.Shutdown();
            Assert.AreEqual(1f, _time.Value);
        }
    }
}
