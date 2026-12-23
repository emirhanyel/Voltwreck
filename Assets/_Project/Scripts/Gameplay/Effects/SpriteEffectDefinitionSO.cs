using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>
    /// Designer-tuned look of one short sprite effect (spark, explosion, scorch mark). It scales from
    /// start to end over its whole life, stays opaque for the hold time, then fades out.
    /// </summary>
    [CreateAssetMenu(fileName = "SpriteEffect", menuName = "Voltwreck/Sprite Effect Definition")]
    public sealed class SpriteEffectDefinitionSO : ScriptableObject
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private Color _color = Color.white;

        [Header("Scale")]
        [SerializeField, Min(0f)] private float _startScale = 0.4f;
        [SerializeField, Min(0f)] private float _endScale = 1.8f;

        [Header("Timing (seconds, scaled game time)")]
        [Tooltip("Time at full opacity before fading.")]
        [SerializeField, Min(0f)] private float _holdDuration;
        [SerializeField, Min(0f)] private float _fadeDuration = 0.3f;

        [Header("Drawing")]
        [Tooltip("Start at a random angle, so repeated effects don't look identical.")]
        [SerializeField] private bool _randomRotation = true;

        [Tooltip("Order in the Default sorting layer. Floor -10, scorch -5, robots 0-2, player bullets 3, enemy bullets 10.")]
        [SerializeField] private int _sortingOrder = 4;

        public Sprite Sprite => _sprite;
        public Color Color => _color;
        public float StartScale => _startScale;
        public float EndScale => _endScale;
        public float HoldDuration => _holdDuration;
        public float FadeDuration => _fadeDuration;
        public bool RandomRotation => _randomRotation;
        public int SortingOrder => _sortingOrder;
    }
}
