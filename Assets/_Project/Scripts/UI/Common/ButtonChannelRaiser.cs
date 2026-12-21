using Game.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Common
{
    /// <summary>
    /// Raises a channel when its button is clicked: PLAY, RETRY, MENU, pause. The button doesn't know
    /// what happens next; the game flow decides.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class ButtonChannelRaiser : MonoBehaviour
    {
        [SerializeField] private VoidEventChannelSO _channel;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            if (_channel == null)
            {
                Debug.LogError($"{nameof(ButtonChannelRaiser)} on '{name}' has no channel.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(_channel.Raise);
        }

        private void OnDisable()
        {
            if (_channel != null)
            {
                _button.onClick.RemoveListener(_channel.Raise);
            }
        }
    }
}
