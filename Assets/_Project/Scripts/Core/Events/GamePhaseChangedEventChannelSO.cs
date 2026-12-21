using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised each time the game flow enters a new <see cref="GamePhase"/>.
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "GamePhaseChangedChannel", menuName = "Voltwreck/Events/Game Phase Changed Channel")]
    public sealed class GamePhaseChangedEventChannelSO : EventChannelSO<GamePhase>
    {
    }
}
