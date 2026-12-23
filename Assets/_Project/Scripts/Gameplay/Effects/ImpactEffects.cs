using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>Plays a spark where a projectile hits and an explosion with flying pieces where an enemy dies.</summary>
    [DisallowMultipleComponent]
    public sealed class ImpactEffects : MonoBehaviour
    {
        [SerializeField] private SpriteEffectPool _pool;
        [SerializeField] private SpriteEffectDefinitionSO _hitSpark;
        [SerializeField] private SpriteEffectDefinitionSO _explosion;

        [Tooltip("Optional. Pieces that fly out of an explosion, in the enemy's color.")]
        [SerializeField] private ShardBurstSO _shards;

        [Header("Listens to")]
        [SerializeField] private ProjectileHitEventChannelSO _projectileHit;
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;

        private void Awake()
        {
            if (_pool == null || _hitSpark == null || _explosion == null || _projectileHit == null || _enemyKilled == null)
            {
                Debug.LogError($"{nameof(ImpactEffects)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _projectileHit.OnEventRaised += OnProjectileHit;
            _enemyKilled.OnEventRaised += OnEnemyKilled;
        }

        private void OnDisable()
        {
            if (_projectileHit != null)
            {
                _projectileHit.OnEventRaised -= OnProjectileHit;
            }

            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }
        }

        private void OnProjectileHit(ProjectileHitInfo info)
        {
            _pool.Play(_hitSpark, info.Position);
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            _pool.Play(_explosion, info.Position);
            if (_shards != null)
            {
                _pool.PlayBurst(_shards, info.Position, info.ShardColor);
            }
        }
    }
}
