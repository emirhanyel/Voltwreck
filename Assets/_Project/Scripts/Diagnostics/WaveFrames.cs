namespace Game.Diagnostics
{
    /// <summary>One wave's part of a <see cref="FrameLog"/>.</summary>
    public struct WaveFrames
    {
        /// <summary>The wave, 1-based.</summary>
        public int Number { get; internal set; }

        /// <summary>Index of the wave's first frame.</summary>
        public int Start { get; internal set; }

        /// <summary>How many frames it has.</summary>
        public int Count { get; internal set; }

        /// <summary>The most enemies alive in one frame.</summary>
        public int PeakEnemies { get; internal set; }

        /// <summary>The most projectiles in flight in one frame.</summary>
        public int PeakProjectiles { get; internal set; }
    }
}
