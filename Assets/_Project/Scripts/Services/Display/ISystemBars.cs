namespace Game.Services.Display
{
    /// <summary>The operating system's bars drawn over the game (Android status and navigation bars).</summary>
    public interface ISystemBars
    {
        /// <summary>Hides the bars. Safe to call repeatedly, also when they are already hidden.</summary>
        void Hide();
    }
}
