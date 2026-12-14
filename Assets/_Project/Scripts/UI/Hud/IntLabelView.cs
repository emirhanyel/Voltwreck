using Game.Core.Events;
using TMPro;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>
    /// Shows the latest value of an <see cref="IntEventChannelSO"/> in a TextMeshPro label, e.g. the
    /// score or kill count. Formats with <c>TMP_Text.SetText</c>, which allocates no string.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IntLabelView : MonoBehaviour
    {
        [SerializeField] private IntEventChannelSO _channel;
        [SerializeField] private TMP_Text _label;

        [Tooltip("TextMeshPro SetText format; {0} is the value. Example: \"SCORE {0}\".")]
        [SerializeField] private string _format = "{0}";

        private void OnEnable()
        {
            if (_channel == null || _label == null)
            {
                Debug.LogError($"{nameof(IntLabelView)} on '{name}' has unassigned references.", this);
                return;
            }

            _channel.OnEventRaised += OnValueChanged;
        }

        private void OnDisable()
        {
            if (_channel != null)
            {
                _channel.OnEventRaised -= OnValueChanged;
            }
        }

        private void OnValueChanged(int value)
        {
            _label.SetText(_format, value);
        }

        // Editor-only: picks up a label on the same object.
        private void Reset()
        {
            _label = GetComponent<TMP_Text>();
        }
    }
}
