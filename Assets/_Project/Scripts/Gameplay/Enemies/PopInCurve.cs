namespace Game.Gameplay.Enemies
{
    /// <summary>Scale of a spawn pop-in: grows fast, goes slightly past full size, and settles at exactly 1.</summary>
    public static class PopInCurve
    {
        // The usual "ease out back" constant: about 10% past the end.
        private const float Overshoot = 1.70158f;

        /// <summary>Scale factor after <paramref name="elapsed"/> of <paramref name="duration"/> seconds.</summary>
        /// <param name="startScale">Factor at the start, 0..1.</param>
        public static float Scale(float elapsed, float duration, float startScale)
        {
            if (!(duration > 0f) || elapsed >= duration)
            {
                return 1f;
            }

            float left = elapsed > 0f ? elapsed / duration - 1f : -1f; // -1 at the start, 0 at the end
            float eased = 1f + left * left * ((Overshoot + 1f) * left + Overshoot);
            return startScale + (1f - startScale) * eased;
        }
    }
}
