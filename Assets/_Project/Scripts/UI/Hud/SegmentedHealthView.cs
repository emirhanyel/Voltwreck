using Game.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Hud
{
    /// <summary>
    /// HP panel: segments colored by how much HP is left, a short white trail where HP was just lost,
    /// and "70 / 100". Rules live in <see cref="HealthSegments"/> and <see cref="DamageTrail"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SegmentedHealthView : MonoBehaviour
    {
        [SerializeField] private HealthChangedEventChannelSO _healthChanged;

        [Tooltip("The lit part of each segment, left to right. Dark backgrounds are separate images behind them.")]
        [SerializeField] private Image[] _segments = new Image[0];
        [SerializeField] private TMP_Text _label;

        [Header("Colors")]
        [SerializeField] private Color _healthyColor = Color.green;
        [SerializeField] private Color _warningColor = Color.yellow;
        [SerializeField] private Color _criticalColor = Color.red;
        [SerializeField] private Color _trailColor = Color.white;

        [Header("Damage trail, in seconds")]
        [SerializeField, Min(0f)] private float _trailHold = 0.15f;
        [SerializeField, Min(0f)] private float _trailFade = 0.45f;

        private DamageTrail _trail;
        private int _filled;
        private Color _toneColor;

        private void Awake()
        {
            _trail = new DamageTrail(_trailHold, _trailFade);
            if (_healthChanged == null || _label == null || _segments.Length == 0)
            {
                Debug.LogError($"{nameof(SegmentedHealthView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _healthChanged.OnEventRaised += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (_healthChanged != null)
            {
                _healthChanged.OnEventRaised -= OnHealthChanged;
            }
        }

        private void Update()
        {
            if (_trail.IsActive)
            {
                _trail.Tick(Time.deltaTime); // scaled: the trail waits while the game is paused
                Redraw();
            }
        }

        private void OnHealthChanged(HealthInfo info)
        {
            _filled = HealthSegments.FilledCount(info.Normalized, _segments.Length);
            _toneColor = GetColor(HealthSegments.Tone(info.Normalized));
            _trail.SetFilled(_filled);
            Redraw();

            // Ceil, so a sliver of HP left never reads as 0. SetText formats without allocating.
            _label.SetText("{0} / {1}", Mathf.Ceil(info.Current), Mathf.Ceil(info.Max));
        }

        private void Redraw()
        {
            Color trail = _trailColor;
            trail.a *= _trail.Alpha;
            for (int i = 0; i < _segments.Length; i++)
            {
                bool isTrail = i >= _trail.Start && i < _trail.End;
                _segments[i].color = i < _filled ? _toneColor : isTrail ? trail : Color.clear;
            }
        }

        private Color GetColor(HealthTone tone)
        {
            switch (tone)
            {
                case HealthTone.Healthy: return _healthyColor;
                case HealthTone.Warning: return _warningColor;
                default: return _criticalColor;
            }
        }
    }
}
