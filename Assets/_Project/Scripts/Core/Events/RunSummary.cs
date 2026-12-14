namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="RunEndedEventChannelSO"/>: the results of one run, for the Game Over
    /// screen (and later analytics and leaderboards).
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct RunSummary
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="score">Final score.</param>
        /// <param name="kills">Enemies killed.</param>
        /// <param name="durationSeconds">Time spent playing, in seconds (game time, not real time).</param>
        public RunSummary(int score, int kills, float durationSeconds)
        {
            Score = score;
            Kills = kills;
            DurationSeconds = durationSeconds;
        }

        /// <summary>Final score.</summary>
        public int Score { get; }

        /// <summary>Enemies killed.</summary>
        public int Kills { get; }

        /// <summary>Time spent playing, in seconds.</summary>
        public float DurationSeconds { get; }
    }
}
