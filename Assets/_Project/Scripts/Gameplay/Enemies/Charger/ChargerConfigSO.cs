using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Charger-only tuning, referenced by the Charger prefab's <see cref="ChargerMotor"/>. Shared values
    /// (HP, approach speed, acceleration, base contact damage, score) stay in the <see cref="EnemyDefinitionSO"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "ChargerConfig", menuName = "Voltwreck/Charger Config")]
    public sealed class ChargerConfigSO : ScriptableObject
    {
        [Header("Trigger")]
        [Tooltip("Starts a wind-up when the player is at most this far away.")]
        [SerializeField, Min(0f)] private float _triggerRange = 5f;

        [Tooltip("Seconds after spawning before the first wind-up may start.")]
        [SerializeField, Min(0f)] private float _spawnGraceSeconds = 1f;

        [Header("Wind-up")]
        [Tooltip("Telegraph seconds before each dash, so the player can step off the line.")]
        [SerializeField, Min(0f)] private float _windUpSeconds = 0.6f;

        [Header("Dash")]
        [Tooltip("Dash speed in world units per second.")]
        [SerializeField, Min(0.1f)] private float _dashSpeed = 14f;

        [Tooltip("Longest dash in seconds (max distance = speed x duration). Ends early on a wall or a hit.")]
        [SerializeField, Min(0f)] private float _dashSeconds = 0.45f;

        [Tooltip("Contact damage while dashing (the definition's contact damage applies otherwise).")]
        [SerializeField, Min(0f)] private float _dashDamage = 25f;

        [Header("Recover")]
        [Tooltip("Seconds it stands still after a dash: the player's punish window.")]
        [SerializeField, Min(0f)] private float _recoverSeconds = 1f;

        [Tooltip("How fast it stops during wind-up and recover, in units per second². Higher = shorter skid.")]
        [SerializeField, Min(0f)] private float _brakeAcceleration = 40f;

        public float TriggerRange => _triggerRange;
        public float SpawnGraceSeconds => _spawnGraceSeconds;
        public float WindUpSeconds => _windUpSeconds;
        public float DashSpeed => _dashSpeed;
        public float DashSeconds => _dashSeconds;
        public float DashDamage => _dashDamage;
        public float RecoverSeconds => _recoverSeconds;
        public float BrakeAcceleration => _brakeAcceleration;

        /// <summary>A fresh brain with this config's timings.</summary>
        public ChargerBrain CreateBrain()
        {
            return new ChargerBrain(_triggerRange, _windUpSeconds, _dashSeconds, _recoverSeconds, _spawnGraceSeconds);
        }
    }
}
