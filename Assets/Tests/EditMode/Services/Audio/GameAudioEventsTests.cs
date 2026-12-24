using System;
using System.Collections.Generic;
using Game.Bootstrap.Audio;
using Game.Core.Events;
using Game.Editor.Audio;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Weapons;
using Game.Services.Audio;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Services.Audio
{
    /// <summary>Which channel asks for which sound.</summary>
    public class GameAudioEventsTests
    {
        private readonly AudioTestAssets _assets = new AudioTestAssets();
        private AudioChannelAssets _channels;
        private AudioEngine _engine;
        private GameAudioEvents _events;

        [SetUp]
        public void SetUp()
        {
            _channels = _assets.Channels();
            _engine = new AudioEngine(_assets.Library(new SoundEntry[0]), _assets.Parent(), false);
            _events = _assets.Track(new GameObject("Events")).AddComponent<GameAudioEvents>();
            _channels.Wire(_events);
            _events.Bind(_engine);
        }

        [TearDown]
        public void TearDown()
        {
            _events.Unbind();
            _assets.DestroyAll();
        }

        [Test]
        public void EveryChannel_AsksForItsSound()
        {
            Check(SoundId.PlayerShot, () => _channels.PlayerFired.Raise());
            Check(SoundId.EnemyShot, () => _channels.EnemyLaunch.Raise(default(ProjectileLaunchRequest)));
            Check(SoundId.Hit, () => _channels.ProjectileHit.Raise(default));
            Check(SoundId.Explosion, () => _channels.EnemyKilled.Raise(default));
            Check(SoundId.BossExplosion, () => _channels.BossDefeated.Raise(default(BossDefeatedInfo)));
            Check(SoundId.DashWindup, () => _channels.DashWindUp.Raise());
            Check(SoundId.BossTelegraph, () => _channels.BossTelegraph.Raise());
            Check(SoundId.BossPhase2, () => _channels.BossPhaseTwo.Raise());
            Check(SoundId.WaveStart, () => _channels.WaveChanged.Raise(new WaveInfo(1, 5)));
            Check(SoundId.UpgradeOpen, () => _channels.PhaseChanged.Raise(GamePhase.UpgradeSelect));
            Check(SoundId.UpgradePick, () => _channels.UpgradePicked.Raise(default));
            Check(SoundId.UiClick, () => _channels.PlayRequested.Raise());
            Check(SoundId.UiClick, () => _channels.RestartRequested.Raise());
            Check(SoundId.UiClick, () => _channels.MenuRequested.Raise());
            Check(SoundId.UiClick, () => _channels.ResumeRequested.Raise());
            Check(SoundId.UiClick, () => _channels.PauseChanged.Raise(PauseReason.UserRequested));
            Check(SoundId.UiClick, () => _channels.SettingsOpenRequested.Raise());
            Check(SoundId.UiClick, () => _channels.SettingsCloseRequested.Raise());
            Check(SoundId.UiClick, () => _channels.UiClicked.Raise());
            Check(SoundId.Victory, () => _channels.RunEnded.Raise(Summary(true)));
            Check(SoundId.GameOver, () => _channels.RunEnded.Raise(Summary(false)));
        }

        [Test]
        public void PauseWithoutAClick_IsSilent()
        {
            _channels.PauseChanged.Raise(PauseReason.FocusLost);
            _channels.PauseChanged.Raise(PauseReason.None);

            CollectionAssert.IsEmpty(TakeRequests());
        }

        [Test]
        public void PlayerHurt_OnlyOnDamage()
        {
            _channels.PlayerHealthChanged.Raise(new HealthInfo(100f, 100f));
            CollectionAssert.IsEmpty(TakeRequests(), "start");

            _channels.PlayerHealthChanged.Raise(new HealthInfo(80f, 100f));
            CollectionAssert.AreEqual(new[] { SoundId.PlayerHurt }, TakeRequests());

            _channels.PlayerHealthChanged.Raise(new HealthInfo(90f, 100f));
            CollectionAssert.IsEmpty(TakeRequests(), "healing");

            _channels.PlayerHealthChanged.Raise(new HealthInfo(125f, 125f)); // Max HP upgrade
            _channels.PlayerHealthChanged.Raise(new HealthInfo(100f, 100f)); // the next run
            CollectionAssert.IsEmpty(TakeRequests(), "a new run");
        }

        [Test]
        public void Phases_AndWaves_ReachTheMusic()
        {
            _channels.PhaseChanged.Raise(GamePhase.Playing);
            _engine.Tick(0.02f);
            Assert.AreEqual(MusicTrack.Battle, _engine.Music.Target);

            _channels.WaveChanged.Raise(new WaveInfo(5, 5, true));
            _channels.PhaseChanged.Raise(GamePhase.Paused);
            _engine.Tick(0.02f);
            Assert.AreEqual(MusicTrack.Boss, _engine.Music.Target);
            Assert.IsTrue(_engine.Music.IsDucked);
        }

        [Test]
        public void VolumeChannels_SetTheVolumes()
        {
            _channels.MusicVolumeChanged.Raise(0.3f);
            _channels.SfxVolumeChanged.Raise(0.6f);

            Assert.AreEqual(0.3f, _engine.MusicVolume);
            Assert.AreEqual(0.6f, _engine.SfxVolume);
        }

        // A scene from before the settings screen must keep its sound.
        [Test]
        public void WithoutTheClicksOfTheSettings_TheRestStillWorks()
        {
            _events.Unbind();
            AudioChannelAssets.WireClicks(_events);
            _events.Bind(_engine);

            Check(SoundId.UiClick, () => _channels.PlayRequested.Raise());
        }

        [Test]
        public void Unbind_StopsListening()
        {
            _events.Unbind();
            _channels.PlayerFired.Raise();
            _channels.UiClicked.Raise();

            CollectionAssert.IsEmpty(TakeRequests());
        }

        private void Check(SoundId expected, Action raise)
        {
            raise();
            CollectionAssert.AreEqual(new[] { expected }, TakeRequests());
        }

        private List<SoundId> TakeRequests()
        {
            var requests = new List<SoundId>();
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                if (_engine.IsRequested(id))
                {
                    requests.Add(id);
                }
            }

            _engine.Tick(0f);
            return requests;
        }

        private static RunSummary Summary(bool won)
        {
            return new RunSummary(0, 0, 0f, won, default, default);
        }
    }
}
