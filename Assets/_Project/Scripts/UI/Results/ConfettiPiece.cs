using Game.UI.Common;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Game.UI.Results
{
    /// <summary>One pooled piece of confetti. Flies as <see cref="ConfettiMotion"/> says, fades out and returns to its pool.</summary>
    /// <remarks>Uses unscaled time, because the game is frozen (time scale 0) on the victory panel.</remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    public sealed class ConfettiPiece : MonoBehaviour
    {
        [Tooltip("Downward acceleration, in canvas units per second squared.")]
        [SerializeField, Min(0f)] private float _gravity = 900f;
        [Tooltip("How fast the air stops it, per second.")]
        [SerializeField, Min(0.01f)] private float _drag = 1.5f;
        [Tooltip("Seconds it takes to fade out at the end of its life.")]
        [SerializeField, Min(0f)] private float _fadeOut = 0.5f;

        private RectTransform _rect;
        private Image _image;
        private IObjectPool<ConfettiPiece> _pool;
        private FadeEnvelope _envelope;
        private Color _color;
        private Vector2 _origin;
        private Vector2 _velocity;
        private float _spin;
        private float _time;

        /// <summary>One-time setup by the pool.</summary>
        public void Bind(IObjectPool<ConfettiPiece> pool)
        {
            _pool = pool;
            _rect = (RectTransform)transform;
            _image = GetComponent<Image>();
        }

        /// <summary>Throws the piece.</summary>
        /// <param name="origin">Start, in canvas units from the center of the pool.</param>
        /// <param name="velocity">Canvas units per second.</param>
        /// <param name="spin">Degrees per second.</param>
        /// <param name="color">Its color.</param>
        /// <param name="seconds">How long it lives.</param>
        public void Play(Vector2 origin, Vector2 velocity, float spin, Color color, float seconds)
        {
            _origin = origin;
            _velocity = velocity;
            _spin = spin;
            _color = color;
            _envelope = new FadeEnvelope(0f, seconds - _fadeOut, _fadeOut);
            _time = 0f;
            Apply();
        }

        private void Update()
        {
            _time += Time.unscaledDeltaTime;
            if (_time >= _envelope.Duration)
            {
                _pool.Release(this);
                return;
            }

            Apply();
        }

        private void Apply()
        {
            _rect.anchoredPosition = _origin + ConfettiMotion.Offset(_velocity, _gravity, _drag, _time);
            _rect.localRotation = Quaternion.Euler(0f, 0f, _spin * _time);
            Color color = _color;
            color.a *= _envelope.Evaluate(_time);
            _image.color = color;
        }
    }
}
