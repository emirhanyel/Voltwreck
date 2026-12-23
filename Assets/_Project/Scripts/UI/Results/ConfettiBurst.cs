using Game.Core.Events;
using UnityEngine;

namespace Game.UI.Results
{
    /// <summary>Throws confetti out from both sides of the victory window once, when a run is won.</summary>
    [DisallowMultipleComponent]
    public sealed class ConfettiBurst : MonoBehaviour
    {
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private ConfettiPool _pool;
        [SerializeField, Min(1)] private int _count = 40;
        [SerializeField] private Color[] _colors = { Color.white };

        [Header("Start, in canvas units from the center")]
        [Tooltip("The sides of the window, which hides the pieces behind it.")]
        [SerializeField, Min(0f)] private float _sideX = 430f;
        [SerializeField, Min(0f)] private float _halfHeight = 300f;

        [Header("Random ranges (min, max)")]
        [Tooltip("Speed away from the window, in canvas units per second.")]
        [SerializeField] private Vector2 _outSpeed = new Vector2(150f, 900f);
        [SerializeField] private Vector2 _upSpeed = new Vector2(300f, 1200f);
        [Tooltip("Most degrees per second, in either direction.")]
        [SerializeField, Min(0f)] private float _maxSpin = 540f;
        [Tooltip("Life in seconds.")]
        [SerializeField] private Vector2 _seconds = new Vector2(1.6f, 2.3f);

        private void Awake()
        {
            if (_runEnded == null || _pool == null || _colors.Length == 0)
            {
                Debug.LogError($"{nameof(ConfettiBurst)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _runEnded.OnEventRaised += OnRunEnded;
        }

        private void OnDisable()
        {
            if (_runEnded != null)
            {
                _runEnded.OnEventRaised -= OnRunEnded;
            }
        }

        private void OnRunEnded(RunSummary summary)
        {
            if (!summary.Won)
            {
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                var origin = new Vector2(side * _sideX, Random.Range(-_halfHeight, _halfHeight));
                var velocity = new Vector2(side * Random.Range(_outSpeed.x, _outSpeed.y), Random.Range(_upSpeed.x, _upSpeed.y));
                _pool.Get().Play(origin, velocity, Random.Range(-_maxSpin, _maxSpin), _colors[i % _colors.Length],
                    Random.Range(_seconds.x, _seconds.y));
            }
        }
    }
}
