namespace Game.Gameplay.Effects
{
    /// <summary>Scale and opacity of a sprite effect over its life. Pure, so it can be unit tested.</summary>
    public static class SpriteEffectMath
    {
        /// <summary>Scale after <paramref name="elapsed"/> seconds. Eases out: fast at first, like a blast.</summary>
        public static float Scale(float elapsed, float duration, float start, float end)
        {
            float remaining = 1f - Progress(elapsed, duration);
            return end + (start - end) * remaining * remaining;
        }

        /// <summary>Part (0..1) of the way flown after <paramref name="elapsed"/> seconds, with the same ease-out.</summary>
        public static float Travel(float elapsed, float duration)
        {
            return Scale(elapsed, duration, 0f, 1f);
        }

        /// <summary>Opacity (0..1) after <paramref name="elapsed"/> seconds: 1 while holding, then a linear fade.</summary>
        public static float Alpha(float elapsed, float hold, float fade)
        {
            return elapsed < hold ? 1f : 1f - Progress(elapsed - hold, fade);
        }

        private static float Progress(float elapsed, float duration)
        {
            if (!(duration > 0f) || elapsed >= duration)
            {
                return 1f;
            }

            return elapsed > 0f ? elapsed / duration : 0f;
        }
    }
}
