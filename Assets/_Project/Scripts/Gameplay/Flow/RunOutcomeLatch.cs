using Game.Core.Timing;

namespace Game.Gameplay.Flow
{
    /// <summary>How a run ended.</summary>
    public enum RunOutcome
    {
        /// <summary>Not decided, or a win still waiting for its death moment.</summary>
        None,

        /// <summary>The player died.</summary>
        Lost,

        /// <summary>The boss died, or every wave was cleared.</summary>
        Won
    }

    /// <summary>
    /// The one place that decides how a run ends. Death and win are only reported during a frame and decided at
    /// its end by <see cref="Resolve"/>, so the result doesn't depend on which came first: a win beats a death in
    /// the same frame.
    /// </summary>
    public sealed class RunOutcomeLatch
    {
        private readonly Countdown _winDelay = new Countdown();
        private float _winDelaySeconds;
        private bool _hasDied;
        private bool _hasWon;
        private bool _isWinLocked;
        private bool _isResolved;

        /// <summary>The player died. Ignored once a win is decided.</summary>
        public void ReportDeath()
        {
            _hasDied = true;
        }

        /// <summary>The run was won.</summary>
        public void ReportWin()
        {
            _hasWon = true;
        }

        /// <summary>The run was won, but is only announced after <paramref name="delaySeconds"/> (the boss's death moment).</summary>
        public void ReportWin(float delaySeconds)
        {
            _hasWon = true;
            _winDelaySeconds = delaySeconds;
        }

        /// <summary>Decides the frame. Call once at the end of every frame.</summary>
        /// <param name="deltaTime">Scaled seconds, so a pause also holds the wait after a win.</param>
        /// <returns>The outcome, exactly once; otherwise None.</returns>
        public RunOutcome Resolve(float deltaTime)
        {
            if (_isResolved)
            {
                return RunOutcome.None;
            }

            if (_isWinLocked)
            {
                _winDelay.Tick(deltaTime);
            }
            else if (_hasWon)
            {
                _isWinLocked = true;
                _winDelay.Start(_winDelaySeconds);
            }
            else if (_hasDied)
            {
                _isResolved = true;
                return RunOutcome.Lost;
            }

            if (!_isWinLocked || !_winDelay.IsDone)
            {
                return RunOutcome.None;
            }

            _isResolved = true;
            return RunOutcome.Won;
        }
    }
}
