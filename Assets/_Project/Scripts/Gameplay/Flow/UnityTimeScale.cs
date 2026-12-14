using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Flow
{
    /// <summary>
    /// <see cref="ITimeScale"/> over Unity's global <c>Time.timeScale</c>. At 0, <c>Time.deltaTime</c>
    /// is 0 and physics stops, but Update still runs and UI (which uses unscaled time) keeps working.
    /// </summary>
    public sealed class UnityTimeScale : ITimeScale
    {
        /// <inheritdoc />
        public float Value
        {
            get => Time.timeScale;
            set => Time.timeScale = value > 0f ? value : 0f;
        }
    }
}
