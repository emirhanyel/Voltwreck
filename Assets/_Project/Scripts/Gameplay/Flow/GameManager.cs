using Game.Core.Events;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Scoring;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Scene object that owns the run: builds the <see cref="ScoreModel"/> and <see cref="GameFlow"/>,
    /// ticks the flow, and connects it to the event channels (player died, all waves cleared, play,
    /// restart, menu, score/kills, upgrades, run ended, focus lost / pause requested / resume, pause and phase changed).
    /// A thin adapter: the rules live in <see cref="GameFlow"/>.
    /// </summary>
    /// <remarks>
    /// The run starts in Start, not Awake: Unity calls every object's Awake and OnEnable before any Start,
    /// so by then all UI listeners have subscribed and receive the initial score of 0 and the first phase.
    /// Both "restart" and "back to menu" reload the scene, which gives a fresh run for free. A static flag
    /// tells the reloaded scene whether to open the menu or play at once.
    /// Death and win are collected in a <see cref="RunOutcomeLatch"/> and decided in LateUpdate. The execution order
    /// runs that after the WaveSpawner's LateUpdate, which reports a cleared last wave.
    /// </remarks>
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Listens to")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private VoidEventChannelSO _playerDied;
        [Tooltip("Raised by RETRY / PLAY AGAIN on the result panels and RESTART on the pause screen.")]
        [SerializeField] private VoidEventChannelSO _restartRequested;
        [Tooltip("Raised by the main menu's PLAY button.")]
        [SerializeField] private VoidEventChannelSO _playRequested;
        [Tooltip("Raised by the MENU buttons (pause screen and result panels).")]
        [SerializeField] private VoidEventChannelSO _menuRequested;
        [Tooltip("Raised by the WaveSpawner when a wave starts. Kept for the run's summary.")]
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;
        [Tooltip("Raised by the player. Kept for the run's summary.")]
        [SerializeField] private HealthChangedEventChannelSO _playerHealthChanged;
        [Tooltip("Raised by the WaveSpawner after the last wave. Optional: without it a run can only be lost.")]
        [SerializeField] private VoidEventChannelSO _allWavesCleared;
        [Tooltip("Raised by the boss when it dies: the run is won, and its death plays before the panel. Optional.")]
        [SerializeField] private BossDefeatedEventChannelSO _bossDefeated;
        [Tooltip("Raised by the ApplicationFocusRelay when the app loses focus or is backgrounded.")]
        [SerializeField] private VoidEventChannelSO _focusLost;
        [Tooltip("Raised by the HUD pause button and by Android back. Optional: without it neither does anything.")]
        [SerializeField] private VoidEventChannelSO _pauseRequested;
        [Tooltip("Raised by RESUME on the pause screen and by a click or tap outside its window.")]
        [SerializeField] private VoidEventChannelSO _resumeRequested;
        [Tooltip("Raised by the UpgradeManager between waves. Optional: without it the run never stops for upgrades.")]
        [SerializeField] private UpgradeOfferedEventChannelSO _upgradeOffered;
        [Tooltip("Raised by the UpgradeManager after a pick. Needed together with Upgrade Offered.")]
        [SerializeField] private UpgradePickedEventChannelSO _upgradePicked;

        [Header("Raises")]
        [SerializeField] private IntEventChannelSO _scoreChanged;
        [SerializeField] private IntEventChannelSO _killsChanged;
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        [Header("Game feel")]
        [Tooltip("Optional: hit-stop on enemy death. Without it there is no hit-stop.")]
        [SerializeField] private GameFeelConfigSO _gameFeel;

        [Header("Start")]
        [Tooltip("Open the main menu when the scene loads (except on restart). Turn off to test a run right away. "
            + "On WebGL the click on PLAY is what gives the canvas keyboard focus.")]
        [FormerlySerializedAs("_startPausedOnFirstLoad")]
        [SerializeField] private bool _showMenuOnLoad = true;

        // Static: survives the scene reload, so a restart can skip the menu.
        private static bool _skipMenuOnNextLoad;

        private readonly RunOutcomeLatch _outcome = new RunOutcomeLatch();
        private ScoreModel _score;
        private GameFlow _flow;
        private bool _isReloading;

        // Both or none: with only the first, the run would freeze for good.
        private bool HasUpgradeChannels => _upgradeOffered != null && _upgradePicked != null;

        private void Awake()
        {
            if (_enemyKilled == null || _playerDied == null || _restartRequested == null
                || _scoreChanged == null || _killsChanged == null || _runEnded == null
                || _focusLost == null || _resumeRequested == null || _pauseChanged == null
                || _playRequested == null || _menuRequested == null || _waveChanged == null
                || _playerHealthChanged == null || _phaseChanged == null)
            {
                Debug.LogError($"{nameof(GameManager)} on '{name}' has unassigned channels.", this);
                enabled = false;
                return;
            }

            if (_allWavesCleared == null)
            {
                Debug.LogWarning($"{nameof(GameManager)} on '{name}' has no All Waves Cleared channel: runs cannot be won.", this);
            }

            if (_pauseRequested == null)
            {
                Debug.LogWarning($"{nameof(GameManager)} on '{name}' has no Pause Requested channel: pause button and Android back do nothing.", this);
            }

            if (!HasUpgradeChannels)
            {
                Debug.LogWarning($"{nameof(GameManager)} on '{name}' has no upgrade channels: there is no upgrade pick between waves.", this);
            }

            _score = new ScoreModel(_enemyKilled);
            _flow = new GameFlow(_score, new UnityTimeScale());
        }

        private void OnEnable()
        {
            if (_flow == null)
            {
                return;
            }

            _score.Changed += OnScoreChanged;
            _flow.RunEnded += OnRunEnded;
            _flow.PauseChanged += OnPauseChanged;
            _flow.PhaseChanged += OnPhaseChanged;
            _playRequested.OnEventRaised += OnPlayRequested;
            _menuRequested.OnEventRaised += OnMenuRequested;
            _waveChanged.OnEventRaised += OnWaveChanged;
            _playerHealthChanged.OnEventRaised += OnPlayerHealthChanged;
            _enemyKilled.OnEventRaised += OnEnemyKilled;
            _playerDied.OnEventRaised += OnPlayerDied;
            _restartRequested.OnEventRaised += OnRestartRequested;
            _focusLost.OnEventRaised += OnFocusLost;
            _resumeRequested.OnEventRaised += OnResumeRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised += OnAllWavesCleared;
            }

            if (_bossDefeated != null)
            {
                _bossDefeated.OnEventRaised += OnBossDefeated;
            }

            if (_pauseRequested != null)
            {
                _pauseRequested.OnEventRaised += OnPauseRequested;
            }

            if (HasUpgradeChannels)
            {
                _upgradeOffered.OnEventRaised += OnUpgradeOffered;
                _upgradePicked.OnEventRaised += OnUpgradePicked;
            }
        }

        private void OnDisable()
        {
            if (_flow == null)
            {
                return;
            }

            _score.Changed -= OnScoreChanged;
            _flow.RunEnded -= OnRunEnded;
            _flow.PauseChanged -= OnPauseChanged;
            _flow.PhaseChanged -= OnPhaseChanged;
            _playRequested.OnEventRaised -= OnPlayRequested;
            _menuRequested.OnEventRaised -= OnMenuRequested;
            _waveChanged.OnEventRaised -= OnWaveChanged;
            _playerHealthChanged.OnEventRaised -= OnPlayerHealthChanged;
            _enemyKilled.OnEventRaised -= OnEnemyKilled;
            _playerDied.OnEventRaised -= OnPlayerDied;
            _restartRequested.OnEventRaised -= OnRestartRequested;
            _focusLost.OnEventRaised -= OnFocusLost;
            _resumeRequested.OnEventRaised -= OnResumeRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised -= OnAllWavesCleared;
            }

            if (_bossDefeated != null)
            {
                _bossDefeated.OnEventRaised -= OnBossDefeated;
            }

            if (_pauseRequested != null)
            {
                _pauseRequested.OnEventRaised -= OnPauseRequested;
            }

            if (HasUpgradeChannels)
            {
                _upgradeOffered.OnEventRaised -= OnUpgradeOffered;
                _upgradePicked.OnEventRaised -= OnUpgradePicked;
            }
        }

        // Statics are not reset when "Enter Play Mode Options" skips the domain reload; this resets them
        // at the start of every play session (and every app launch) anyway.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            _skipMenuOnNextLoad = false;
        }

        private void Start()
        {
            if (_flow == null)
            {
                return;
            }

            bool openMenu = _showMenuOnLoad && !_skipMenuOnNextLoad;
            _skipMenuOnNextLoad = false;
            _flow.StartRun(openMenu);
        }

        private void Update()
        {
            _flow.Tick(Time.deltaTime);
        }

        // LateUpdate: after every kill of this frame, so neither the outcome nor the hit-stop length depends
        // on which object Unity happens to update first.
        private void LateUpdate()
        {
            _flow.TickHitStop(Time.unscaledDeltaTime);
            switch (_outcome.Resolve(Time.deltaTime))
            {
                case RunOutcome.Won:
                    _flow.HandleAllWavesCleared();
                    break;
                case RunOutcome.Lost:
                    _flow.HandlePlayerDied();
                    break;
            }
        }

        private void OnDestroy()
        {
            // Safety net: time scale is global and survives scene loads, so never leave it at 0.
            _flow?.Shutdown();
            _score?.Dispose();
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            if (_gameFeel != null)
            {
                _flow.RequestHitStop(_gameFeel.HitStopDuration, _gameFeel.HitStopTimeScale);
            }
        }

        private void OnPlayerDied()
        {
            _outcome.ReportDeath();
        }

        private void OnFocusLost()
        {
            _flow.Pause(PauseReason.FocusLost);
        }

        private void OnPauseRequested()
        {
            _flow.Pause(PauseReason.UserRequested);
        }

        private void OnResumeRequested()
        {
            _flow.Resume();
        }

        private void OnUpgradeOffered(UpgradeOffer offer)
        {
            _flow.HandleUpgradesOffered();
        }

        private void OnUpgradePicked(UpgradeInfo upgrade)
        {
            _flow.HandleUpgradePicked(upgrade);
        }

        private void OnAllWavesCleared()
        {
            _outcome.ReportWin();
        }

        private void OnBossDefeated(BossDefeatedInfo info)
        {
            _outcome.ReportWin(info.Seconds);
        }

        private void OnPlayRequested()
        {
            _flow.Play();
        }

        private void OnWaveChanged(WaveInfo info)
        {
            _flow.SetWave(info);
        }

        private void OnPlayerHealthChanged(HealthInfo info)
        {
            _flow.SetHealth(info);
        }

        private void OnRestartRequested()
        {
            ReloadScene(skipMenu: true);
        }

        private void OnMenuRequested()
        {
            ReloadScene(skipMenu: false);
        }

        private void ReloadScene(bool skipMenu)
        {
            if (_isReloading)
            {
                return;
            }

            _isReloading = true;
            _skipMenuOnNextLoad = skipMenu;
            _flow.Shutdown(); // Exits Paused or GameOver: time scale back to 1 before the new scene starts.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnScoreChanged(int score, int kills)
        {
            _scoreChanged.Raise(score);
            _killsChanged.Raise(kills);
        }

        private void OnRunEnded(RunSummary summary)
        {
            _runEnded.Raise(summary);
        }

        private void OnPauseChanged(PauseReason reason)
        {
            _pauseChanged.Raise(reason);
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            _phaseChanged.Raise(phase);
        }
    }
}
