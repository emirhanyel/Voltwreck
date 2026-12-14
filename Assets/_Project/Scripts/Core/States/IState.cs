namespace Game.Core.States
{
    /// <summary>
    /// One state of a <see cref="StateMachine"/>, e.g. "Playing" or "GameOver" for the game flow,
    /// or "Chasing" for an enemy. Plain C#, so states can be unit tested.
    /// </summary>
    public interface IState
    {
        /// <summary>Called once when the machine switches to this state.</summary>
        void Enter();

        /// <summary>Called every update while this state is current.</summary>
        /// <param name="deltaTime">Seconds since the last tick (passed in so tests need no Unity clock).</param>
        void Tick(float deltaTime);

        /// <summary>Called once when the machine leaves this state.</summary>
        void Exit();
    }
}
