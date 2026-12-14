using System;

namespace Game.Core.States
{
    /// <summary>
    /// A minimal, reusable finite state machine: at most one <see cref="IState"/> is current at a time.
    /// It does not know any transition rules; the owner decides when to call <see cref="ChangeState"/>.
    /// </summary>
    /// <remarks>
    /// A transition runs Exit on the old state, then makes the new one current, then runs its Enter.
    /// If a state's Enter or Exit asks for another change, that change is queued and applied right
    /// after the running transition finishes, so no state is ever left half-entered.
    /// Allocates nothing after construction.
    /// </remarks>
    public sealed class StateMachine
    {
        private IState _pending;
        private bool _hasPending;
        private bool _isTransitioning;

        /// <summary>Raised after each completed transition with (previous, current). Either may be null.</summary>
        public event Action<IState, IState> StateChanged;

        /// <summary>The current state, or null before the first <see cref="ChangeState"/> or after <see cref="Stop"/>.</summary>
        public IState CurrentState { get; private set; }

        /// <summary>
        /// Switches to <paramref name="next"/>. Does nothing if it is already current.
        /// Passing null exits the current state and leaves the machine empty (same as <see cref="Stop"/>).
        /// </summary>
        /// <param name="next">The state to enter.</param>
        public void ChangeState(IState next)
        {
            if (_isTransitioning)
            {
                _pending = next;
                _hasPending = true;
                return;
            }

            while (true)
            {
                if (next != CurrentState)
                {
                    RunTransition(next);
                }

                if (!_hasPending)
                {
                    return;
                }

                next = _pending;
                _pending = null;
                _hasPending = false;
            }
        }

        /// <summary>Ticks the current state. Does nothing when there is none.</summary>
        /// <param name="deltaTime">Seconds since the last tick.</param>
        public void Tick(float deltaTime)
        {
            CurrentState?.Tick(deltaTime);
        }

        /// <summary>Exits the current state, if any, and leaves the machine empty.</summary>
        public void Stop()
        {
            ChangeState(null);
        }

        private void RunTransition(IState next)
        {
            _isTransitioning = true;
            try
            {
                IState previous = CurrentState;
                previous?.Exit();
                CurrentState = next;
                next?.Enter();
                StateChanged?.Invoke(previous, next);
            }
            finally
            {
                _isTransitioning = false;
            }
        }
    }
}
