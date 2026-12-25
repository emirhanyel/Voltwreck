using System;

namespace Game.Diagnostics
{
    /// <summary>
    /// Keeps the time of every counted frame of a run, grouped by wave. All memory is allocated in the constructor,
    /// so recording never allocates.
    /// </summary>
    public sealed class FrameLog
    {
        private readonly float[] _seconds;
        private readonly WaveFrames[] _waves;

        /// <summary>Creates an empty log.</summary>
        /// <param name="frameCapacity">Frames it can hold.</param>
        /// <param name="waveCapacity">Waves it can hold.</param>
        public FrameLog(int frameCapacity, int waveCapacity)
        {
            if (frameCapacity < 1 || waveCapacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(frameCapacity), "Both capacities must be at least 1.");
            }

            _seconds = new float[frameCapacity];
            _waves = new WaveFrames[waveCapacity];
        }

        /// <summary>Frames recorded so far.</summary>
        public int FrameCount { get; private set; }

        /// <summary>Waves started so far.</summary>
        public int WaveCount { get; private set; }

        /// <summary>True once something did not fit. What was recorded before stays valid.</summary>
        public bool IsTruncated { get; private set; }

        /// <summary>The following frames belong to this wave.</summary>
        /// <param name="number">The wave, 1-based.</param>
        public void BeginWave(int number)
        {
            if (IsTruncated || WaveCount == _waves.Length)
            {
                IsTruncated = true;
                return;
            }

            _waves[WaveCount] = new WaveFrames { Number = number, Start = FrameCount };
            WaveCount++;
        }

        /// <summary>Adds one frame to the current wave. Ignored before the first wave.</summary>
        /// <param name="seconds">How long the frame took in real time.</param>
        /// <param name="enemies">Enemies alive.</param>
        /// <param name="projectiles">Projectiles in flight.</param>
        public void Add(float seconds, int enemies, int projectiles)
        {
            if (WaveCount == 0 || IsTruncated)
            {
                return;
            }

            if (FrameCount == _seconds.Length)
            {
                IsTruncated = true;
                return;
            }

            _seconds[FrameCount] = seconds;
            FrameCount++;

            ref WaveFrames wave = ref _waves[WaveCount - 1];
            wave.Count++;
            wave.PeakEnemies = Math.Max(wave.PeakEnemies, enemies);
            wave.PeakProjectiles = Math.Max(wave.PeakProjectiles, projectiles);
        }

        /// <summary>Gets a wave by its order in the run, starting at 0.</summary>
        public WaveFrames GetWave(int index)
        {
            if (index < 0 || index >= WaveCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return _waves[index];
        }

        /// <summary>All waves together: every frame and the highest peaks. Its number is 0.</summary>
        public WaveFrames GetRun()
        {
            var run = new WaveFrames { Count = FrameCount };
            for (int i = 0; i < WaveCount; i++)
            {
                run.PeakEnemies = Math.Max(run.PeakEnemies, _waves[i].PeakEnemies);
                run.PeakProjectiles = Math.Max(run.PeakProjectiles, _waves[i].PeakProjectiles);
            }

            return run;
        }

        /// <summary>Calculates the numbers of a part of the log. Allocates, so only call it after the run.</summary>
        public FrameStats Calculate(WaveFrames part, float missedLimitSeconds)
        {
            return FrameStats.Calculate(new ReadOnlySpan<float>(_seconds, part.Start, part.Count), missedLimitSeconds);
        }
    }
}
