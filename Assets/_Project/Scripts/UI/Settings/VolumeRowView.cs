using System;
using Game.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Settings
{
    /// <summary>
    /// One line of the settings screen: an on/off toggle, a volume slider and its percentage. Turning it off keeps
    /// the slider where it is; moving the slider turns it back on.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VolumeRowView : MonoBehaviour
    {
        private const float Percent = 100f;

        [SerializeField] private Toggle _toggle;
        [Tooltip("Whole steps from 0 to its maximum, so the volume moves in even percentages.")]
        [SerializeField] private VolumeSlider _slider;
        [SerializeField] private TMP_Text _percentLabel;

        [Header("Look of the toggle and the slider")]
        [SerializeField] private TMP_Text _stateLabel;
        [SerializeField] private Graphic _face;
        [SerializeField] private Graphic _lip;
        [SerializeField] private Graphic _fill;
        [SerializeField] private Color _onColor = Color.cyan;
        [SerializeField] private Color _offColor = Color.gray;
        [SerializeField] private Color _onTextColor = Color.black;
        [SerializeField] private Color _offTextColor = Color.white;

        /// <summary>Raised on every step of the slider.</summary>
        public event Action Moved;

        /// <summary>Raised when the player lets go of the slider.</summary>
        public event Action Released;

        /// <summary>Raised when the player presses the toggle.</summary>
        public event Action Toggled;

        /// <summary>Whether the toggle is on.</summary>
        public bool IsOn => _toggle.isOn;

        /// <summary>The slider position from 0 to 1, also while off.</summary>
        public float Volume => _slider.normalizedValue;

        /// <summary>For keyboard and gamepad selection.</summary>
        public Toggle Toggle => _toggle;

        private void Awake()
        {
            if (_toggle == null || _slider == null || _percentLabel == null || _stateLabel == null || _face == null
                || _lip == null || _fill == null)
            {
                Debug.LogError($"{nameof(VolumeRowView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _toggle.onValueChanged.AddListener(OnToggled);
            _slider.onValueChanged.AddListener(OnMoved);
            _slider.Released += OnReleased;
        }

        private void OnDisable()
        {
            if (_toggle != null && _slider != null)
            {
                _toggle.onValueChanged.RemoveListener(OnToggled);
                _slider.onValueChanged.RemoveListener(OnMoved);
                _slider.Released -= OnReleased;
            }
        }

        /// <summary>Shows a value without raising any event.</summary>
        /// <param name="isOn">State of the toggle.</param>
        /// <param name="volume">Slider position from 0 to 1.</param>
        public void Show(bool isOn, float volume)
        {
            _toggle.SetIsOnWithoutNotify(isOn);
            _slider.SetValueWithoutNotify(Mathf.Lerp(_slider.minValue, _slider.maxValue, volume));
            Refresh();
        }

        private void OnToggled(bool isOn)
        {
            Refresh();
            Toggled?.Invoke();
        }

        private void OnMoved(float value)
        {
            _toggle.SetIsOnWithoutNotify(true);
            Refresh();
            Moved?.Invoke();
        }

        private void OnReleased()
        {
            Released?.Invoke();
        }

        private void Refresh()
        {
            bool isOn = IsOn;
            Color color = isOn ? _onColor : _offColor;
            _face.color = color;
            _lip.color = LipColor.Of(color);
            _fill.color = color;
            _stateLabel.text = isOn ? "ON" : "OFF";
            _stateLabel.color = isOn ? _onTextColor : _offTextColor;
            _percentLabel.SetText("{0}%", Mathf.Round(Volume * Percent));
        }
    }
}
