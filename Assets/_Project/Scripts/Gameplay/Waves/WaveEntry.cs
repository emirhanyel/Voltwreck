using System;
using Game.Gameplay.Enemies;
using UnityEngine;

namespace Game.Gameplay.Waves
{
    /// <summary>One line of a wave: spawn <see cref="Count"/> enemies of type <see cref="Enemy"/>.</summary>
    /// <remarks>
    /// [Serializable] lets Unity show and save it inline in a <see cref="WaveDefinitionSO"/>'s list.
    /// </remarks>
    [Serializable]
    public struct WaveEntry
    {
        [Tooltip("Enemy type to spawn.")]
        [SerializeField] private EnemyDefinitionSO _enemy;

        [Tooltip("How many of this type the wave spawns.")]
        [SerializeField, Min(0)] private int _count;

        /// <summary>Creates an entry (for code and tests; designers edit entries in the Inspector).</summary>
        public WaveEntry(EnemyDefinitionSO enemy, int count)
        {
            _enemy = enemy;
            _count = count;
        }

        /// <summary>Enemy type to spawn.</summary>
        public EnemyDefinitionSO Enemy => _enemy;

        /// <summary>How many of this type the wave spawns.</summary>
        public int Count => _count;
    }
}
