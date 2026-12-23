using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Designer-tuned data for one enemy type. Read to build <see cref="EnemyStats"/>; runtime
    /// modifiers (elites, difficulty) change those stats, never this asset. Not sealed: the boss adds its own
    /// numbers in <see cref="Boss.BossConfigSO"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyDefinition", menuName = "Voltwreck/Enemy Definition")]
    public class EnemyDefinitionSO : ScriptableObject
    {
        [Header("Health")]
        [Tooltip("Hit points at spawn.")]
        [SerializeField, Min(1f)] private float _maxHealth = 30f;

        [Header("Movement")]
        [Tooltip("Top speed in world units per second.")]
        [SerializeField, Min(0f)] private float _moveSpeed = 3f;

        [Tooltip("How fast velocity can change, in units per second². Higher = snappier turns.")]
        [SerializeField, Min(0f)] private float _acceleration = 12f;

        [Header("Contact damage")]
        [Tooltip("Damage dealt to the player per touch.")]
        [SerializeField, Min(0f)] private float _contactDamage = 10f;

        [Tooltip("Seconds between two touch hits from the same enemy.")]
        [SerializeField, Min(0f)] private float _contactDamageCooldown = 0.75f;

        [Header("Reward")]
        [Tooltip("Score awarded when killed.")]
        [SerializeField, Min(0)] private int _scoreValue = 10;

        [Header("Look")]
        [Tooltip("Tint of the pieces that fly out when it dies.")]
        [SerializeField] private Color _shardColor = Color.white;

        [Header("Prefab")]
        [Tooltip("Prefab with an Enemy component on its root.")]
        [SerializeField] private Enemy _prefab;

        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public float Acceleration => _acceleration;
        public float ContactDamage => _contactDamage;
        public float ContactDamageCooldown => _contactDamageCooldown;
        public int ScoreValue => _scoreValue;
        public Color ShardColor => _shardColor;
        public Enemy Prefab => _prefab;
    }
}
