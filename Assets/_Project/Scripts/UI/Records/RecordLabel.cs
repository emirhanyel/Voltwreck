using Game.Core.Events;
using TMPro;
using UnityEngine;

namespace Game.UI.Records
{
    /// <summary>
    /// Shows one record in the main menu or on a result screen: empty until there is one, and highlighted when the
    /// run that just ended beat it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RecordLabel : MonoBehaviour
    {
        [SerializeField] private RunRecordsEventChannelSO _recordsChanged;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private RecordKind _kind;
        [SerializeField] private string _prefix = "BEST ";
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private Color _newBestColor = Color.yellow;

        private void Awake()
        {
            if (_recordsChanged == null || _label == null)
            {
                Debug.LogError($"{nameof(RecordLabel)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _recordsChanged.OnEventRaised += Show;
        }

        private void OnDisable()
        {
            if (_recordsChanged != null)
            {
                _recordsChanged.OnEventRaised -= Show;
            }
        }

        private void Show(RunRecords records)
        {
            _label.text = RecordText.Of(records, _kind, _prefix);
            _label.color = RecordText.IsNew(records, _kind) ? _newBestColor : _color;
        }
    }
}
