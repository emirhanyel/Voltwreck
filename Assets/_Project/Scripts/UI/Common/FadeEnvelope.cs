namespace Game.UI.Common
{
    /// <summary>Alpha over time: fades in, holds, fades out. Durations in seconds; negative ones count as 0.</summary>
    public readonly struct FadeEnvelope
    {
        private readonly float _fadeIn;
        private readonly float _hold;
        private readonly float _fadeOut;

        /// <summary>Creates the envelope.</summary>
        public FadeEnvelope(float fadeIn, float hold, float fadeOut)
        {
            _fadeIn = fadeIn > 0f ? fadeIn : 0f;
            _hold = hold > 0f ? hold : 0f;
            _fadeOut = fadeOut > 0f ? fadeOut : 0f;
        }

        /// <summary>Total length.</summary>
        public float Duration => _fadeIn + _hold + _fadeOut;

        /// <summary>Alpha (0..1) at a time since the start. 0 before the start and from the end on.</summary>
        public float Evaluate(float time)
        {
            if (time < 0f || time >= Duration)
            {
                return 0f;
            }

            if (time < _fadeIn)
            {
                return time / _fadeIn;
            }

            float fading = time - _fadeIn - _hold;
            return fading <= 0f ? 1f : 1f - fading / _fadeOut;
        }
    }
}
