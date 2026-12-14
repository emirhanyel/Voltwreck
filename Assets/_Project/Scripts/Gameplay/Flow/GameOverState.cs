using System;
using Game.Core.Events;
using Game.Core.States;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// The run ended, lost (player died) or won (all waves cleared; see <see cref="RunContext.Won"/>):
    /// the game is frozen (time scale 0) and the run's results are published.
    /// Leaving this state always restores normal time.
    /// </summary>
    public sealed class GameOverState : IState
    {
        private readonly RunContext _context;
        private readonly Action<RunSummary> _onRunEnded;

        /// <summary>Creates the state.</summary>
        /// <param name="context">Shared run data.</param>
        /// <param name="onRunEnded">Called once on Enter with the run's results.</param>
        public GameOverState(RunContext context, Action<RunSummary> onRunEnded)
        {
            _context = context;
            _onRunEnded = onRunEnded;
        }

        /// <inheritdoc />
        public void Enter()
        {
            _context.TimeScale.Value = 0f;
            _onRunEnded?.Invoke(_context.CreateSummary());
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
        }

        /// <inheritdoc />
        public void Exit()
        {
            _context.TimeScale.Value = 1f;
        }
    }
}
