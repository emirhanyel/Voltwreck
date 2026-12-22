using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Raised once, in the frame the boss dies. The run is won from then on.</summary>
    [CreateAssetMenu(fileName = "BossDefeatedChannel", menuName = "Voltwreck/Events/Boss Defeated Channel")]
    public sealed class BossDefeatedEventChannelSO : EventChannelSO<BossDefeatedInfo>
    {
    }
}
