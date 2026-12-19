using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel raised when the aiming finger is pressed, dragged or lifted.
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "AimTouchChannel", menuName = "Voltwreck/Events/Aim Touch Event Channel")]
    public sealed class AimTouchEventChannelSO : EventChannelSO<AimTouchInfo>
    {
    }
}
