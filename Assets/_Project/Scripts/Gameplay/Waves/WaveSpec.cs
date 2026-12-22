using System;
using System.Collections.Generic;

namespace Game.Gameplay.Waves
{
    /// <summary>
    /// Immutable, validated plain C# description of one wave, read by <see cref="WaveScheduler"/>.
    /// Built from a <see cref="WaveDefinitionSO"/> at load time, or directly in tests.
    /// </summary>
    public sealed class WaveSpec
    {
        private readonly WaveEntry[] _entries;

        /// <summary>Creates the spec. Copies <paramref name="entries"/>.</summary>
        /// <param name="entries">What to spawn. Entries with a count of 0 are allowed and spawn nothing.</param>
        /// <param name="spawnInterval">Seconds between two spawns. Must be greater than 0.</param>
        /// <param name="maxAlive">Most enemies of this wave alive at once; spawning pauses at the cap. At least 1.</param>
        /// <param name="isBossWave">A boss wave can't be cleared if one of its enemies failed to spawn.</param>
        /// <exception cref="ArgumentNullException">entries is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A count is negative, the interval is not positive, or maxAlive is below 1.</exception>
        public WaveSpec(IReadOnlyList<WaveEntry> entries, float spawnInterval, int maxAlive, bool isBossWave = false)
        {
            if (entries == null)
            {
                throw new ArgumentNullException(nameof(entries));
            }

            if (!(spawnInterval > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(spawnInterval), spawnInterval, "Must be greater than 0.");
            }

            if (maxAlive < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxAlive), maxAlive, "Must be at least 1.");
            }

            _entries = new WaveEntry[entries.Count];
            int total = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Count < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(entries), entries[i].Count, "Counts must not be negative.");
                }

                _entries[i] = entries[i];
                total += entries[i].Count;
            }

            SpawnInterval = spawnInterval;
            MaxAlive = maxAlive;
            TotalCount = total;
            IsBossWave = isBossWave;
        }

        /// <summary>What to spawn.</summary>
        public IReadOnlyList<WaveEntry> Entries => _entries;

        /// <summary>Seconds between two spawns.</summary>
        public float SpawnInterval { get; }

        /// <summary>Most enemies of this wave alive at once.</summary>
        public int MaxAlive { get; }

        /// <summary>Sum of all entry counts.</summary>
        public int TotalCount { get; }

        /// <summary>Whether this is a boss wave.</summary>
        public bool IsBossWave { get; }
    }
}
