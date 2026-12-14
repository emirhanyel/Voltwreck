using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised once when a run ends, with its <see cref="RunSummary"/>. Lives in Core so the
    /// Game Over UI (and later Services) can listen without referencing Gameplay.
    /// </summary>
    [CreateAssetMenu(fileName = "RunEndedChannel", menuName = "Voltwreck/Events/Run Ended Channel")]
    public sealed class RunEndedEventChannelSO : EventChannelSO<RunSummary>
    {
    }
}
