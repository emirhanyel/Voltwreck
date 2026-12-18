using Game.Core.States;
using Game.Core.Timing;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// The run is in progress: time runs, kills score, the run clock ticks. Also owns the hit-stop
    /// (a few frames of near-frozen time), because only the active state may set the time scale.
    /// </summary>
    public sealed class PlayingState : IState
    {
        private readonly RunContext _context;
        private readonly Countdown _hitStop = new Countdown();

        /// <summary>Creates the state.</summary>
        public PlayingState(RunContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Slows time for a moment. During a running hit-stop the longer remaining time wins;
        /// durations never add up, so many kills at once can't freeze the game.
        /// </summary>
        /// <param name="duration">Real (unscaled) seconds. Zero or less does nothing.</param>
        /// <param name="timeScale">Time scale meanwhile.</param>
        public void StartHitStop(float duration, float timeScale)
        {
            if (!(duration > 0f))
            {
                return;
            }

            if (duration > _hitStop.Remaining)
            {
                _hitStop.Start(duration);
            }

            _context.TimeScale.Value = timeScale;
        }

        /// <summary>Advances the hit-stop and restores normal time when it ends.</summary>
        /// <param name="unscaledDeltaTime">Real seconds: scaled time barely moves during a hit-stop.</param>
        public void TickHitStop(float unscaledDeltaTime)
        {
            if (!_hitStop.IsDone && _hitStop.Tick(unscaledDeltaTime))
            {
                _context.TimeScale.Value = 1f;
            }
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

            // Cancel a running hit-stop. The next state's Enter then sets its own time scale.
            _hitStop.Start(0f);
            _context.TimeScale.Value = 1f;
        }
    }
}
