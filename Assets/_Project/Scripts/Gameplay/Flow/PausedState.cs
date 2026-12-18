using Game.Core.States;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// The run is on hold (first start, focus lost or player request): the game is frozen (time scale 0) but the run
    /// is kept, so resuming continues where it stopped. Leaving this state always restores normal time.
    /// </summary>
    public sealed class PausedState : IState
    {
        private readonly RunContext _context;

        /// <summary>Creates the state.</summary>
        public PausedState(RunContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public void Enter()
        {
            _context.TimeScale.Value = 0f;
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
