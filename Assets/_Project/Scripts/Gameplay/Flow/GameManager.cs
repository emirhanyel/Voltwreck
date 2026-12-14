using Game.Core.Events;
using Game.Gameplay.Scoring;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Scene object that owns the run: builds the <see cref="ScoreModel"/> and <see cref="GameFlow"/>,
    /// ticks the flow, and connects it to the event channels (player died, all waves cleared, restart,
    /// score/kills, run ended).
    /// A thin adapter: the rules live in <see cref="GameFlow"/>.
    /// </summary>
    /// <remarks>
    /// The run starts in Start, not Awake: Unity calls every object's Awake and OnEnable before any Start,
    /// so by then all UI listeners have subscribed and receive the initial score of 0.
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

        [Header("Raises")]
        [SerializeField] private IntEventChannelSO _scoreChanged;
        [SerializeField] private IntEventChannelSO _killsChanged;
        [SerializeField] private RunEndedEventChannelSO _runEnded;

        private ScoreModel _score;
        private GameFlow _flow;
        private bool _isRestarting;

        private void Awake()
        {
            if (_enemyKilled == null || _playerDied == null || _restartRequested == null
                || _scoreChanged == null || _killsChanged == null || _runEnded == null)
            {
                Debug.LogError($"{nameof(GameManager)} on '{name}' has unassigned channels.", this);
                enabled = false;
                return;
            }

            if (_allWavesCleared == null)
            {
                Debug.LogWarning($"{nameof(GameManager)} on '{name}' has no All Waves Cleared channel: runs cannot be won.", this);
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
            _playerDied.OnEventRaised += OnPlayerDied;
            _restartRequested.OnEventRaised += OnRestartRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised += OnAllWavesCleared;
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
            _playerDied.OnEventRaised -= OnPlayerDied;
            _restartRequested.OnEventRaised -= OnRestartRequested;
            if (_allWavesCleared != null)
            {
                _allWavesCleared.OnEventRaised -= OnAllWavesCleared;
            }
        }

        private void Start()
        {
            _flow?.StartRun();
        }

        private void Update()
        {
            _flow.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            // Safety net: time scale is global and survives scene loads, so never leave it at 0.
            _flow?.Shutdown();
            _score?.Dispose();
        }

        private void OnPlayerDied()
        {
            _flow.HandlePlayerDied();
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
    }
}
