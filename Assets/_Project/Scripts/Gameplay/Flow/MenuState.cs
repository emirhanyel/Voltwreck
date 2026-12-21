using Game.Core.States;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// The main menu is open. The run behind it is fresh and frozen (time scale 0); it starts when the
    /// player presses PLAY. Leaving this state always restores normal time.
    /// </summary>
    public sealed class MenuState : IState
    {
        private readonly RunContext _context;

        /// <summary>Creates the state.</summary>
        public MenuState(RunContext context)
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
