using Game.Core.Collections;
using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>
    /// Leaves a fading scorch mark on the floor where an enemy dies, at most
    /// <see cref="GameFeelConfigSO.MaxDecals"/> at a time; beyond that the oldest is recycled.
    /// </summary>
    /// <remarks>
    /// Give it its own <see cref="SpriteEffectPool"/>. Every decal lives equally long, so the oldest in
    /// the ring is always the first to expire. Expired decals are already back in the pool, so they must
    /// leave the ring before the pool is used again: otherwise a reused decal would be in the ring twice.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ScorchDecals : MonoBehaviour
    {
        [SerializeField] private GameFeelConfigSO _config;
        [SerializeField] private SpriteEffectPool _pool;
        [SerializeField] private SpriteEffectDefinitionSO _scorch;

        [Header("Listens to")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;

        private RingBuffer<SpriteEffect> _active;

        private void Awake()
        {
            if (_config == null || _pool == null || _scorch == null || _enemyKilled == null)
            {
                Debug.LogError($"{nameof(ScorchDecals)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _active = new RingBuffer<SpriteEffect>(_config.MaxDecals);
        }

        private void OnEnable()
        {
            _enemyKilled.OnEventRaised += OnEnemyKilled;
        }

        private void OnDisable()
        {
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            while (_active.Count > 0 && !_active.Peek().IsPlaying)
            {
                _active.Dequeue();
            }

            if (_active.IsFull)
            {
                _active.Dequeue().Stop();
            }

            _active.Enqueue(_pool.Play(_scorch, info.Position));
        }
    }
}
