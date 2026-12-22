using System;
using System.Collections.Generic;
using Game.Core.Timing;
using Game.Gameplay.Enemies;

namespace Game.Gameplay.Waves
{
    /// <summary>Where a <see cref="WaveScheduler"/> is in the run.</summary>
    public enum WavePhase
    {
        /// <summary><see cref="WaveScheduler.Begin"/> not called yet.</summary>
        NotStarted,

        /// <summary>A wave is running: spawning its queue and/or waiting for its enemies to die.</summary>
        Spawning,

        /// <summary>A wave was just cleared; a short moment before <see cref="WaveScheduler.WaveCleared"/>.</summary>
        Clearing,

        /// <summary>The pause between a cleared wave and the next.</summary>
        Intermission,

        /// <summary>The last wave was cleared.</summary>
        Finished,
    }

    /// <summary>
    /// Runs the waves of one run as plain C#, driven by <see cref="Tick"/>: spawns each wave's enemies
    /// in a seeded random order through an <see cref="IWaveSpawnHandler"/>, at most
    /// <see cref="WaveSpec.MaxAlive"/> at once, and moves on once the wave's queue is empty and all of
    /// its enemies are dead (reported with <see cref="NotifyEnemyDied"/>).
    /// </summary>
    /// <remarks>
    /// Flow: Begin -> wave 1 (Spawning) -> cleared -> Clearing -> Intermission -> wave 2 ...
    /// -> last wave cleared -> Finished.
    /// Wave completion is only checked in Tick, never inside NotifyEnemyDied, so state changes happen at
    /// one predictable point in the frame. At most one enemy spawns per Tick.
    /// Extra enemies (the boss's summons) join the wave with <see cref="NotifyEnemyAdded"/>.
    /// An enemy that can't be spawned is dropped, except in a boss wave: there it blocks the wave for good, so a
    /// missing boss never counts as a win.
    /// Allocates only when a wave's queue grows past its largest size so far.
    /// </remarks>
    public sealed class WaveScheduler
    {
        private readonly WaveSpec[] _waves;
        private readonly float _intermissionSeconds;
        private readonly float _clearDelaySeconds;
        private readonly IWaveSpawnHandler _handler;
        private readonly Random _random;
        private readonly List<EnemyDefinitionSO> _queue = new List<EnemyDefinitionSO>();
        private readonly Countdown _spawnTimer = new Countdown();
        private readonly Countdown _clearTimer = new Countdown();
        private readonly Countdown _intermissionTimer = new Countdown();

        private int _queueHead;

        /// <summary>Creates the scheduler. Nothing happens until <see cref="Begin"/>.</summary>
        /// <param name="waves">The run's waves, in order. Copied; must contain at least one non-null wave.</param>
        /// <param name="intermissionSeconds">Pause between a cleared wave and the next. Negative counts as 0.</param>
        /// <param name="seed">Seed of the spawn order: the same seed and waves give the same order.</param>
        /// <param name="handler">Performs the spawns.</param>
        /// <param name="clearDelaySeconds">Time between a wave's last kill and <see cref="WaveCleared"/>; the
        /// intermission starts after it. Not used after the last wave. Zero or negative means no delay.</param>
        /// <exception cref="ArgumentNullException">waves, one of its items, or handler is null.</exception>
        /// <exception cref="ArgumentException">waves is empty.</exception>
        public WaveScheduler(IReadOnlyList<WaveSpec> waves, float intermissionSeconds, int seed, IWaveSpawnHandler handler,
            float clearDelaySeconds = 0f)
        {
            if (waves == null)
            {
                throw new ArgumentNullException(nameof(waves));
            }

            if (waves.Count == 0)
            {
                throw new ArgumentException("A run needs at least one wave.", nameof(waves));
            }

            _waves = new WaveSpec[waves.Count];
            for (int i = 0; i < waves.Count; i++)
            {
                _waves[i] = waves[i] ?? throw new ArgumentNullException(nameof(waves), $"Wave {i} is null.");
            }

            _handler = handler ?? throw new ArgumentNullException(nameof(handler));
            _intermissionSeconds = intermissionSeconds > 0f ? intermissionSeconds : 0f;
            _clearDelaySeconds = clearDelaySeconds > 0f ? clearDelaySeconds : 0f;
            _random = new Random(seed);
            CurrentWaveIndex = -1;
        }

        /// <summary>Raised when a wave starts, with its 0-based index.</summary>
        public event Action<int> WaveStarted;

        /// <summary>
        /// Raised when the intermission after a cleared wave starts, with the wave's 0-based index. Not raised for
        /// the last wave. Freezing time in a listener holds the next wave back (e.g. for the upgrade pick).
        /// </summary>
        public event Action<int> WaveCleared;

        /// <summary>Raised once, on the Tick after the last wave's last enemy died.</summary>
        public event Action AllWavesCleared;

        /// <summary>0-based index of the current (or just cleared) wave; -1 before <see cref="Begin"/>.</summary>
        public int CurrentWaveIndex { get; private set; }

