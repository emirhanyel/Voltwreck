using System;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Asks for one more enemy in the running wave. A struct, so raising it doesn't allocate.</summary>
    public readonly struct EnemySummonRequest
    {
        public EnemySummonRequest(EnemyDefinitionSO definition, Action<Enemy> onSpawned)
        {
            Definition = definition;
            OnSpawned = onSpawned;
        }

        /// <summary>The enemy type to spawn.</summary>
        public EnemyDefinitionSO Definition { get; }

        /// <summary>Called with the spawned enemy; not called if it couldn't be spawned. Pass a cached delegate.</summary>
        public Action<Enemy> OnSpawned { get; }
    }
}
