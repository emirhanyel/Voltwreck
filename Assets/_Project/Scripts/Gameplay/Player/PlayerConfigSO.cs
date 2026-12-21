using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>
    /// Designer-tuned base values for the player. Read once at spawn to build <see cref="PlayerStats"/>;
    /// upgrades then modify the runtime stats, never this asset.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Voltwreck/Player Config")]
    public sealed class PlayerConfigSO : ScriptableObject
    {
        [Header("Health")]
        [Tooltip("Hit points at spawn.")]
        [SerializeField, Min(1f)] private float _maxHealth = 100f;

        [Header("Movement")]
        [Tooltip("World units per second at full stick / key input.")]
        [SerializeField, Min(0f)] private float _moveSpeed = 6f;

        [Header("Weapon")]
        [Tooltip("Shots per second while firing.")]
        [SerializeField, Min(0f)] private float _fireRate = 6f;

        [Tooltip("Projectile speed in world units per second.")]
        [SerializeField, Min(0f)] private float _projectileSpeed = 18f;

        [Tooltip("Seconds before a projectile that hit nothing returns to the pool.")]
        [SerializeField, Min(0f)] private float _projectileLifetime = 1.5f;

        [Tooltip("Damage dealt per projectile hit.")]
        [SerializeField, Min(0f)] private float _damage = 10f;

        [Tooltip("Degrees between neighbouring projectiles once Multishot adds more than one.")]
        [SerializeField, Range(0f, 45f)] private float _multishotSpread = 6f;

        [Header("Aim")]
        [Tooltip("Aim / move stick magnitude (0..1) below which a stick counts as idle.")]
        [SerializeField, Range(0f, 1f)] private float _aimDeadzone = 0.2f;

        [Tooltip("Aim stick magnitude (0..1) at or above which the weapon fires automatically.")]
        [SerializeField, Range(0f, 1f)] private float _autoFireThreshold = 0.5f;

        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public float FireRate => _fireRate;
        public float ProjectileSpeed => _projectileSpeed;
        public float ProjectileLifetime => _projectileLifetime;
        public float Damage => _damage;
        public float MultishotSpread => _multishotSpread;
        public float AimDeadzone => _aimDeadzone;
        public float AutoFireThreshold => _autoFireThreshold;
    }
}
