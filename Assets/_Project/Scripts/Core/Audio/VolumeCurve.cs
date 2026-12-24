namespace Game.Core.Audio
{
    /// <summary>
    /// The one place that turns a volume slider into an audio level. Loudness is heard roughly logarithmically, so a
    /// linear slider would do most of its work near 0; squaring makes half the slider sound like about half.
    /// </summary>
    public static class VolumeCurve
    {
        /// <summary>The level for a slider position: its square, so 0.5 gives 0.25.</summary>
        /// <param name="slider">Slider position from 0 to 1. Values outside are clamped; NaN gives 0.</param>
        public static float ToLevel(float slider)
        {
            if (!(slider > 0f))
            {
                return 0f;
            }

            return slider < 1f ? slider * slider : 1f;
        }
    }
}
