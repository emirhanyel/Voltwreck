namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="WaveChangedEventChannelSO"/>: which wave just started, out of how many.
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct WaveInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="number">The wave that started, 1-based (1 = first wave).</param>
        /// <param name="total">Number of waves in the run.</param>
        public WaveInfo(int number, int total)
        {
            Number = number;
            Total = total;
        }

        /// <summary>The wave that started, 1-based.</summary>
        public int Number { get; }

        /// <summary>Number of waves in the run.</summary>
        public int Total { get; }
    }
}
