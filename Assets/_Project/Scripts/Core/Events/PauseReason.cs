namespace Game.Core.Events
{
    /// <summary>Why the run is paused, so the UI can pick its message. <see cref="None"/> means not paused.</summary>
    public enum PauseReason
    {
        /// <summary>Not paused.</summary>
        None = 0,

        /// <summary>The first run of the session waits for a click (which also gives the WebGL canvas keyboard focus).</summary>
        FirstStart = 1,

        /// <summary>The app lost focus or went to the background.</summary>
        FocusLost = 2,

        /// <summary>The player asked for it, e.g. with the Android back button.</summary>
        UserRequested = 3,
    }
}
