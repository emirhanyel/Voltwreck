using Game.UI.Common;
using UnityEngine;

namespace Game.UI.Menu
{
    /// <summary>
    /// Pure timing of the main menu's opening: title, then hero, then PLAY, overlapping a little. All methods take
    /// the seconds since the menu opened.
    /// </summary>
    public static class MenuOpeningTiming
    {
        private const float TitleSeconds = 0.35f;
        private const float HeroStart = 0.15f;
        private const float HeroSeconds = 0.45f;
        private const float PlayStart = 0.5f;
        private const float PlaySeconds = 0.3f;
        private const float BobSeconds = 4f;

        /// <summary>When everything is in its place.</summary>
        public const float Duration = PlayStart + PlaySeconds;

        /// <summary>How far the title has slid in, 0..1.</summary>
        public static float Title(float time)
        {
            return UiEase.OutCubic(time / TitleSeconds);
        }

        /// <summary>Scale of the hero: 0 to 1, slightly larger for a moment in between.</summary>
        public static float Hero(float time)
        {
            return UiEase.OutBack((time - HeroStart) / HeroSeconds);
        }

        /// <summary>How far PLAY has appeared, 0..1.</summary>
        public static float Play(float time)
        {
            return UiEase.OutCubic((time - PlayStart) / PlaySeconds);
        }

        /// <summary>The hero's slow up and down after the opening, -1..1. Starts at 0, so there is no jump.</summary>
        public static float Bob(float time)
        {
            return time <= Duration ? 0f : Mathf.Sin((time - Duration) / BobSeconds * 2f * Mathf.PI);
        }
    }
}
