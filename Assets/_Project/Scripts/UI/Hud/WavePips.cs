namespace Game.UI.Hud
{
    /// <summary>Pure rules of the wave progress diamonds.</summary>
    public static class WavePips
    {
        /// <summary>Whether the pip at an index is filled: its wave has started.</summary>
        /// <param name="index">0-based pip.</param>
        /// <param name="waveNumber">Current wave, 1-based; 0 before the first.</param>
        public static bool IsReached(int index, int waveNumber)
        {
            return index < waveNumber;
        }
    }
}
