using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel carrying an int, e.g. "score changed" or "kills changed".
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "IntEventChannel", menuName = "Voltwreck/Events/Int Event Channel")]
    public sealed class IntEventChannelSO : EventChannelSO<int>
    {
    }
}
