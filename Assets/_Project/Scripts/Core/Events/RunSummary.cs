using System;
using System.Collections.Generic;

namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="RunEndedEventChannelSO"/>: the results of one run, for the Game Over
    /// screen (and later analytics and leaderboards).
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct RunSummary
    {
        private const float TenthsPerSecond = 10f;

        private readonly IReadOnlyList<UpgradeInfo> _upgrades;

        /// <summary>Creates the payload.</summary>
        /// <param name="score">Final score.</param>
        /// <param name="kills">Enemies killed.</param>
        /// <param name="durationSeconds">Time spent playing, in seconds (game time, not real time).</param>
        /// <param name="won">True if every wave was cleared; false if the player died.</param>
        /// <param name="wave">The last wave that started.</param>
        /// <param name="health">The player's HP when the run ended.</param>
        /// <param name="upgrades">The upgrades picked, one entry per upgrade. Null means none.</param>
        public RunSummary(int score, int kills, float durationSeconds, bool won, WaveInfo wave, HealthInfo health,
            IReadOnlyList<UpgradeInfo> upgrades = null)
        {
            Score = score;
            Kills = kills;
            DurationSeconds = durationSeconds;
            Won = won;
            Wave = wave;
            Health = health;
            _upgrades = upgrades;
        }

        /// <summary>Final score.</summary>
        public int Score { get; }

        /// <summary>Enemies killed.</summary>
        public int Kills { get; }

        /// <summary>Time spent playing, in seconds.</summary>
        public float DurationSeconds { get; }

        /// <summary>
        /// The time in whole tenths of a second, rounded down; 0 for an invalid time. Shown and compared with the best
        /// time, so that two equal looking times are equal.
        /// </summary>
        public int DurationTenths => DurationSeconds > 0f ? (int)(DurationSeconds * TenthsPerSecond) : 0;

        /// <summary>True if every wave was cleared; false if the player died.</summary>
        public bool Won { get; }

        /// <summary>The last wave that started, out of how many.</summary>
        public WaveInfo Wave { get; }

        /// <summary>The player's HP when the run ended.</summary>
        public HealthInfo Health { get; }

        /// <summary>The upgrades picked, one entry per upgrade with its final stacks. Never null.</summary>
        public IReadOnlyList<UpgradeInfo> Upgrades => _upgrades ?? Array.Empty<UpgradeInfo>();
    }
}
