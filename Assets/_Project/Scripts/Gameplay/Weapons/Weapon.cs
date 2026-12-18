using System;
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

        private readonly FireCooldown _cooldown = new FireCooldown();
        private WeaponStats _stats;

        /// <summary>Raised once per shot, e.g. for the muzzle flash.</summary>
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
            Projectile projectile = _pool.Get();
            projectile.Launch(
                _muzzle.position,
                _muzzle.right,
                _stats.ProjectileSpeed.Value,
                _stats.ProjectileLifetime.Value,
                _stats.Damage.Value);
            Fired?.Invoke();
        }
    }
}
