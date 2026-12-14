using System;
using Game.Core.Events;

namespace Game.Gameplay.Scoring
{
    /// <summary>
    /// Score and kill count of the current run, as plain C# so it can be unit tested.
    /// Listens to the enemy-killed channel; the game flow turns tracking on while playing.
    /// </summary>
    /// <remarks>
    /// Channel assets outlive scenes, so call <see cref="Dispose"/> when the run's owner is destroyed,
    /// or a reloaded scene's kills would still reach this old model.
    /// </remarks>
    public sealed class ScoreModel : IDisposable
    {
        private readonly EnemyKilledEventChannelSO _enemyKilled;
        private bool _disposed;

        /// <summary>Raised with (score, kills) whenever either changes, including on <see cref="Reset"/>.</summary>
        public event Action<int, int> Changed;

        /// <summary>Creates a model at zero, subscribed to <paramref name="enemyKilled"/>.</summary>
        /// <param name="enemyKilled">Channel raised once per enemy death. Not owned.</param>
        public ScoreModel(EnemyKilledEventChannelSO enemyKilled)
        {
            if (enemyKilled == null)
            {
                throw new ArgumentNullException(nameof(enemyKilled));
            }

            _enemyKilled = enemyKilled;
            _enemyKilled.OnEventRaised += OnEnemyKilled;
        }

        /// <summary>Total score of the run.</summary>
        public int Score { get; private set; }

        /// <summary>Enemies killed in the run.</summary>
        public int Kills { get; private set; }

        /// <summary>Kills are counted only while this is true (false at construction).</summary>
        public bool IsTracking { get; set; }

        /// <summary>Counts one kill worth <paramref name="scoreValue"/> (negative counts as 0). Ignored while not tracking.</summary>
        public void RegisterKill(int scoreValue)
        {
            if (!IsTracking)
            {
                return;
            }

            Kills++;
            if (scoreValue > 0)
            {
                Score += scoreValue;
            }

            Changed?.Invoke(Score, Kills);
        }

        /// <summary>Sets score and kills back to zero and raises <see cref="Changed"/>.</summary>
        public void Reset()
        {
            Score = 0;
            Kills = 0;
            Changed?.Invoke(Score, Kills);
        }

        /// <summary>Unsubscribes from the channel. Safe to call more than once.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            IsTracking = false;
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            RegisterKill(info.ScoreValue);
        }
    }
}
