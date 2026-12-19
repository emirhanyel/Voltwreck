namespace Game.Services.Display
{
    /// <summary>Does nothing. For platforms without system bars and for the Editor.</summary>
    public sealed class NullSystemBars : ISystemBars
    {
        /// <inheritdoc />
        public void Hide()
        {
        }
    }
}
