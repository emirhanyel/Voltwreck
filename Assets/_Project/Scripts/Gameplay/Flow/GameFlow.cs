using System;
using Game.Core.Events;
using Game.Core.States;
using Game.Core.Timing;
using Game.Gameplay.Scoring;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// The game's top-level flow as plain C#: owns the <see cref="StateMachine"/> and its states and
    /// holds the transition rules. <see cref="GameManager"/> adapts it to Unity.
    /// </summary>
    /// <remarks>
    /// Current flow: StartRun -> Playing --player died / all waves cleared--> GameOver (lost / won).
    /// To add a state (Menu, UpgradeSelect, Paused, Results): write an <see cref="IState"/> class,
    /// create it in the constructor, and add a method here that checks the current state and changes it.
    /// </remarks>
    public sealed class GameFlow
    {
        private readonly StateMachine _machine = new StateMachine();
        private readonly RunContext _context;
        private readonly PlayingState _playing;
        private readonly GameOverState _gameOver;

        /// <summary>Raised once per run when it ends, with its results.</summary>
        public event Action<RunSummary> RunEnded;

        /// <summary>Creates the flow. No state is entered until <see cref="StartRun"/>.</summary>
        public GameFlow(ScoreModel score, ITimeScale timeScale)
        {
            _context = new RunContext(score, timeScale);
            _playing = new PlayingState(_context);
            _gameOver = new GameOverState(_context, OnRunEnded);
        }

        /// <summary>The current state, or null before <see cref="StartRun"/> / after <see cref="Shutdown"/>.</summary>
        public IState CurrentState => _machine.CurrentState;

        /// <summary>True while a run is in progress.</summary>
        public bool IsPlaying => _machine.CurrentState == _playing;

        /// <summary>True after the run ended (won or lost), until shutdown.</summary>
        public bool IsGameOver => _machine.CurrentState == _gameOver;

        /// <summary>True if the current run ended by clearing every wave.</summary>
        public bool IsWon => _context.Won;

        /// <summary>Seconds played in this run.</summary>
        public float ElapsedSeconds => _context.ElapsedSeconds;

        /// <summary>Resets score and clock and enters Playing.</summary>
        public void StartRun()
        {
            _context.ResetRun();
            _machine.ChangeState(_playing);
        }

        /// <summary>Advances the current state.</summary>
        public void Tick(float deltaTime)
        {
            _machine.Tick(deltaTime);
        }

        /// <summary>Playing -> GameOver. Ignored in any other state (e.g. a second death event).</summary>
        public void HandlePlayerDied()
        {
            if (IsPlaying)
            {
                _machine.ChangeState(_gameOver);
            }
        }

        /// <summary>
        /// Playing -> GameOver as a win. Ignored in any other state, so whichever of death or win
        /// arrives first decides the outcome.
        /// </summary>
        public void HandleAllWavesCleared()
        {
            if (IsPlaying)
            {
                _context.Won = true;
                _machine.ChangeState(_gameOver);
            }
        }

        /// <summary>Exits the current state (restoring time scale 1). Call before reloading or leaving the scene.</summary>
        public void Shutdown()
        {
            _machine.Stop();
        }

        private void OnRunEnded(RunSummary summary)
        {
            RunEnded?.Invoke(summary);
        }
    }
}
