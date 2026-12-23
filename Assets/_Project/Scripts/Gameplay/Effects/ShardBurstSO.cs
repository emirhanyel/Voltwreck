using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>Designer-tuned burst of small pieces flying out of an explosion.</summary>
    [CreateAssetMenu(fileName = "ShardBurst", menuName = "Voltwreck/Shard Burst")]
    public sealed class ShardBurstSO : ScriptableObject
    {
        [Tooltip("Look and life of one piece. Its color is multiplied by the enemy's shard color.")]
        [SerializeField] private SpriteEffectDefinitionSO _shard;

        [Header("Pieces per burst")]
        [SerializeField, Min(1)] private int _minCount = 6;
        [SerializeField, Min(1)] private int _maxCount = 8;

        [Header("Distance flown (world units)")]
        [SerializeField, Min(0f)] private float _minTravel = 1.12f;
        [SerializeField, Min(0f)] private float _maxTravel = 2.24f;

        public SpriteEffectDefinitionSO Shard => _shard;
        public int MinCount => _minCount;
        public int MaxCount => _maxCount;
        public float MinTravel => _minTravel;
        public float MaxTravel => _maxTravel;
    }
}
