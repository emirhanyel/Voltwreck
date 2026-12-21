using Game.Core.Events;
using Game.UI.Common;
using Game.UI.Touch;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Menu
{
    /// <summary>
    /// The main menu: visible while the game is in the Menu phase. Shows the control hints that fit the
    /// device and the app version. Its PLAY button raises a channel through a <see cref="ButtonChannelRaiser"/>.
    /// </summary>
    /// <remarks>On WebGL, the click on PLAY is also what gives the canvas keyboard focus.</remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        [Header("Widgets")]
        [SerializeField] private Button _playButton;
        [SerializeField] private GameObject _touchHints;
        [SerializeField] private GameObject _desktopHints;
        [SerializeField] private TMP_Text _versionLabel;

        [SerializeField] private string _versionPrefix = "v";

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            if (_phaseChanged == null || _playButton == null || _touchHints == null || _desktopHints == null
                || _versionLabel == null)
            {
                Debug.LogError($"{nameof(MainMenuView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            bool isTouch = TouchDevice.IsPresent;
            _touchHints.SetActive(isTouch);
            _desktopHints.SetActive(!isTouch);
            _versionLabel.text = _versionPrefix + Application.version; // once per load
        }

        private void OnEnable()
        {
            _phaseChanged.OnEventRaised += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (_phaseChanged != null)
            {
                _phaseChanged.OnEventRaised -= OnPhaseChanged;
            }
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            bool isOpen = phase == GamePhase.Menu;
            _group.SetShown(isOpen);
            if (isOpen)
            {
                UiSelection.Select(_playButton);
            }
            else
            {
                UiSelection.ClearInside(transform);
            }
        }
    }
}
