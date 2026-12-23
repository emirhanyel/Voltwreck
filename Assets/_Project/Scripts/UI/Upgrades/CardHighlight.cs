using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Upgrades
{
    /// <summary>Gives a card a thicker border and makes it grow slightly while it is pressed or selected.</summary>
    /// <remarks>Uses unscaled time, because the run is frozen (time scale 0) on the upgrade screen.</remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Selectable))]
    public sealed class CardHighlight : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, ISelectHandler,
        IDeselectHandler
    {
        [Tooltip("Drawn over the normal border.")]
        [SerializeField] private Graphic _thickBorder;
        [SerializeField, Min(1f)] private float _scale = 1.04f;
        [Tooltip("Seconds to grow or shrink.")]
        [SerializeField, Min(0.01f)] private float _seconds = 0.08f;

        private Selectable _card;
        private float _progress;
        private bool _isPressed;
        private bool _isSelected;

        private bool IsHighlighted => _isPressed || _isSelected;

        private void Awake()
        {
            _card = GetComponent<Selectable>();
            if (_thickBorder == null)
            {
                Debug.LogError($"{nameof(CardHighlight)} on '{name}' has no border.", this);
                enabled = false;
                return;
            }

            _thickBorder.enabled = false;
        }

        private void OnDisable()
        {
            _isPressed = false;
            _isSelected = false;
            _progress = 0f;
            transform.localScale = Vector3.one;
            if (_thickBorder != null)
            {
                _thickBorder.enabled = false;
            }
        }

        private void Update()
        {
            float target = IsHighlighted ? 1f : 0f;
            if (_progress == target)
            {
                return;
            }

            _progress = Mathf.MoveTowards(_progress, target, Time.unscaledDeltaTime / _seconds);
            float scale = Mathf.Lerp(1f, _scale, _progress);
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Unity also sends the event while the screen slides in and the cards don't work yet.
            SetState(_card.IsInteractable(), _isSelected);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            SetState(false, _isSelected);
        }

        public void OnSelect(BaseEventData eventData)
        {
            SetState(_isPressed, true);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            SetState(_isPressed, false);
        }

        private void SetState(bool isPressed, bool isSelected)
        {
            if (!enabled)
            {
                return;
            }

            _isPressed = isPressed;
            _isSelected = isSelected;
            _thickBorder.enabled = IsHighlighted;
        }
    }
}
