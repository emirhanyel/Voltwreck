using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Common
{
    /// <summary>Pushes a button's face down onto its lip while it is pressed. The touch area doesn't move.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Selectable))]
    public sealed class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("The part that moves. Its label is a child of it.")]
        [SerializeField] private RectTransform _face;
        [Tooltip("How far it moves down, in canvas units: the height of the lip.")]
        [SerializeField, Min(0f)] private float _depth = 10f;

        private Selectable _button;
        private Vector2 _restPosition;

        private void Awake()
        {
            _button = GetComponent<Selectable>();
            if (_face == null)
            {
                Debug.LogError($"{nameof(ButtonPress)} on '{name}' has no face.", this);
                enabled = false;
                return;
            }

            _restPosition = _face.anchoredPosition;
        }

        private void OnDisable()
        {
            if (_face != null)
            {
                _face.anchoredPosition = _restPosition;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Unity also sends the event to buttons of a panel that is still sliding in.
            if (enabled && _button.IsInteractable())
            {
                _face.anchoredPosition = _restPosition + Vector2.down * _depth;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (enabled)
            {
                _face.anchoredPosition = _restPosition;
            }
        }
    }
}
