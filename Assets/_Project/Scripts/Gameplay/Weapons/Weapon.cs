using System;
using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Fires pooled projectiles from a muzzle at the rate given by <see cref="WeaponStats.FireRate"/>.
    /// Driven by its owner through <see cref="Tick"/>, so the player and (later) enemies can share it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Weapon : MonoBehaviour
    {
        [Tooltip("Spawn point. Projectiles fly along its +X axis.")]
        [SerializeField] private Transform _muzzle;

        [SerializeField] private ProjectilePool _pool;

        [Tooltip("Walls the muzzle must not shoot through when it pokes past them (the Wall layer).")]
        [SerializeField] private LayerMask _wallMask;

        [Tooltip("Optional. Raised once per shot, however many projectiles it has, for the sound.")]
        [SerializeField] private VoidEventChannelSO _firedChannel;

        private readonly FireCooldown _cooldown = new FireCooldown();
        private WeaponStats _stats;

        /// <summary>Raised once per shot, however many projectiles it has, e.g. for the muzzle flash.</summary>
        public event Action Fired;

        public void Initialize(WeaponStats stats)
        {
            _stats = stats;
            _cooldown.Reset();
        }

        /// <summary>Advances the cooldown and fires the shots due this frame.</summary>
        public void Tick(float deltaTime, bool triggerHeld)
        {
            if (_stats == null)
            {
                return;
            }

            int shots = _cooldown.Tick(deltaTime, triggerHeld, _stats.FireRate.Value);
            for (int i = 0; i < shots; i++)
            {
                Fire();
            }
        }

        private void Fire()
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(_stats.ProjectileCount.Value));
            int pierce = Mathf.RoundToInt(_stats.Pierce.Value);

            // This object is the pivot at the body's center.
            Vector2 origin = MuzzleOrigin.Resolve(transform.position, _muzzle, _wallMask);
            for (int i = 0; i < count; i++)
            {
                Projectile projectile = _pool.Get();
                projectile.Launch(
                    origin,
                    SpreadPattern.Direction(_muzzle.right, i, count, _stats.MultishotSpread),
                    _stats.ProjectileSpeed.Value,
                    _stats.ProjectileLifetime.Value,
                    _stats.Damage.Value,
                    pierce);
            }

            Fired?.Invoke();
            if (_firedChannel != null)
            {
                _firedChannel.Raise();
            }
        }
    }
}
