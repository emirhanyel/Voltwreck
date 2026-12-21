using Game.Core.Events;
using Game.UI.Common;
using TMPro;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>The big score number. Grows for a moment when the score goes up. Updates allocate nothing.</summary>
    [DisallowMultipleComponent]
    public sealed class ScoreView : MonoBehaviour
    {
        [SerializeField] private IntEventChannelSO _scoreChanged;
        [SerializeField] private TMP_Text _label;

        [Header("Pop")]
        [Tooltip("Seconds to grow and shrink back.")]
        [SerializeField, Min(0.01f)] private float _popDuration = 0.2f;
        [Tooltip("How much larger it gets: 0.2 = 20%.")]
        [SerializeField, Min(0f)] private float _popAmount = 0.2f;

        private readonly char[] _buffer = new char[NumberFormat.MaxLength];
        private int _score;
        private float _popTime;
        private bool _isPopping;

        private void Awake()
        {
            if (_scoreChanged == null || _label == null)
            {
                Debug.LogError($"{nameof(ScoreView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _scoreChanged.OnEventRaised += OnScoreChanged;
        }

        private void OnDisable()
        {
            if (_scoreChanged != null)
            {
                _scoreChanged.OnEventRaised -= OnScoreChanged;
            }
        }

        private void Update()
        {
            if (!_isPopping)
            {
                return;
            }

            // Unscaled, so the hit-stop of the same kill doesn't slow the pop down.
            _popTime += Time.unscaledDeltaTime;
            float progress = _popTime / _popDuration;
            _isPopping = progress < 1f;
            float scale = 1f + _popAmount * UiEase.Pulse(progress);
            _label.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        private void OnScoreChanged(int score)
        {
            _label.SetText(_buffer, 0, NumberFormat.WriteGrouped(score, _buffer));
            if (score > _score)
            {
                _popTime = 0f;
                _isPopping = true;
            }

            _score = score;
        }
    }
}
