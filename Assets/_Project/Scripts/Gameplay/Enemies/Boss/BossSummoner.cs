using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// Summons enemies for the boss through a channel, keeps track of the living ones, and kills them when the
    /// boss dies.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BossSummoner : MonoBehaviour, IEnemyBehaviour
    {
        [SerializeField] private BossConfigSO _config;

        [Tooltip("Listened to by the scene's WaveSpawner.")]
        [SerializeField] private EnemySummonEventChannelSO _summonRequested;

        private readonly List<Enemy> _living = new List<Enemy>();
        private Action<Enemy> _onSpawned;
        private Action<Enemy> _onDied;

        /// <summary>Summons alive now.</summary>
        public int LivingCount => _living.Count;

        /// <summary>Whether at least one more summon fits under the cap.</summary>
        public bool HasRoom => SummonCap.Allowed(_living.Count, _config.MaxLivingSummons, 1) > 0;

        public void Initialize(EnemyStats stats)
        {
            // Cached: a method passed as a delegate allocates every time.
            _onSpawned = OnSummonSpawned;
            _onDied = OnSummonDied;
            if (_config == null || _summonRequested == null)
            {
                Debug.LogError($"{nameof(BossSummoner)} on '{name}' has unassigned references.", this);
            }
        }

        public void OnSpawn(Transform target)
        {
        }

        public void OnDespawn()
        {
            // Backwards, because every death removes its enemy from the list.
            for (int i = _living.Count - 1; i >= 0; i--)
            {
                _living[i].Kill();
            }
        }

        /// <summary>Summons up to <paramref name="count"/> enemies, as many as fit under the cap.</summary>
        public void Summon(EnemyDefinitionSO definition, int count)
        {
            int allowed = SummonCap.Allowed(_living.Count, _config.MaxLivingSummons, count);
            for (int i = 0; i < allowed; i++)
            {
                _summonRequested.Raise(new EnemySummonRequest(definition, _onSpawned));
            }
        }

        private void OnSummonSpawned(Enemy enemy)
        {
            _living.Add(enemy);
            enemy.Died += _onDied;
        }

        // Unsubscribes too: the pool gives the same object to later, unrelated spawns.
        private void OnSummonDied(Enemy enemy)
        {
            enemy.Died -= _onDied;
            _living.Remove(enemy);
        }
    }
}
