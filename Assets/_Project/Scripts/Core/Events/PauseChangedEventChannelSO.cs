using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel raised when the run is paused or resumed, carrying the <see cref="PauseReason"/>
    /// (<see cref="PauseReason.None"/> when it resumes). See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "PauseChangedEventChannel", menuName = "Voltwreck/Events/Pause Changed Event Channel")]
    public sealed class PauseChangedEventChannelSO : EventChannelSO<PauseReason>
    {
    }
}
