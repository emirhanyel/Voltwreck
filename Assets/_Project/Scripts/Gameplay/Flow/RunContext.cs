using System;
using System.Collections.Generic;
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
        private readonly List<UpgradeInfo> _upgrades = new List<UpgradeInfo>();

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

        /// <summary>The last wave that started this run.</summary>
        public WaveInfo Wave { get; set; }

        /// <summary>The player's latest HP. Not part of <see cref="ResetRun"/>: the player reports it, possibly before the run starts.</summary>
        public HealthInfo Health { get; set; }

        /// <summary>
        /// Remembers a picked upgrade for the summary. A repeated pick replaces the entry with the same id,
        /// because its stack count already includes the earlier picks.
        /// </summary>
        public void RecordUpgrade(UpgradeInfo upgrade)
        {
            for (int i = 0; i < _upgrades.Count; i++)
            {
                if (_upgrades[i].Id == upgrade.Id)
                {
                    _upgrades[i] = upgrade;
                    return;
                }
            }

            _upgrades.Add(upgrade);
        }

        /// <summary>Clears score, clock, wave, upgrades and outcome for a new run.</summary>
        public void ResetRun()
        {
            ElapsedSeconds = 0f;
            Won = false;
            Wave = default;
            _upgrades.Clear();
            Score.Reset();
        }

        /// <summary>Snapshot of the run so far.</summary>
        public RunSummary CreateSummary()
        {
            return new RunSummary(Score.Score, Score.Kills, ElapsedSeconds, Won, Wave, Health,
                _upgrades.ToArray());
        }
    }
}
