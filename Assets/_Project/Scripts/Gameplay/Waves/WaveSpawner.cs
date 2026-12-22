using System;
using System.Collections.Generic;
using Game.Core.Events;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Boss;
using UnityEngine;

namespace Game.Gameplay.Waves
{
    /// <summary>
    /// Scene adapter for <see cref="WaveScheduler"/>: builds it from a <see cref="WaveSetSO"/>, ticks it
    /// with scaled time, performs its spawns (spawn point away from the player, enemy from the matching
    /// <see cref="EnemyPool"/>), feeds it kills, and publishes wave changes and the win on channels.
    /// </summary>
    /// <remarks>
    /// Wave 1 begins the first time the game is Playing, not on load, so nothing happens behind the main menu.
    /// Ticks with <c>Time.deltaTime</c> (scaled), so it freezes whenever the game flow sets time scale 0
    /// (Game Over, pause, upgrade pick). It stops for good when the run ends.
    /// Ticks in LateUpdate, after every kill of the frame, so a win is reported in the frame it happens.
    /// Summons requested by the boss join the running wave.
    /// Every enemy kill counts as a wave enemy: don't run another spawner (e.g. DebugEnemySpawner) alongside it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class WaveSpawner : MonoBehaviour, IWaveSpawnHandler
    {
        [Header("Data")]
        [SerializeField] private WaveSetSO _waveSet;

        [Header("Scene")]
        [Tooltip("Where enemies can appear.")]
        [SerializeField] private Transform[] _spawnPoints;

        [Tooltip("What enemies chase, and what spawn points keep away from.")]
        [SerializeField] private Transform _player;

        [Tooltip("One pool per enemy type used by the wave set. Each pool's definition decides which type it serves.")]
        [SerializeField] private EnemyPool[] _pools;

        [Header("Tuning")]
        [Tooltip("Spawn points closer than this to the player are skipped (unless all are; then the farthest is used).")]
        [SerializeField, Min(0f)] private float _minSpawnDistance = 6f;

        [Tooltip("Seed of spawn order and spawn points. 0 = different every run.")]
        [SerializeField] private int _seed;

        [Header("Listens to")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        [Tooltip("Raised by the boss to summon enemies. Optional: without it there are no summons.")]
        [SerializeField] private EnemySummonEventChannelSO _summonRequested;

        [Header("Raises")]
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;
        [SerializeField] private VoidEventChannelSO _allWavesCleared;
        [Tooltip("Raised after every wave but the last: time for an upgrade. Optional: without it there are none.")]
        [SerializeField] private VoidEventChannelSO _waveCleared;

        private readonly Dictionary<EnemyDefinitionSO, EnemyPool> _poolsByDefinition =
            new Dictionary<EnemyDefinitionSO, EnemyPool>();

        private WaveSpec[] _waves;
        private WaveScheduler _scheduler;
        private Vector2[] _pointPositions;
        private System.Random _pointRandom;
        private bool _isRunning;

        /// <summary>The wave logic, or null if the setup failed.</summary>
        internal WaveScheduler Scheduler => _scheduler;

        /// <summary>The error for a boss wave whose boss can't be spawned.</summary>
        internal static string MissingBossMessage(int waveNumber)
        {
            return $"Wave {waveNumber} can't spawn its boss, so it can't be won. "
                + "Run Voltwreck > Enemies > Set Up Boss, then save the scene.";
        }

        private void Awake()
        {
            Initialize();
        }

        /// <summary>Checks the setup and builds the scheduler. EditMode tests call it, because Awake doesn't run there.</summary>
        internal void Initialize()
        {
            if (_waveSet == null || _player == null || _spawnPoints == null || _spawnPoints.Length == 0
                || Array.IndexOf(_spawnPoints, null) >= 0 || _pools == null
                || _enemyKilled == null || _runEnded == null || _waveChanged == null || _allWavesCleared == null
                || _phaseChanged == null)
            {
                Debug.LogError($"{nameof(WaveSpawner)} on '{name}' has unassigned references.", this);
                enabled = false;
                return;
            }

            BuildPoolMap();

            _waves = _waveSet.CreateSpecs();
            if (_waves.Length == 0)
            {
                Debug.LogError($"{nameof(WaveSpawner)} on '{name}': wave set '{_waveSet.name}' has no waves.", this);
                enabled = false;
                return;
            }

            CheckEveryEnemyHasAPool(_waves);

            int seed = _seed != 0 ? _seed : Environment.TickCount;
            _scheduler = new WaveScheduler(_waves, _waveSet.IntermissionSeconds, seed, this,
                _waveSet.ClearDelaySeconds);
            _pointRandom = new System.Random(unchecked(seed * 31 + 1)); // independent of the spawn order
            _pointPositions = new Vector2[_spawnPoints.Length];
        }

        private void OnEnable()
        {
            if (_scheduler == null)
            {
                return;
            }

            _scheduler.WaveStarted += OnWaveStarted;
            _scheduler.WaveCleared += OnWaveCleared;
            _scheduler.AllWavesCleared += OnAllWavesCleared;
            _enemyKilled.OnEventRaised += OnEnemyKilled;
            _runEnded.OnEventRaised += OnRunEnded;
            _phaseChanged.OnEventRaised += OnPhaseChanged;
            if (_summonRequested != null)
            {
                _summonRequested.OnEventRaised += OnSummonRequested;
            }
        }

        private void OnDisable()
        {
            if (_scheduler == null)
            {
                return;
            }

            _scheduler.WaveStarted -= OnWaveStarted;
            _scheduler.WaveCleared -= OnWaveCleared;
            _scheduler.AllWavesCleared -= OnAllWavesCleared;
            _enemyKilled.OnEventRaised -= OnEnemyKilled;
            _runEnded.OnEventRaised -= OnRunEnded;
            _phaseChanged.OnEventRaised -= OnPhaseChanged;
            if (_summonRequested != null)
            {
                _summonRequested.OnEventRaised -= OnSummonRequested;
            }
        }

        private void LateUpdate()
        {
            if (_isRunning)
            {
                _scheduler.Tick(Time.deltaTime);
            }
        }

        /// <inheritdoc />
        public bool TrySpawn(EnemyDefinitionSO enemy)
        {
            if (Spawn(enemy) != null)
            {
                return true;
            }

            // Other missing enemies were reported once in Awake.
            int wave = _scheduler.CurrentWaveIndex;
            if (_waves[wave].IsBossWave)
            {
                Debug.LogError(MissingBossMessage(wave + 1), this);
            }

            return false;
        }

        private Enemy Spawn(EnemyDefinitionSO enemy)
        {
            if (enemy == null || !_poolsByDefinition.TryGetValue(enemy, out EnemyPool pool))
            {
                return null;
            }

            for (int i = 0; i < _spawnPoints.Length; i++)
            {
                _pointPositions[i] = _spawnPoints[i].position;
            }

            int index = SpawnPointPicker.Pick(_pointPositions, _player.position, _minSpawnDistance, _pointRandom);
            return index < 0 ? null : pool.Spawn(_pointPositions[index], _player);
        }

        private void OnSummonRequested(EnemySummonRequest request)
        {
            if (!_isRunning)
            {
                return;
            }

            Enemy enemy = Spawn(request.Definition);
            if (enemy == null)
            {
                Debug.LogError($"{nameof(WaveSpawner)} on '{name}' has no pool for a summoned enemy; check the boss config.", this);
                return;
            }

            _scheduler.NotifyEnemyAdded();
            request.OnSpawned?.Invoke(enemy);
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            // Only the first time: resuming from a pause is also Playing.
            if (phase == GamePhase.Playing && _scheduler.Phase == WavePhase.NotStarted)
            {
                _isRunning = true;
                _scheduler.Begin();
            }
        }

        private void OnWaveStarted(int index)
        {
            _waveChanged.Raise(new WaveInfo(index + 1, _scheduler.TotalWaves, _waves[index].IsBossWave));
        }

        private void OnWaveCleared(int index)
        {
            if (_waveCleared != null)
            {
                _waveCleared.Raise();
            }
        }

        private void OnAllWavesCleared()
        {
            _isRunning = false;
            _allWavesCleared.Raise();
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            _scheduler.NotifyEnemyDied();
        }

        private void OnRunEnded(RunSummary summary)
        {
            _isRunning = false;
        }

        private void BuildPoolMap()
        {
            for (int i = 0; i < _pools.Length; i++)
            {
                EnemyPool pool = _pools[i];
                if (pool == null || pool.Definition == null)
                {
                    Debug.LogError($"{nameof(WaveSpawner)} on '{name}': pool slot {i} is empty or has no definition.", this);
                    continue;
                }

                if (_poolsByDefinition.ContainsKey(pool.Definition))
                {
                    Debug.LogError($"{nameof(WaveSpawner)} on '{name}': two pools serve '{pool.Definition.name}'; the first is used.", this);
                    continue;
                }

                _poolsByDefinition.Add(pool.Definition, pool);
            }
        }

        private bool HasAllPools(WaveSpec wave)
        {
            for (int e = 0; e < wave.Entries.Count; e++)
            {
                EnemyDefinitionSO enemy = wave.Entries[e].Enemy;
                if (wave.Entries[e].Count > 0 && (enemy == null || !_poolsByDefinition.ContainsKey(enemy)))
                {
                    return false;
                }
            }

            return true;
        }

        private void CheckEveryEnemyHasAPool(WaveSpec[] waves)
        {
            for (int w = 0; w < waves.Length; w++)
            {
                if (waves[w].IsBossWave)
                {
                    if (waves[w].TotalCount == 0 || !HasAllPools(waves[w]))
                    {
                        Debug.LogError(MissingBossMessage(w + 1), this);
                    }

                    continue;
                }

                IReadOnlyList<WaveEntry> entries = waves[w].Entries;
                for (int e = 0; e < entries.Count; e++)
                {
                    EnemyDefinitionSO enemy = entries[e].Enemy;
                    if (entries[e].Count > 0 && (enemy == null || !_poolsByDefinition.ContainsKey(enemy)))
                    {
                        string enemyName = enemy != null ? enemy.name : "(none)";
                        Debug.LogError($"{nameof(WaveSpawner)} on '{name}': wave {w + 1} uses enemy '{enemyName}' with no pool; those spawns are skipped.", this);
                    }
                }
            }
        }
    }
}
