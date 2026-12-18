using Game.Core.Events;
using Game.Gameplay.Effects;
using Game.Gameplay.Scoring;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Scene object that owns the run: builds the <see cref="ScoreModel"/> and <see cref="GameFlow"/>,
    /// ticks the flow, and connects it to the event channels (player died, all waves cleared, restart,
    /// score/kills, run ended, focus lost / pause requested / resume, pause changed).
    /// A thin adapter: the rules live in <see cref="GameFlow"/>.
    /// </summary>
    /// <remarks>
    /// The run starts in Start, not Awake: Unity calls every object's Awake and OnEnable before any Start,
    /// so by then all UI listeners have subscribed and receive the initial score of 0 and the first pause.
    /// Only the first run of a session starts paused: Restart reloads the scene, and by then the
    /// (WebGL) canvas already has keyboard focus.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Listens to")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private VoidEventChannelSO _playerDied;
        [Tooltip("Raised by the Game Over panel's Restart button.")]
        [SerializeField] private VoidEventChannelSO _restartRequested;
        [Tooltip("Raised by the WaveSpawner after the last wave. Optional: without it a run can only be lost.")]
        [SerializeField] private VoidEventChannelSO _allWavesCleared;
        [Tooltip("Raised by the ApplicationFocusRelay when the app loses focus or is backgrounded.")]
        [SerializeField] private VoidEventChannelSO _focusLost;
        [Tooltip("Raised by the BackButtonRelay on Android back. Optional: without it back does nothing.")]
        [SerializeField] private VoidEventChannelSO _pauseRequested;
        [Tooltip("Raised by the pause overlay when the player clicks or taps it.")]
        [SerializeField] private VoidEventChannelSO _resumeRequested;

        [Header("Raises")]
        [SerializeField] private IntEventChannelSO _scoreChanged;
        [SerializeField] private IntEventChannelSO _killsChanged;
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private PauseChangedEventChannelSO _pauseChanged;

        [Header("Game feel")]
        [Tooltip("Optional: hit-stop on enemy death. Without it there is no hit-stop.")]
        [SerializeField] private GameFeelConfigSO _gameFeel;

        [Header("Start")]
        [Tooltip("Start the first run of the session paused behind the 'click to play' overlay. "
            + "On WebGL that first click is what gives the canvas keyboard focus.")]
        [SerializeField] private bool _startPausedOnFirstLoad = true;

        // Static: survives the scene reload done by Restart, so only the first load starts paused.
        private static bool _hasStartedThisSession;

        private ScoreModel _score;
        private GameFlow _flow;
        private bool _isRestarting;

        private void Awake()
        {
            if (_enemyKilled == null || _playerDied == null || _restartRequested == null
                || _scoreChanged == null || _killsChanged == null || _runEnded == null
                || _focusLost == null || _resumeRequested == null || _pauseChanged == null)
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
                Debug.LogWarning($"{nameof(GameManager)} on '{name}' has no Pause Requested channel: Android back does nothing.", this);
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
            _enemyKilled.OnEventRaised += OnEnemyKilled;
            _playerDied.OnEventRaised += OnPlayerDied;
            _restartRequested.OnEventRaised += OnRestartRequested;
            _focusLost.OnEventRaised += OnFocusLost;
            _resumeRequested.OnEventRaised += OnResumeRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised += OnAllWavesCleared;
            }

            if (_pauseRequested != null)
            {
                _pauseRequested.OnEventRaised += OnPauseRequested;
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
            _enemyKilled.OnEventRaised -= OnEnemyKilled;
            _playerDied.OnEventRaised -= OnPlayerDied;
            _restartRequested.OnEventRaised -= OnRestartRequested;
            _focusLost.OnEventRaised -= OnFocusLost;
            _resumeRequested.OnEventRaised -= OnResumeRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised -= OnAllWavesCleared;
            }

            if (_pauseRequested != null)
            {
                _pauseRequested.OnEventRaised -= OnPauseRequested;
            }
        }

        // Statics are not reset when "Enter Play Mode Options" skips the domain reload; this resets them
        // at the start of every play session (and every app launch) anyway.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            _hasStartedThisSession = false;
        }

        private void Start()
        {
            if (_flow == null)
            {
                return;
            }

            bool startPaused = _startPausedOnFirstLoad && !_hasStartedThisSession;
            _hasStartedThisSession = true;
            _flow.StartRun(startPaused);
        }

        private void Update()
        {
            _flow.Tick(Time.deltaTime);
        }

        // LateUpdate: after every kill of this frame, so the hit-stop length doesn't depend on
        // which object Unity happens to update first.
        private void LateUpdate()
        {
            _flow.TickHitStop(Time.unscaledDeltaTime);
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
            _flow.HandlePlayerDied();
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

        private void OnAllWavesCleared()
        {
            _flow.HandleAllWavesCleared();
        }

        private void OnRestartRequested()
        {
            if (_isRestarting)
            {
                return;
            }

            _isRestarting = true;
            _flow.Shutdown(); // Exits GameOver: time scale back to 1 before the new scene starts.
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
    }
}
