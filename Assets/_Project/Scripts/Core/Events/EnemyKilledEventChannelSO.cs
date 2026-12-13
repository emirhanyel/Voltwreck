using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised once each time an enemy dies. Lives in Core so UI (score) and Services (analytics)
    /// can listen without referencing Gameplay.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyKilledChannel", menuName = "Voltwreck/Events/Enemy Killed Channel")]
    public sealed class EnemyKilledEventChannelSO : EventChannelSO<EnemyKilledInfo>
    {
    }
}
