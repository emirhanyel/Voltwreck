using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel carrying a bool, e.g. whether something is currently blocked.
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "BoolEventChannel", menuName = "Voltwreck/Events/Bool Event Channel")]
    public sealed class BoolEventChannelSO : EventChannelSO<bool>
    {
    }
}
