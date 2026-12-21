using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel carrying a float, e.g. a screen position along one axis.
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "FloatEventChannel", menuName = "Voltwreck/Events/Float Event Channel")]
    public sealed class FloatEventChannelSO : EventChannelSO<float>
    {
    }
}
