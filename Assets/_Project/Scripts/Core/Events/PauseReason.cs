namespace Game.Core.Events
{
    /// <summary>Why the run is paused, so the UI can pick its message. <see cref="None"/> means not paused.</summary>
    public enum PauseReason
    {
        /// <summary>Not paused.</summary>
        None = 0,

        /// <summary>The app lost focus or went to the background.</summary>
        FocusLost = 1,

        /// <summary>The player asked for it, with the pause button or Android back.</summary>
        UserRequested = 2,
    }
}
