using Game.Core.Events;
using Game.UI.Common;
using TMPro;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>"WAVE N INCOMING" (or "BOSS"): fades in and out when a wave starts. Never blocks input.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class WaveBannerView : MonoBehaviour
    {
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;
        [SerializeField] private TMP_Text _waveLabel;

        [Tooltip("TextMeshPro SetText format; {0} is the wave number.")]
        [SerializeField] private string _format = "WAVE {0}";

        [SerializeField] private TMP_Text _subtitleLabel;
        [SerializeField] private string _subtitle = "INCOMING";
        [SerializeField] private string _bossSubtitle = "BOSS";

        [Header("Timing, in seconds")]
        [SerializeField, Min(0f)] private float _fadeIn = 0.3f;
        [SerializeField, Min(0f)] private float _hold = 1.2f;
        [SerializeField, Min(0f)] private float _fadeOut = 0.5f;

        private CanvasGroup _group;
        private FadeEnvelope _envelope;
        private float _time;
        private bool _isShowing;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false); // only its alpha changes later, so it never blocks raycasts
            _envelope = new FadeEnvelope(_fadeIn, _hold, _fadeOut);
            if (_waveChanged == null || _waveLabel == null || _subtitleLabel == null)
            {
                Debug.LogError($"{nameof(WaveBannerView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _waveChanged.OnEventRaised += Show;
        }

        private void OnDisable()
        {
            if (_waveChanged != null)
            {
                _waveChanged.OnEventRaised -= Show;
            }
        }

        private void Update()
        {
            if (!_isShowing)
            {
                return;
            }

            _time += Time.deltaTime; // scaled: the banner waits while the game is paused
            _group.alpha = _envelope.Evaluate(_time);
            _isShowing = _time < _envelope.Duration;
        }

        /// <summary>Announces a wave.</summary>
        public void Show(WaveInfo info)
        {
            _waveLabel.SetText(_format, info.Number);
            _subtitleLabel.text = info.IsBoss ? _bossSubtitle : _subtitle;
            _time = 0f;
            _isShowing = true;
        }
    }
}
