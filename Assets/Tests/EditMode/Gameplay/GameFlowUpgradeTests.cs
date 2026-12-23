using System.Collections.Generic;
using Game.Core.Events;
using Game.Core.Timing;
using Game.Gameplay.Flow;
using Game.Gameplay.Scoring;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    /// <summary>The upgrade pick between waves, as a state of the game flow.</summary>
    public class GameFlowUpgradeTests
    {
        private sealed class FakeTimeScale : ITimeScale
        {
            public float Value { get; set; } = 0.5f;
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
            _flow.RunEnded += _runsEnded.Add;
        }

        [TearDown]
        public void TearDown()
        {
            _score.Dispose();
            Object.DestroyImmediate(_killed);
        }

        private static UpgradeInfo Upgrade(string id, int stacks = 1)
        {
            return new UpgradeInfo(id, id, string.Empty, null, Color.white, stacks, 3);
        }

        private void PickUpgrade(string id, int stacks = 1)
        {
            _flow.HandleUpgradesOffered();
            _flow.HandleUpgradePicked(Upgrade(id, stacks));
        }

        [Test]
        public void Offer_WhilePlaying_FreezesTheRun_AndThePickContinuesIt()
        {
            var phases = new List<GamePhase>();
            _flow.StartRun();
            _flow.Tick(2f);
            _flow.PhaseChanged += phases.Add;

            _flow.HandleUpgradesOffered();
            Assert.IsTrue(_flow.IsSelectingUpgrade);
            Assert.AreEqual(0f, _time.Value);
            _flow.Tick(5f);

            _flow.HandleUpgradePicked(Upgrade("a"));
            Assert.IsTrue(_flow.IsPlaying);
            Assert.AreEqual(1f, _time.Value);
            Assert.AreEqual(2f, _flow.ElapsedSeconds, 1e-5f);
            CollectionAssert.AreEqual(new[] { GamePhase.UpgradeSelect, GamePhase.Playing }, phases);
        }

        [Test]
        public void Offer_DuringHitStop_StaysFrozen()
        {
            _flow.StartRun();
            _flow.RequestHitStop(0.1f, 0.05f);

            _flow.HandleUpgradesOffered();
            _flow.TickHitStop(1f);

            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void PauseAndResume_DuringThePick_AreIgnored()
        {
            _flow.StartRun();
            _flow.HandleUpgradesOffered();

            _flow.Pause(PauseReason.FocusLost);
            _flow.Pause(PauseReason.UserRequested);
            _flow.Resume();

            Assert.IsTrue(_flow.IsSelectingUpgrade);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void Offer_WhilePaused_OpensOnResume_Once()
        {
            _flow.StartRun();
            _flow.Pause(PauseReason.FocusLost);

            _flow.HandleUpgradesOffered();
            Assert.IsTrue(_flow.IsPaused);

            _flow.Resume();
            Assert.IsTrue(_flow.IsSelectingUpgrade);
            Assert.AreEqual(PauseReason.None, _flow.PauseReason);
            Assert.AreEqual(0f, _time.Value);

            _flow.HandleUpgradePicked(Upgrade("a"));
            _flow.Pause(PauseReason.UserRequested);
            _flow.Resume();
            Assert.IsTrue(_flow.IsPlaying);
        }

        [Test]
        public void Offer_OutsideTheRun_IsIgnored()
        {
            _flow.HandleUpgradesOffered();
            Assert.IsNull(_flow.CurrentState);

            _flow.StartRun(openMenu: true);
            _flow.HandleUpgradesOffered();
            Assert.IsTrue(_flow.IsInMenu);

            _flow.Play();
            _flow.HandlePlayerDied();
            _flow.HandleUpgradesOffered();
            Assert.IsTrue(_flow.IsGameOver);
        }

        [Test]
        public void Pick_WithoutOffer_IsIgnored()
        {
            _flow.StartRun();

            _flow.HandleUpgradePicked(Upgrade("a"));
            _flow.HandlePlayerDied();

            Assert.AreEqual(0, _runsEnded[0].Upgrades.Count);
        }

        [Test]
        public void PlayerDied_DuringThePick_EndsTheRun()
        {
            _flow.StartRun();
            _flow.HandleUpgradesOffered();

            _flow.HandlePlayerDied();

            Assert.IsTrue(_flow.IsGameOver);
            Assert.AreEqual(1, _runsEnded.Count);
            Assert.AreEqual(0f, _time.Value);
        }

        [Test]
        public void Shutdown_DuringThePick_RestoresNormalSpeed()
        {
            _flow.StartRun();
            _flow.HandleUpgradesOffered();

            _flow.Shutdown();

            Assert.AreEqual(1f, _time.Value);
        }

        [Test]
        public void Summary_ListsEachUpgradeOnce_WithItsLatestStacks()
        {
            _flow.StartRun();
            PickUpgrade("a");
            PickUpgrade("b");
            PickUpgrade("a", stacks: 2);

            _flow.HandleAllWavesCleared();

            IReadOnlyList<UpgradeInfo> upgrades = _runsEnded[0].Upgrades;
            Assert.AreEqual(2, upgrades.Count);
            Assert.AreEqual("a", upgrades[0].Id);
            Assert.AreEqual(2, upgrades[0].Stacks);
            Assert.AreEqual("b", upgrades[1].Id);
        }

        [Test]
        public void NewRun_ForgetsUpgrades_AndAWaitingOffer()
        {
            _flow.StartRun();
            PickUpgrade("a");
            _flow.Pause(PauseReason.UserRequested);
            _flow.HandleUpgradesOffered();

            _flow.StartRun();
            _flow.Pause(PauseReason.UserRequested);
            _flow.Resume();
            Assert.IsTrue(_flow.IsPlaying);
            _flow.HandlePlayerDied();

            Assert.AreEqual(0, _runsEnded[0].Upgrades.Count);
        }
    }
}
