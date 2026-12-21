using Game.Core.States;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// Between waves: the run is frozen (time scale 0) while the player picks an upgrade.
    /// Leaving this state always restores normal time.
    /// </summary>
    public sealed class UpgradeSelectState : IState
    {
        private readonly RunContext _context;

        /// <summary>Creates the state.</summary>
        public UpgradeSelectState(RunContext context)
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