        /// <summary>Number of waves in the run.</summary>
        public int TotalWaves => _waves.Length;

        /// <summary>Where the scheduler is in the run.</summary>
        public WavePhase Phase { get; private set; } = WavePhase.NotStarted;

        /// <summary>Enemies of the current wave spawned and not yet reported dead.</summary>
        public int AliveCount { get; private set; }

        /// <summary>True when the current boss wave can never be cleared, because its boss couldn't be spawned.</summary>
        public bool IsBlocked { get; private set; }

        /// <summary>Enemies of the current wave not spawned yet.</summary>
        public int RemainingToSpawn => _queue.Count - _queueHead;

        /// <summary>Starts wave 1 and spawns its first enemy. Ignored if already begun.</summary>
        public void Begin()
        {
            if (Phase == WavePhase.NotStarted)
            {
                StartWave(0);
            }
        }

        /// <summary>Advances spawning, wave completion and intermission.</summary>
        /// <param name="deltaTime">Seconds elapsed (scaled game time). Zero or negative does nothing, so a frozen game stays frozen.</param>
        public void Tick(float deltaTime)
        {
            if (!(deltaTime > 0f))
            {
                return;
            }

            switch (Phase)
            {
                case WavePhase.Spawning:
                    TickSpawning(deltaTime);
                    break;
                case WavePhase.Clearing:
                    if (_clearTimer.Tick(deltaTime))
                    {
                        StartIntermission();
                    }

                    break;
                case WavePhase.Intermission:
                    if (_intermissionTimer.Tick(deltaTime))
                    {
                        StartWave(CurrentWaveIndex + 1);
                    }

                    break;
            }
        }

        /// <summary>Reports that one enemy of the current wave died. Extra reports are ignored (alive never goes below 0).</summary>
        public void NotifyEnemyDied()
        {
            if (AliveCount > 0)
            {
                AliveCount--;
            }
        }

        /// <summary>
        /// Counts an enemy spawned outside the wave's queue, so the wave also waits for its death. Report the death
        /// like any other. Ignored unless a wave is running.
        /// </summary>
        public void NotifyEnemyAdded()
        {
            if (Phase == WavePhase.Spawning)
            {
                AliveCount++;
            }
        }

        private void TickSpawning(float deltaTime)
        {
            WaveSpec wave = _waves[CurrentWaveIndex];
            if (RemainingToSpawn > 0)
            {
                // The timer holds at 0 while at the cap, so the next spawn comes as soon as there is room.
                if (_spawnTimer.Tick(deltaTime) && AliveCount < wave.MaxAlive)
                {
                    SpawnNext(wave);
                }

                return;
            }

            if (AliveCount == 0 && !IsBlocked)
            {
                CompleteWave();
            }
        }

        private void StartWave(int index)
        {
            CurrentWaveIndex = index;
            AliveCount = 0;
            BuildQueue(_waves[index]);
            IsBlocked = _waves[index].IsBossWave && RemainingToSpawn == 0;
            Phase = WavePhase.Spawning;

            // Raised before the first spawn, so listeners see the new wave before its enemies.
            WaveStarted?.Invoke(index);

            if (RemainingToSpawn > 0)
            {
                SpawnNext(_waves[index]);
            }
        }

        private void SpawnNext(WaveSpec wave)
        {
            EnemyDefinitionSO enemy = _queue[_queueHead];
            _queue[_queueHead] = null; // don't keep a reference to what was handed out
            _queueHead++;

            if (_handler.TrySpawn(enemy))
            {
                AliveCount++;
            }
            else if (wave.IsBossWave)
            {
                IsBlocked = true;
            }

            _spawnTimer.Start(wave.SpawnInterval);
        }

        private void CompleteWave()
        {
            if (CurrentWaveIndex >= _waves.Length - 1)
            {
                Phase = WavePhase.Finished;
                AllWavesCleared?.Invoke();
                return;
            }

            if (_clearDelaySeconds > 0f)
            {
                Phase = WavePhase.Clearing;
                _clearTimer.Start(_clearDelaySeconds);
                return;
            }

            StartIntermission();
        }

        private void StartIntermission()
        {
            Phase = WavePhase.Intermission;
            _intermissionTimer.Start(_intermissionSeconds);
            WaveCleared?.Invoke(CurrentWaveIndex);
        }

        // Expands entries into one item per enemy, then shuffles (Fisher-Yates) so types interleave.
        private void BuildQueue(WaveSpec wave)
        {
            _queue.Clear();
            _queueHead = 0;

            IReadOnlyList<WaveEntry> entries = wave.Entries;
            for (int e = 0; e < entries.Count; e++)
            {
                for (int n = 0; n < entries[e].Count; n++)
                {
                    _queue.Add(entries[e].Enemy);
                }
            }

            for (int i = _queue.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                EnemyDefinitionSO swap = _queue[i];
                _queue[i] = _queue[j];
                _queue[j] = swap;
            }
        }
    }
}
