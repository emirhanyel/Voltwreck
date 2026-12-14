using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised each time a wave starts, with its <see cref="WaveInfo"/>. Lives in Core so the HUD
    /// can listen without referencing Gameplay.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveChangedChannel", menuName = "Voltwreck/Events/Wave Changed Channel")]
    public sealed class WaveChangedEventChannelSO : EventChannelSO<WaveInfo>
    {
    }
}
