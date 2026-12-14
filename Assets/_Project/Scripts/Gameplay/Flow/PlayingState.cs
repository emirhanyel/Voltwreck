using Game.Core.States;

namespace Game.Gameplay.Flow
{
    /// <summary>The run is in progress: time runs, kills score, the run clock ticks.</summary>
    public sealed class PlayingState : IState
    {
        private readonly RunContext _context;

        /// <summary>Creates the state.</summary>
        public PlayingState(RunContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public void Enter()
        {
            _context.TimeScale.Value = 1f;
            _context.Score.IsTracking = true;
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f)
            {
                _context.ElapsedSeconds += deltaTime;
            }
        }

        /// <inheritdoc />
        public void Exit()
        {
            _context.Score.IsTracking = false;
        }
    }
}
