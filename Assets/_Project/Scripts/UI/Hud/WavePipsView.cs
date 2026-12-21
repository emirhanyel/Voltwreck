using Game.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Hud
{
    /// <summary>
    /// Wave progress as diamonds: one per wave of the run, filled once that wave has started. Copies its
    /// template when the first wave reports how many there are, so it fits any wave set.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WavePipsView : MonoBehaviour
    {
        [SerializeField] private WaveChangedEventChannelSO _waveChanged;

        [Tooltip("The first pip. The others are copies of it; a layout group on the parent places them.")]
        [SerializeField] private Image _template;

        [SerializeField] private Sprite _reachedSprite;
        [SerializeField] private Sprite _pendingSprite;
        [SerializeField] private Color _reachedColor = Color.cyan;
        [SerializeField] private Color _pendingColor = Color.gray;

        private Image[] _pips = new Image[0];

        private void Awake()
        {
            if (_waveChanged == null || _template == null || _reachedSprite == null || _pendingSprite == null)
            {
                Debug.LogError($"{nameof(WavePipsView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _waveChanged.OnEventRaised += OnWaveChanged;
        }

        private void OnDisable()
        {
            if (_waveChanged != null)
            {
                _waveChanged.OnEventRaised -= OnWaveChanged;
            }
        }

        private void OnWaveChanged(WaveInfo info)
        {
            if (_pips.Length == 0 && info.Total > 0)
            {
                CreatePips(info.Total);
            }

            for (int i = 0; i < _pips.Length; i++)
            {
                bool isReached = WavePips.IsReached(i, info.Number);
                _pips[i].sprite = isReached ? _reachedSprite : _pendingSprite;
                _pips[i].color = isReached ? _reachedColor : _pendingColor;
            }
        }

        // Once per run, when wave 1 starts.
        private void CreatePips(int count)
        {
            _pips = new Image[count];
            _pips[0] = _template;
            for (int i = 1; i < count; i++)
            {
                _pips[i] = Instantiate(_template, _template.transform.parent);
            }
        }
    }
}
