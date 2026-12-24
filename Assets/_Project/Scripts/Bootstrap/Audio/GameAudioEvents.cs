using System;
using Game.Core.Events;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Weapons;
using Game.Services.Audio;
using UnityEngine;

namespace Game.Bootstrap.Audio
{
    /// <summary>Translates the game's event channels into sounds, music and volumes of an <see cref="AudioEngine"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class GameAudioEvents : MonoBehaviour
    {
        [Header("Combat")]
        [SerializeField] private VoidEventChannelSO _playerFired;
        [Tooltip("Raised once per bullet.")]
        [SerializeField] private ProjectileLaunchEventChannelSO _enemyLaunch;
        [SerializeField] private ProjectileHitEventChannelSO _projectileHit;
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private HealthChangedEventChannelSO _playerHealthChanged;
        [SerializeField] private VoidEventChannelSO _dashWindUp;

        [Header("Boss")]
        [SerializeField] private VoidEventChannelSO _bossTelegraph;
        [SerializeField] private VoidEventChannelSO _bossPhaseTwo;
        [SerializeField] private BossDefeatedEventChannelSO _bossDefeated;

        [Header("Run")]
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;
        [SerializeField] private UpgradePickedEventChannelSO _upgradePicked;
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        [Header("Buttons")]
        [SerializeField] private VoidEventChannelSO _playRequested;
        [SerializeField] private VoidEventChannelSO _restartRequested;
        [SerializeField] private VoidEventChannelSO _menuRequested;
        [SerializeField] private VoidEventChannelSO _resumeRequested;
        [Tooltip("The click of the pause button. Not the request: Android back also sends that when it does nothing.")]
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;
        [Tooltip("More channels that only click: opening and closing the settings, and the widgets in there.")]
        [SerializeField] private VoidEventChannelSO[] _uiClicks = new VoidEventChannelSO[0];

        [Header("Volumes from 0 to 1, set by the settings screen and the saved data")]
        [SerializeField] private FloatEventChannelSO _musicVolumeChanged;
        [SerializeField] private FloatEventChannelSO _sfxVolumeChanged;

        private readonly HealthDropDetector _healthDrop = new HealthDropDetector();
        private AudioEngine _engine;

        /// <summary>Starts listening. Logs an error and stays silent if a channel is missing.</summary>
        public void Bind(AudioEngine engine)
        {
            if (!HasEveryChannel())
            {
                Debug.LogError($"{nameof(GameAudioEvents)} on '{name}' has unassigned channels. "
                    + "Run Voltwreck > Audio > Set Up Audio.", this);
                return;
            }

            _engine = engine;
            _playerFired.OnEventRaised += OnPlayerFired;
            _enemyLaunch.OnEventRaised += OnEnemyLaunch;
            _projectileHit.OnEventRaised += OnProjectileHit;
            _enemyKilled.OnEventRaised += OnEnemyKilled;
            _playerHealthChanged.OnEventRaised += OnPlayerHealthChanged;
            _dashWindUp.OnEventRaised += OnDashWindUp;
            _bossTelegraph.OnEventRaised += OnBossTelegraph;
            _bossPhaseTwo.OnEventRaised += OnBossPhaseTwo;
            _bossDefeated.OnEventRaised += OnBossDefeated;
            _waveChanged.OnEventRaised += OnWaveChanged;
            _upgradePicked.OnEventRaised += OnUpgradePicked;
            _runEnded.OnEventRaised += OnRunEnded;
            _phaseChanged.OnEventRaised += OnPhaseChanged;
            _playRequested.OnEventRaised += OnClick;
            _restartRequested.OnEventRaised += OnClick;
            _menuRequested.OnEventRaised += OnClick;
            _resumeRequested.OnEventRaised += OnClick;
            _pauseChanged.OnEventRaised += OnPauseChanged;
            foreach (VoidEventChannelSO channel in _uiClicks)
            {
                channel.OnEventRaised += OnClick;
            }

            _musicVolumeChanged.OnEventRaised += OnMusicVolumeChanged;
            _sfxVolumeChanged.OnEventRaised += OnSfxVolumeChanged;
        }

        /// <summary>Stops listening. Safe to call when not listening.</summary>
        public void Unbind()
        {
            if (_engine == null)
            {
                return;
            }

            _engine = null;
            _playerFired.OnEventRaised -= OnPlayerFired;
            _enemyLaunch.OnEventRaised -= OnEnemyLaunch;
            _projectileHit.OnEventRaised -= OnProjectileHit;
            _enemyKilled.OnEventRaised -= OnEnemyKilled;
            _playerHealthChanged.OnEventRaised -= OnPlayerHealthChanged;
            _dashWindUp.OnEventRaised -= OnDashWindUp;
            _bossTelegraph.OnEventRaised -= OnBossTelegraph;
            _bossPhaseTwo.OnEventRaised -= OnBossPhaseTwo;
            _bossDefeated.OnEventRaised -= OnBossDefeated;
            _waveChanged.OnEventRaised -= OnWaveChanged;
            _upgradePicked.OnEventRaised -= OnUpgradePicked;
            _runEnded.OnEventRaised -= OnRunEnded;
            _phaseChanged.OnEventRaised -= OnPhaseChanged;
            _playRequested.OnEventRaised -= OnClick;
            _restartRequested.OnEventRaised -= OnClick;
            _menuRequested.OnEventRaised -= OnClick;
            _resumeRequested.OnEventRaised -= OnClick;
            _pauseChanged.OnEventRaised -= OnPauseChanged;
            foreach (VoidEventChannelSO channel in _uiClicks)
            {
                channel.OnEventRaised -= OnClick;
            }

            _musicVolumeChanged.OnEventRaised -= OnMusicVolumeChanged;
            _sfxVolumeChanged.OnEventRaised -= OnSfxVolumeChanged;
        }

        private bool HasEveryChannel()
        {
            return _playerFired != null && _enemyLaunch != null && _projectileHit != null && _enemyKilled != null
                && _playerHealthChanged != null && _dashWindUp != null && _bossTelegraph != null
                && _bossPhaseTwo != null && _bossDefeated != null && _waveChanged != null && _upgradePicked != null
                && _runEnded != null && _phaseChanged != null && _playRequested != null && _restartRequested != null
                && _menuRequested != null && _resumeRequested != null && _pauseChanged != null
                && _musicVolumeChanged != null && _sfxVolumeChanged != null
                && Array.IndexOf(_uiClicks, null) < 0;
        }

        private void OnPlayerFired()
        {
            _engine.Request(SoundId.PlayerShot);
        }

        private void OnEnemyLaunch(ProjectileLaunchRequest request)
        {
            _engine.Request(SoundId.EnemyShot);
        }

        private void OnProjectileHit(ProjectileHitInfo info)
        {
            _engine.Request(SoundId.Hit);
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            _engine.Request(SoundId.Explosion);
        }

        private void OnPlayerHealthChanged(HealthInfo health)
        {
            if (_healthDrop.Observe(health))
            {
                _engine.Request(SoundId.PlayerHurt);
            }
        }

        private void OnDashWindUp()
        {
            _engine.Request(SoundId.DashWindup);
        }

        private void OnBossTelegraph()
        {
            _engine.Request(SoundId.BossTelegraph);
        }

        private void OnBossPhaseTwo()
        {
            _engine.Request(SoundId.BossPhase2);
        }

        private void OnBossDefeated(BossDefeatedInfo info)
        {
            _engine.Request(SoundId.BossExplosion);
        }

        private void OnWaveChanged(WaveInfo wave)
        {
            _engine.Request(SoundId.WaveStart);
            _engine.SetWave(wave);
        }

        private void OnUpgradePicked(UpgradeInfo upgrade)
        {
            _engine.Request(SoundId.UpgradePick);
        }

        private void OnRunEnded(RunSummary summary)
        {
            _engine.Request(summary.Won ? SoundId.Victory : SoundId.GameOver);
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            // Not when the upgrades are offered: that can happen while paused, before the screen opens.
            if (phase == GamePhase.UpgradeSelect)
            {
                _engine.Request(SoundId.UpgradeOpen);
            }

            _engine.SetPhase(phase);
        }

        private void OnClick()
        {
            _engine.Request(SoundId.UiClick);
        }

        private void OnPauseChanged(PauseReason reason)
        {
            if (reason == PauseReason.UserRequested)
            {
                _engine.Request(SoundId.UiClick);
            }
        }

        private void OnMusicVolumeChanged(float volume)
        {
            _engine.MusicVolume = volume;
        }

        private void OnSfxVolumeChanged(float volume)
        {
            _engine.SfxVolume = volume;
        }
    }
}
