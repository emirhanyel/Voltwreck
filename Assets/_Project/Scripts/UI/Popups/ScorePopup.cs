using Game.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.UI.Popups
{
    /// <summary>
    /// A pooled "+N" in the world that floats up and fades out, then returns to its pool. Uses the mesh
    /// version of TextMeshPro, so it stays where the enemy died while the camera moves.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshPro))]
    public sealed class ScorePopup : MonoBehaviour
    {
        [Tooltip("How far it floats up, in world units.")]
        [SerializeField, Min(0f)] private float _rise = 1.2f;

        [Header("Timing, in seconds")]
        [SerializeField, Min(0f)] private float _hold = 0.35f;
        [SerializeField, Min(0.01f)] private float _fadeOut = 0.4f;

        private TextMeshPro _label;
        private IObjectPool<ScorePopup> _pool;
        private FadeEnvelope _envelope;
        private Vector3 _origin;
        private float _time;

        /// <summary>One-time setup by the pool.</summary>
        public void Bind(IObjectPool<ScorePopup> pool)
        {
            _pool = pool;
            _label = GetComponent<TextMeshPro>();
            _envelope = new FadeEnvelope(0f, _hold, _fadeOut);
        }

        /// <summary>Starts the animation.</summary>
        public void Play(Vector2 position, int score)
        {
            _label.SetText("+{0}", score); // formats without allocating
            _origin = position;
            _time = 0f;
            Apply();
        }

        private void Update()
        {
            _time += Time.deltaTime; // scaled: it waits while the game is paused
            if (_time >= _envelope.Duration)
            {
                _pool.Release(this);
                return;
            }

            Apply();
        }

        private void Apply()
        {
            float progress = UiEase.OutCubic(_time / _envelope.Duration);
            transform.position = _origin + Vector3.up * (_rise * progress);
            _label.alpha = _envelope.Evaluate(_time);
        }
    }
}
