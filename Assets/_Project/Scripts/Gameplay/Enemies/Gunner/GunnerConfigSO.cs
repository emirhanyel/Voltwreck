using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Gunner-only tuning, referenced by the Gunner prefab's <see cref="GunnerMotor"/> and
    /// <see cref="GunnerShooter"/>. Shared values (HP, move speed, acceleration, contact damage,
    /// score) stay in the <see cref="EnemyDefinitionSO"/>.
    /// </summary>
    /// <remarks>
    /// Kept apart from EnemyDefinitionSO so other enemy types don't carry unused gunner fields, and
    /// each new behaviour brings its own config instead of growing the shared definition.
    /// </remarks>
    [CreateAssetMenu(fileName = "GunnerConfig", menuName = "Voltwreck/Gunner Config")]
    public sealed class GunnerConfigSO : ScriptableObject
    {
        [Header("Distance band")]
        [Tooltip("Closer than this to the player, the Gunner backs away.")]
        [SerializeField, Min(0f)] private float _minDistance = 4f;

        [Tooltip("Farther than this from the player, the Gunner approaches.")]
        [SerializeField, Min(0f)] private float _maxDistance = 7f;

        [Header("Strafe")]
        [Tooltip("Strafe speed inside the band, as a fraction of the definition's move speed.")]
        [SerializeField, Range(0f, 1f)] private float _strafeSpeedFactor = 0.5f;

        [Tooltip("Shortest seconds before the strafe direction flips.")]
        [SerializeField, Min(0.1f)] private float _strafeFlipMinSeconds = 1.5f;

        [Tooltip("Longest seconds before the strafe direction flips.")]
        [SerializeField, Min(0.1f)] private float _strafeFlipMaxSeconds = 3.5f;

        [Header("Firing")]
        [Tooltip("Starts a wind-up only when the player is at most this far away.")]
        [SerializeField, Min(0f)] private float _fireRange = 8f;

        [Tooltip("Seconds from a shot until the next wind-up may start.")]
        [SerializeField, Min(0f)] private float _fireCooldown = 1.8f;

        [Tooltip("Telegraph seconds before each shot, so the player can react.")]
        [SerializeField, Min(0f)] private float _windUpSeconds = 0.4f;

        [Tooltip("Seconds after spawning before the first wind-up may start.")]
        [SerializeField, Min(0f)] private float _spawnGraceSeconds = 1f;

        [Tooltip("Radius of the shot used to check the line of fire. Keep it equal to the EnemyBullet prefab's Projectile radius (Voltwreck > Enemies > Set Up Navigation copies it).")]
        [SerializeField, Min(0.01f)] private float _lineOfFireRadius = 0.15f;

        [Header("Projectile")]
        [Tooltip("Enemy bullet speed in world units per second.")]
        [SerializeField, Min(0.1f)] private float _projectileSpeed = 8f;

        [Tooltip("Damage dealt to the player per bullet.")]
        [SerializeField, Min(0f)] private float _projectileDamage = 10f;

        [Tooltip("Seconds before an enemy bullet that hit nothing disappears.")]
        [SerializeField, Min(0.1f)] private float _projectileLifetime = 2.5f;

        public float MinDistance => _minDistance;
        public float MaxDistance => _maxDistance;
        public float StrafeSpeedFactor => _strafeSpeedFactor;
        public float StrafeFlipMinSeconds => _strafeFlipMinSeconds;
        public float StrafeFlipMaxSeconds => _strafeFlipMaxSeconds;
        public float FireRange => _fireRange;
        public float FireCooldown => _fireCooldown;
        public float WindUpSeconds => _windUpSeconds;
        public float SpawnGraceSeconds => _spawnGraceSeconds;
        public float LineOfFireRadius => _lineOfFireRadius;
        public float ProjectileSpeed => _projectileSpeed;
        public float ProjectileDamage => _projectileDamage;
        public float ProjectileLifetime => _projectileLifetime;

        /// <summary>A fresh fire controller with this config's timings.</summary>
        public GunnerFireController CreateFireController()
        {
            return new GunnerFireController(_fireCooldown, _windUpSeconds, _spawnGraceSeconds);
        }

        // Editor-only: keeps the ranges consistent while tuning in the Inspector.
        private void OnValidate()
        {
            _maxDistance = Mathf.Max(_maxDistance, _minDistance);
            _strafeFlipMaxSeconds = Mathf.Max(_strafeFlipMaxSeconds, _strafeFlipMinSeconds);
        }
    }
}
