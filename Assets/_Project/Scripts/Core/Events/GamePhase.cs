namespace Game.Core.Events
{
    /// <summary>The top-level state of the game, for UI and systems that must not reference the game flow.</summary>
    public enum GamePhase
    {
        /// <summary>Not started yet, or shutting down before a scene reload.</summary>
        None = 0,

        /// <summary>The main menu is open over a fresh, frozen run.</summary>
        Menu = 1,

        /// <summary>A run is in progress.</summary>
        Playing = 2,

        /// <summary>The run is on hold; see <see cref="PauseReason"/> for why.</summary>
        Paused = 3,

        /// <summary>The run ended, lost or won; see <see cref="RunSummary"/>.</summary>
        GameOver = 4,

        /// <summary>Between waves: the run is frozen while the player picks an upgrade.</summary>
        UpgradeSelect = 5,
    }
}
