namespace Game.Services.Audio
{
    /// <summary>Every music track. The file name is <c>music_</c> plus the id in lower case.</summary>
    /// <remarks>Saved as numbers in the sound library: add new ids at the end, never renumber.</remarks>
    public enum MusicTrack
    {
        /// <summary>Silence.</summary>
        None = 0,

        /// <summary>Main menu.</summary>
        Menu = 1,

        /// <summary>Normal waves.</summary>
        Battle = 2,

        /// <summary>Boss wave.</summary>
        Boss = 3,
    }
}
