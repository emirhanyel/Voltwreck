namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="HealthChangedEventChannelSO"/>: a character's HP, for UI that must not
    /// reference gameplay types.
    /// </summary>
    /// <remarks>A struct, so raising the channel does not allocate or box.</remarks>
    public readonly struct HealthInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="current">Current HP.</param>
        /// <param name="max">Maximum HP.</param>
        public HealthInfo(float current, float max)
        {
            Current = current;
            Max = max;
        }

        /// <summary>Current HP.</summary>
        public float Current { get; }

        /// <summary>Maximum HP.</summary>
        public float Max { get; }

        /// <summary>Current / Max clamped to [0, 1]; 0 when Max is not positive.</summary>
        public float Normalized
        {
            get
            {
                if (!(Max > 0f))
                {
                    return 0f;
                }

                float ratio = Current / Max;
                return ratio < 0f ? 0f : ratio > 1f ? 1f : ratio;
            }
        }
    }
}
