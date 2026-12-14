using System;
using Game.Core.Events;
using Game.Core.Timing;
using Game.Gameplay.Scoring;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Data shared by the game-flow states for one run: score, run clock, outcome and time scale.
    /// Passed to each state's constructor so states don't reach for globals.
    /// </summary>
    public sealed class RunContext
    {
        /// <summary>Creates the context.</summary>
        public RunContext(ScoreModel score, ITimeScale timeScale)
        {
            Score = score ?? throw new ArgumentNullException(nameof(score));
            TimeScale = timeScale ?? throw new ArgumentNullException(nameof(timeScale));
        }

        /// <summary>Score and kills of the run.</summary>
        public ScoreModel Score { get; }

        /// <summary>Global game speed.</summary>
        public ITimeScale TimeScale { get; }

        /// <summary>Seconds spent in the Playing state this run.</summary>
        public float ElapsedSeconds { get; set; }

        /// <summary>True once every wave of the run was cleared.</summary>
        public bool Won { get; set; }

        /// <summary>Clears score, clock and outcome for a new run.</summary>
        public void ResetRun()
        {
            ElapsedSeconds = 0f;
            Won = false;
            Score.Reset();
        }

        /// <summary>Snapshot of the run so far.</summary>
        public RunSummary CreateSummary()
        {
            return new RunSummary(Score.Score, Score.Kills, ElapsedSeconds, Won);
        }
    }
}
