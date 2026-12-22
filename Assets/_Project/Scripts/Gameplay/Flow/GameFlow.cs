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
    /// Current flow:
    /// StartRun -> Menu --play--> Playing, or straight to Playing (retry);
    /// Playing &lt;--pause / resume--&gt; Paused;
    /// Playing --upgrades offered--> UpgradeSelect --upgrade picked--> Playing;
    /// Playing, Paused or UpgradeSelect --player died / all waves cleared--> GameOver (lost / won).
    /// Menu, UpgradeSelect and GameOver ignore pause and resume. Going back to the menu reloads the scene (see GameManager).
    /// To add a state: write an <see cref="IState"/> class,
    /// create it in the constructor, add a <see cref="GamePhase"/> for it, and add a method here that checks
    /// the current state and changes it.
    /// </remarks>
    public sealed class GameFlow
    {
        private readonly StateMachine _machine = new StateMachine();
        private readonly RunContext _context;
        private readonly MenuState _menu;
        private readonly PlayingState _playing;
        private readonly PausedState _paused;
        private readonly UpgradeSelectState _upgradeSelect;
        private readonly GameOverState _gameOver;
        private bool _isUpgradeWaiting; // offered in the same frame as a pause

        /// <summary>Raised once per run when it ends, with its results.</summary>
        public event Action<RunSummary> RunEnded;

        /// <summary>
        /// Raised when the run is paused (with the reason) or leaves the paused state
        /// (with <see cref="Core.Events.PauseReason.None"/>, also when it leaves for GameOver).
        /// </summary>
        public event Action<PauseReason> PauseChanged;

        /// <summary>Raised after each completed state change, with the new phase.</summary>
        public event Action<GamePhase> PhaseChanged;

        /// <summary>Creates the flow. No state is entered until <see cref="StartRun"/>.</summary>
        public GameFlow(ScoreModel score, ITimeScale timeScale)
        {
            _context = new RunContext(score, timeScale);
            _menu = new MenuState(_context);
            _playing = new PlayingState(_context);
            _paused = new PausedState(_context);
            _upgradeSelect = new UpgradeSelectState(_context);
            _gameOver = new GameOverState(_context, OnRunEnded);
            _machine.StateChanged += OnStateChanged;
        }

        /// <summary>The current state, or null before <see cref="StartRun"/> / after <see cref="Shutdown"/>.</summary>
        public IState CurrentState => _machine.CurrentState;

        /// <summary>The current state as the public enum; <see cref="GamePhase.None"/> when there is none.</summary>
        public GamePhase Phase => ToPhase(_machine.CurrentState);

        /// <summary>True while the main menu is open.</summary>
        public bool IsInMenu => _machine.CurrentState == _menu;

        /// <summary>True while a run is in progress and not paused.</summary>
        public bool IsPlaying => _machine.CurrentState == _playing;

        /// <summary>True while the run is on hold; see <see cref="PauseReason"/>.</summary>
        public bool IsPaused => _machine.CurrentState == _paused;

        /// <summary>True while the player picks an upgrade between waves.</summary>
        public bool IsSelectingUpgrade => _machine.CurrentState == _upgradeSelect;

        /// <summary>Why the run is paused, or <see cref="Core.Events.PauseReason.None"/> when it is not.</summary>
        public PauseReason PauseReason { get; private set; }

        private bool IsRunInProgress => IsPlaying || IsPaused || IsSelectingUpgrade;

        /// <summary>True after the run ended (won or lost), until shutdown.</summary>
        public bool IsGameOver => _machine.CurrentState == _gameOver;

        /// <summary>True if the current run ended by clearing every wave.</summary>
        public bool IsWon => _context.Won;

        /// <summary>Seconds played in this run.</summary>
        public float ElapsedSeconds => _context.ElapsedSeconds;

        /// <summary>Resets score and clock and enters Playing, or Menu if asked.</summary>
        /// <param name="openMenu">Open the main menu and wait for <see cref="Play"/>.</param>
        public void StartRun(bool openMenu = false)
        {
            _context.ResetRun();
            _isUpgradeWaiting = false;
            ChangeTo(openMenu ? _menu : (IState)_playing);
        }

        /// <summary>Menu -> Playing. Ignored in any other state.</summary>
        public void Play()
        {
            if (IsInMenu)
            {
                ChangeTo(_playing);
            }
        }

        /// <summary>Remembers the last wave that started, for the run's summary.</summary>
        public void SetWave(WaveInfo wave)
        {
            _context.Wave = wave;
        }

        /// <summary>Remembers the player's latest HP, for the run's summary.</summary>
        public void SetHealth(HealthInfo health)
        {
            _context.Health = health;
        }

        /// <summary>Advances the current state.</summary>
        public void Tick(float deltaTime)
        {
            _machine.Tick(deltaTime);
        }

        /// <summary>
        /// Slows time for a moment (see <see cref="PlayingState.StartHitStop"/>). Ignored unless playing,
        /// so it can never unfreeze a pause or Game Over.
        /// </summary>
        /// <param name="duration">Real (unscaled) seconds.</param>
        /// <param name="timeScale">Time scale meanwhile.</param>
        public void RequestHitStop(float duration, float timeScale)
        {
            if (IsPlaying)
            {
                _playing.StartHitStop(duration, timeScale);
            }
        }

        /// <summary>Advances a running hit-stop. Does nothing unless playing.</summary>
        /// <param name="unscaledDeltaTime">Real seconds since the last call.</param>
        public void TickHitStop(float unscaledDeltaTime)
        {
            if (IsPlaying)
            {
                _playing.TickHitStop(unscaledDeltaTime);
            }
        }

        /// <summary>
        /// Playing -> Paused. Ignored in any other state: before the run, in Menu, UpgradeSelect or GameOver, and
        /// when already paused (the first reason is kept).
        /// </summary>
        /// <param name="reason">Why the run pauses. <see cref="Core.Events.PauseReason.None"/> is ignored.</param>
        public void Pause(PauseReason reason)
        {
            if (IsPlaying && reason != PauseReason.None)
            {
                EnterPaused(reason);
            }
        }

        /// <summary>
        /// Paused -> Playing, keeping the run (score, clock, waves), or UpgradeSelect if upgrades were offered
        /// while paused. Ignored in any other state.
        /// </summary>
        public void Resume()
        {
            if (IsPaused)
            {
                IState next = _isUpgradeWaiting ? _upgradeSelect : (IState)_playing;
                _isUpgradeWaiting = false;
                ChangeTo(next);
            }
        }

        /// <summary>
        /// Playing -> UpgradeSelect. While Paused it waits for <see cref="Resume"/>: the frame in which the
        /// player pauses still runs to its end, and a wave can be cleared in it. Ignored in any other state.
        /// </summary>
        public void HandleUpgradesOffered()
        {
            if (IsPlaying)
            {
                ChangeTo(_upgradeSelect);
            }
            else if (IsPaused)
            {
                _isUpgradeWaiting = true;
            }
        }

        /// <summary>UpgradeSelect -> Playing, and keeps the pick for the run's summary. Ignored in any other state.</summary>
        public void HandleUpgradePicked(UpgradeInfo upgrade)
        {
            if (IsSelectingUpgrade)
            {
                _context.RecordUpgrade(upgrade);
                ChangeTo(_playing);
            }
        }

        /// <summary>
        /// Playing, Paused or UpgradeSelect -> GameOver. Ignored in any other state (e.g. a second death event).
        /// The frozen states are accepted so a death arriving in the same frame as the freeze is never lost.
        /// </summary>
        public void HandlePlayerDied()
        {
            if (IsRunInProgress)
            {
                ChangeTo(_gameOver);
            }
        }

        /// <summary>
        /// Playing, Paused or UpgradeSelect -> GameOver as a win. Ignored in any other state, so the first call
        /// decides the outcome. <see cref="RunOutcomeLatch"/> settles a death and a win in the same frame before.
        /// </summary>
        public void HandleAllWavesCleared()
        {
            if (IsRunInProgress)
            {
                _context.Won = true;
                ChangeTo(_gameOver);
            }
        }

        /// <summary>Exits the current state (restoring time scale 1). Call before reloading or leaving the scene.</summary>
        public void Shutdown()
        {
            ChangeTo(null);
        }

        private void EnterPaused(PauseReason reason)
        {
            _machine.ChangeState(_paused);
            SetPauseReason(reason);
        }

        // Every transition except into Paused goes through here, so leaving Paused always reports None.
        private void ChangeTo(IState next)
        {
            _machine.ChangeState(next);
            SetPauseReason(PauseReason.None);
        }

        private void SetPauseReason(PauseReason reason)
        {
            if (PauseReason == reason)
            {
                return;
            }

            PauseReason = reason;
            PauseChanged?.Invoke(reason);
        }

        private GamePhase ToPhase(IState state)
        {
            if (state == null)
            {
                return GamePhase.None;
            }

            if (state == _menu)
            {
                return GamePhase.Menu;
            }

            if (state == _playing)
            {
                return GamePhase.Playing;
            }

            if (state == _upgradeSelect)
            {
                return GamePhase.UpgradeSelect;
            }

            return state == _paused ? GamePhase.Paused : GamePhase.GameOver;
        }

        private void OnStateChanged(IState previous, IState current)
        {
            PhaseChanged?.Invoke(ToPhase(current));
        }

        private void OnRunEnded(RunSummary summary)
        {
            RunEnded?.Invoke(summary);
        }
    }
}
