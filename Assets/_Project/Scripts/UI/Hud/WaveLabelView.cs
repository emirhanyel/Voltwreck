using Game.Core.Events;
using TMPro;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>
    /// Shows the current wave, e.g. "WAVE 2/5", from a <see cref="WaveChangedEventChannelSO"/>.
    /// Formats with <c>TMP_Text.SetText</c>, which allocates no string.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WaveLabelView : MonoBehaviour
    {
        [SerializeField] private WaveChangedEventChannelSO _channel;
        [SerializeField] private TMP_Text _label;

        [Tooltip("TextMeshPro SetText format; {0} is the wave number, {1} the total.")]
        [SerializeField] private string _format = "WAVE {0}/{1}";

        private void OnEnable()
        {
            if (_channel == null || _label == null)
            {
                Debug.LogError($"{nameof(WaveLabelView)} on '{name}' has unassigned references.", this);
                return;
            }

            _channel.OnEventRaised += OnWaveChanged;
        }

        private void OnDisable()
        {
            if (_channel != null)
            {
                _channel.OnEventRaised -= OnWaveChanged;
            }
        }

        private void OnWaveChanged(WaveInfo info)
        {
            _label.SetText(_format, info.Number, info.Total);
        }

        // Editor-only: picks up a label on the same object.
        private void Reset()
        {
            _label = GetComponent<TMP_Text>();
        }
    }
}
