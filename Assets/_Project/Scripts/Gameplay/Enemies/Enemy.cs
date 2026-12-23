using System;
using Game.Core.Events;
using Game.Gameplay.Combat;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Composition root of a pooled enemy: builds its stats from the definition once, wires the
    /// components, resets them on each <see cref="Spawn"/>, and on death raises the kill event and
    /// returns to the pool.
    /// </summary>
    /// <remarks>
    /// What the enemy does (chase, keep distance and shoot, ...) comes from the
    /// <see cref="IEnemyBehaviour"/> components on the same GameObject. They are found once in
    /// <see cref="Initialize"/> (Unity can't serialize interface fields), so a new enemy type is a new
    /// combination of components on a prefab, with no change here.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Enemy : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private ContactDamage _contactDamage;
        [SerializeField] private HitFlash _hitFlash;

        [Tooltip("Raised on death with the position and score value.")]
        [SerializeField] private EnemyKilledEventChannelSO _killedChannel;

        private EnemyDefinitionSO _definition;
        private IObjectPool<Enemy> _pool;
        private Rigidbody2D _body;
        private IEnemyBehaviour[] _behaviours;
        private bool _isAlive;

        /// <summary>
        /// Raised once per life on death, after the kill channel and before the behaviours reset and it returns to
        /// its pool. Pooled: unsubscribe when it is raised.
        /// </summary>
        public event Action<Enemy> Died;

        /// <summary>Runtime stats, or null before <see cref="Initialize"/>.</summary>
        public EnemyStats Stats { get; private set; }

        /// <summary>The definition this enemy was built from.</summary>
        public EnemyDefinitionSO Definition => _definition;

        /// <summary>
        /// One-time setup, called by <see cref="EnemyPool"/> right after instantiation.
        /// The pool owns the definition, so the prefab can't disagree with it.
        /// </summary>
        public void Initialize(EnemyDefinitionSO definition, IObjectPool<Enemy> pool)
        {
            if (_health == null || _contactDamage == null)
            {
                Debug.LogError($"{nameof(Enemy)} on '{name}' has unassigned references.", this);
                return;
            }

            _definition = definition;
            _pool = pool;
            _body = GetComponent<Rigidbody2D>();
            Stats = EnemyStats.FromDefinition(definition);

            _health.Initialize(Stats.MaxHealth);
            _health.Died -= OnDied;
            _health.Died += OnDied;

            // One-time array, cached for the enemy's whole pooled lifetime.
            _behaviours = GetComponents<IEnemyBehaviour>();
            if (_behaviours.Length == 0)
            {
                Debug.LogWarning($"{nameof(Enemy)} on '{name}' has no {nameof(IEnemyBehaviour)} component; it will stand still.", this);
            }

            for (int i = 0; i < _behaviours.Length; i++)
            {
                _behaviours[i].Initialize(Stats);
            }
        }

        /// <summary>
        /// Makes a freshly taken enemy ready to fight. The pool has already placed and activated it.
        /// </summary>
        public void Spawn(Transform target)
        {
            if (Stats == null)
            {
                return;
            }

            _health.ResetToFull();
            _contactDamage.Configure(Stats.ContactDamage.Value, _definition.ContactDamageCooldown);
            if (_hitFlash != null)
            {
                _hitFlash.ResetFlash();
            }

            for (int i = 0; i < _behaviours.Length; i++)
            {
                _behaviours[i].OnSpawn(target);
            }

            _isAlive = true;
        }

        /// <summary>Kills it through the normal death path (kill event, explosion, pool). Ignored when not alive.</summary>
        public void Kill()
        {
            if (_isAlive)
            {
                _health.TakeDamage(_health.Model.Current);
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Died -= OnDied;
            }
        }

        private void OnDied()
        {
            // Guard: the pool throws on double release (debug builds).
            if (!_isAlive)
            {
                return;
            }

            _isAlive = false;
            if (_killedChannel != null)
            {
                _killedChannel.Raise(new EnemyKilledInfo(_body.position, _definition.ScoreValue, _definition.ShardColor));
            }

            Died?.Invoke(this);

            for (int i = 0; i < _behaviours.Length; i++)
            {
                _behaviours[i].OnDespawn();
            }

            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _health = GetComponent<Health>();
            _contactDamage = GetComponent<ContactDamage>();
            _hitFlash = GetComponent<HitFlash>();
        }
    }
}
