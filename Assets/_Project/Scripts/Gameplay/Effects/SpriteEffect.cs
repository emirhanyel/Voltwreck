using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Effects
{
    /// <summary>
    /// A pooled sprite that plays one <see cref="SpriteEffectDefinitionSO"/> and returns to its pool.
    /// Uses scaled time, so it freezes while paused and on Game Over.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpriteEffect : MonoBehaviour
    {
        private const float FullTurnDegrees = 360f;

        [SerializeField] private SpriteRenderer _renderer;

        private IObjectPool<SpriteEffect> _pool;
        private SpriteEffectDefinitionSO _definition;
        private Color _color;
        private Vector2 _origin;
        private Vector2 _travel;
        private float _elapsed;

        /// <summary>True from <see cref="Play"/> until the effect finishes or is stopped.</summary>
        public bool IsPlaying { get; private set; }

        /// <summary>Sets the pool this effect returns to. Called once by <see cref="SpriteEffectPool"/>.</summary>
        public void Bind(IObjectPool<SpriteEffect> pool)
        {
            _pool = pool;
        }

        /// <summary>Places the effect and starts it from the beginning.</summary>
        public void Play(SpriteEffectDefinitionSO definition, Vector2 position)
        {
            Play(definition, position, Color.white, Vector2.zero);
        }

        /// <summary>Like the other overload, tinted and flying <paramref name="travel"/> far over its life.</summary>
        public void Play(SpriteEffectDefinitionSO definition, Vector2 position, Color tint, Vector2 travel)
        {
            _definition = definition;
            _color = definition.Color * tint;
            _origin = position;
            _travel = travel;
            _elapsed = 0f;
            IsPlaying = true;

            _renderer.sprite = definition.Sprite;
            _renderer.sortingOrder = definition.SortingOrder;
            float angle = definition.RandomRotation ? Random.Range(0f, FullTurnDegrees) : 0f;
            transform.SetPositionAndRotation(
                new Vector3(position.x, position.y, transform.position.z),
                Quaternion.Euler(0f, 0f, angle));
            Apply();
        }

        /// <summary>Ends the effect now and returns it to the pool. Does nothing if it already ended.</summary>
        public void Stop()
        {
            if (!IsPlaying)
            {
                return;
            }

            IsPlaying = false;
            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            if (_elapsed >= _definition.HoldDuration + _definition.FadeDuration)
            {
                Stop();
                return;
            }

            Apply();
        }

        private void Apply()
        {
            float hold = _definition.HoldDuration;
            float fade = _definition.FadeDuration;
            float scale = SpriteEffectMath.Scale(_elapsed, hold + fade, _definition.StartScale, _definition.EndScale);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (_travel != Vector2.zero)
            {
                Vector2 position = _origin + _travel * SpriteEffectMath.Travel(_elapsed, hold + fade);
                transform.position = new Vector3(position.x, position.y, transform.position.z);
            }

            // Vertex color, not a material property, so effects keep batching.
            Color color = _color;
            color.a *= SpriteEffectMath.Alpha(_elapsed, hold, fade);
            _renderer.color = color;
        }

        // Editor-only: fills in the renderer when the component is added.
        private void Reset()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
