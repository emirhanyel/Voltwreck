using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// Asks the scene's <see cref="Waves.WaveSpawner"/> for an extra enemy. Lets the pooled boss summon without
    /// referencing scene pools, which a prefab can't do.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemySummonChannel", menuName = "Voltwreck/Events/Enemy Summon Channel")]
    public sealed class EnemySummonEventChannelSO : EventChannelSO<EnemySummonRequest>
    {
    }
}
