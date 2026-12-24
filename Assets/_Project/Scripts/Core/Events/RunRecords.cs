namespace Game.Core.Events
{
    /// <summary>Payload of <see cref="RunRecordsEventChannelSO"/>: the player's records, and which ones are new.</summary>
    public readonly struct RunRecords
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="bestScore">Highest score, or 0 for none.</param>
        /// <param name="bestTimeTenths">Fastest win in tenths of a second, or 0 for none.</param>
        /// <param name="isNewBestScore">True if the run that just ended beat an earlier best score.</param>
        /// <param name="isNewBestTime">True if the run that just ended beat an earlier best time.</param>
        public RunRecords(int bestScore, int bestTimeTenths, bool isNewBestScore = false, bool isNewBestTime = false)
        {
            BestScore = bestScore;
            BestTimeTenths = bestTimeTenths;
            IsNewBestScore = isNewBestScore;
            IsNewBestTime = isNewBestTime;
        }

        /// <summary>Highest score; 0 if there is none.</summary>
        public int BestScore { get; }

        /// <summary>Fastest win in tenths of a second; 0 if there is none.</summary>
        public int BestTimeTenths { get; }

        /// <summary>True if the last run beat an earlier best score. False for the very first one.</summary>
        public bool IsNewBestScore { get; }

        /// <summary>True if the last run beat an earlier best time. False for the very first one.</summary>
        public bool IsNewBestTime { get; }

        /// <summary>Whether there is a best score.</summary>
        public bool HasScore => BestScore > 0;

        /// <summary>Whether there is a best time.</summary>
        public bool HasTime => BestTimeTenths > 0;
    }
}
