using Game.Gameplay.Pooling;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Scene-level pool of one enemy type, instantiating the definition's prefab.</summary>
    [DisallowMultipleComponent]
    public sealed class EnemyPool : ComponentPool<Enemy>
    {
        [SerializeField] private EnemyDefinitionSO _definition;

        private Vector2 _pendingPosition;
        private bool _hasPendingPosition;

        /// <summary>The enemy type this pool spawns.</summary>
        public EnemyDefinitionSO Definition => _definition;

        protected override Enemy Prefab => _definition != null ? _definition.Prefab : null;

        /// <summary>Takes an enemy, places it at <paramref name="position"/>, and starts its behaviours on <paramref name="target"/>.</summary>
        public Enemy Spawn(Vector2 position, Transform target)
        {
            _pendingPosition = position;
            _hasPendingPosition = true;
            Enemy enemy = Get();
            _hasPendingPosition = false;

            enemy.Spawn(target);
            return enemy;
        }

        protected override void OnCreated(Enemy instance)
        {
            instance.Initialize(_definition, Pool);
        }

        protected override void OnTakeFromPool(Enemy instance)
        {
            // Move while still inactive: on activation the Rigidbody2D is created at the new pose,
            // so it doesn't sweep across the arena or interpolate from the old spot for a frame.
            if (_hasPendingPosition)
            {
                Transform t = instance.transform;
                t.position = new Vector3(_pendingPosition.x, _pendingPosition.y, t.position.z);
            }

            base.OnTakeFromPool(instance);
        }
    }
}
