using System;
using System.Collections.Generic;
using Game.Core.Events;
using Game.Gameplay.Enemies;
using Game.Gameplay.Weapons;
using Game.Services.Performance;
using UnityEngine;

namespace Game.Diagnostics
{
    /// <summary>
    /// Records the frames of a run and writes a summary to the log when it ends. Only exists in performance test
    /// builds: a build step adds it to the built scene, so it is not in the scene file.
    /// </summary>
    /// <remarks>
    /// A restart reloads the scene, which brings a new recorder. A run that is left before its end is not reported.
    /// Runs before all other scripts, so it sees the same point of every frame.
    /// </remarks>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class FrameRecorder : MonoBehaviour
    {
        /// <summary>
        /// A frame counts as missed above this many target frame times. On a 60 Hz screen a late frame waits for the
        /// next refresh (33 ms), so 25 ms separates late frames from harmless timer jitter.
        /// </summary>
        internal const float MissedFactor = 1.5f;

        private const int MaxMinutes = 20;
        private const int FrameCapacity = MaxMinutes * 60 * FrameRatePolicy.MobileFrameRate;
        private const int WaveCapacity = 32;
        private const float MemoryIntervalSeconds = 1f;

        [Header("Listens to")]
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;
        [SerializeField] private RunEndedEventChannelSO _runEnded;

        [Header("Counts")]
        [SerializeField] private EnemyPool[] _enemyPools = new EnemyPool[0];
        [SerializeField] private ProjectilePool[] _projectilePools = new ProjectilePool[0];

        private readonly PlayFrameGate _gate = new PlayFrameGate();
        private FrameLog _log;
        private PeakCounter _appMemory;
        private PeakCounter _managedMemory;
        private float _untilMemorySample;
        private int _lastCollections;
        private int _collections;
        private bool _hasEnded;
        private bool _won;

        internal static float MissedLimitSeconds => MissedFactor / FrameRatePolicy.MobileFrameRate;

        internal FrameLog Log => _log;

        private void Awake()
        {
            Initialize();
            Write(PerformanceReport.Tag + " | recorder active, " + Application.version);
        }

        private void OnEnable()
        {
            _phaseChanged.OnEventRaised += _gate.SetPhase;
            _waveChanged.OnEventRaised += OnWaveChanged;
            _runEnded.OnEventRaised += OnRunEnded;
            _appMemory = new PeakCounter(PeakCounter.AppMemory);
            _managedMemory = new PeakCounter(PeakCounter.ManagedMemory);
        }

        private void OnDisable()
        {
            _phaseChanged.OnEventRaised -= _gate.SetPhase;
            _waveChanged.OnEventRaised -= OnWaveChanged;
            _runEnded.OnEventRaised -= OnRunEnded;
            _appMemory.Dispose();
            _managedMemory.Dispose();
        }

        private void Update()
        {
            if (_hasEnded)
            {
                WriteReport();
                enabled = false;
                return;
            }

            RecordFrame(Time.unscaledDeltaTime);
        }

        /// <summary>Allocates everything the run needs. EditMode tests call it, because Awake doesn't run there.</summary>
        internal void Initialize()
        {
            _log = new FrameLog(FrameCapacity, WaveCapacity);
            _lastCollections = GC.CollectionCount(0);
        }

        /// <summary>Records the frame that just ended. Must not allocate.</summary>
        /// <param name="seconds">Real time, because hit-stop slows the game's time.</param>
        internal void RecordFrame(float seconds)
        {
            int collections = GC.CollectionCount(0);
            int newCollections = collections - _lastCollections;
            _lastCollections = collections;
            if (!_gate.AcceptLastFrame())
            {
                return;
            }

            _collections += newCollections;
            _log.Add(seconds, CountEnemies(), CountProjectiles());

            _untilMemorySample -= seconds;
            if (_untilMemorySample <= 0f && _appMemory != null)
            {
                _untilMemorySample = MemoryIntervalSeconds;
                _appMemory.Sample();
                _managedMemory.Sample();
            }
        }

        internal void SetPhase(GamePhase phase)
        {
            _gate.SetPhase(phase);
        }

        private int CountEnemies()
        {
            int count = 0;
            for (int i = 0; i < _enemyPools.Length; i++)
            {
                count += _enemyPools[i].CountActive;
            }

            return count;
        }

        private int CountProjectiles()
        {
            int count = 0;
            for (int i = 0; i < _projectilePools.Length; i++)
            {
                count += _projectilePools[i].CountActive;
            }

            return count;
        }

        private void OnWaveChanged(WaveInfo wave)
        {
            _log.BeginWave(wave.Number);
        }

        // Written in the next frame, so the frame that shows the result screen doesn't get longer.
        private void OnRunEnded(RunSummary summary)
        {
            _hasEnded = true;
            _won = summary.Won;
        }

        private void WriteReport()
        {
            var conditions = new RunConditions
            {
                Version = Application.version,
                IsDevelopmentBuild = Debug.isDebugBuild,
#if ENABLE_IL2CPP
                Backend = "IL2CPP",
#else
                Backend = "Mono",
#endif
                Device = SystemInfo.deviceModel,
                RefreshRate = Screen.currentResolution.refreshRateRatio.value,
                Won = _won,
                PeakMemory = _appMemory.Peak,
                PeakManagedMemory = _managedMemory.Peak,
                Collections = _collections,
            };

            IReadOnlyList<string> lines = PerformanceReport.Build(_log, conditions, MissedLimitSeconds);
            for (int i = 0; i < lines.Count; i++)
            {
                Write(lines[i]);
            }
        }

        // Without a stack trace, which Unity would otherwise add below every line.
        private static void Write(string line)
        {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", line);
        }
    }
}
