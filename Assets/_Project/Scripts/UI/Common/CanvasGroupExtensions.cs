using UnityEngine;

namespace Game.UI.Common
{
    /// <summary>Helpers for <see cref="CanvasGroup"/>.</summary>
    public static class CanvasGroupExtensions
    {
        /// <summary>
        /// Shows or hides a whole panel. Unlike SetActive, components on it stay enabled and subscribed.
        /// </summary>
        public static void SetShown(this CanvasGroup group, bool shown)
        {
            group.alpha = shown ? 1f : 0f;
            group.interactable = shown;
            group.blocksRaycasts = shown;
        }
    }
}
