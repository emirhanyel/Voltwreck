using Game.Core.Events;
using Game.UI.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.UI.Settings
{
    /// <summary>
    /// The settings screen, shared by the main menu and the pause window. It opens on top of them and they stay open
    /// behind it, so closing it always leads back to where it was opened.
    /// </summary>
    /// <remarks>
    /// Volumes are sent on every slider step, so they are heard at once. Saving is requested only when a change is
    /// finished: on release, on a toggle, or when the screen closes or the app is paused in the middle of a drag.
    /// Android back arrives as the Escape key. The pause request it also causes is ignored by the game flow, which is
    /// in the menu or already paused while this screen is open.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class SettingsView : MonoBehaviour
    {
        private const string BackBinding = "<Keyboard>/escape";

        [Header("Listens to")]
        [Tooltip("Raised by the SETTINGS buttons.")]
        [SerializeField] private VoidEventChannelSO _openRequested;
        [Tooltip("Raised by BACK, and by this screen for Esc and Android back.")]
        [SerializeField] private VoidEventChannelSO _closeRequested;
        [SerializeField] private AudioSettingsEventChannelSO _settingsLoaded;

        [Header("Raises")]
        [Tooltip("When a change should be saved.")]
        [SerializeField] private AudioSettingsEventChannelSO _settingsChanged;
        [SerializeField] private FloatEventChannelSO _musicVolumeChanged;
        [SerializeField] private FloatEventChannelSO _sfxVolumeChanged;
        [Tooltip("Plays the click of the toggles and the preview of the sound volume.")]
        [SerializeField] private VoidEventChannelSO _uiClicked;

        [Header("Widgets")]
        [SerializeField] private VolumeRowView _music;
        [SerializeField] private VolumeRowView _sfx;

        private CanvasGroup _group;
        private InputAction _back;
        private GameObject _selectedBefore;
        private bool _isOpen;
        private bool _hasUnsavedMove;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            if (_openRequested == null || _closeRequested == null || _settingsLoaded == null || _settingsChanged == null
                || _musicVolumeChanged == null || _sfxVolumeChanged == null || _uiClicked == null || _music == null
                || _sfx == null)
            {
                Debug.LogError($"{nameof(SettingsView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _back = new InputAction("CloseSettings", InputActionType.Button, BackBinding);
            _back.performed += OnBack;
        }

        private void OnEnable()
        {
            _openRequested.OnEventRaised += Open;
            _closeRequested.OnEventRaised += Close;
            _settingsLoaded.OnEventRaised += OnSettingsLoaded;
            _music.Moved += OnMusicMoved;
            _music.Toggled += OnMusicToggled;
            _music.Released += SaveMove;
            _sfx.Moved += OnSfxMoved;
            _sfx.Toggled += OnSfxToggled;
            _sfx.Released += OnSfxReleased;
        }

        private void OnDisable()
        {
            if (_back == null)
            {
                return;
            }

            _back.Disable();
            _openRequested.OnEventRaised -= Open;
            _closeRequested.OnEventRaised -= Close;
            _settingsLoaded.OnEventRaised -= OnSettingsLoaded;
            _music.Moved -= OnMusicMoved;
            _music.Toggled -= OnMusicToggled;
            _music.Released -= SaveMove;
            _sfx.Moved -= OnSfxMoved;
            _sfx.Toggled -= OnSfxToggled;
            _sfx.Released -= OnSfxReleased;
        }

        private void OnDestroy()
        {
            if (_back != null)
            {
                _back.performed -= OnBack;
                _back.Dispose();
            }
        }

        // Unity message: Android and iOS going to the background, where the app can be closed without a warning.
        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                SaveMove();
            }
        }

        private void Open()
        {
            if (_isOpen)
            {
                return;
            }

            _isOpen = true;
            _selectedBefore = UiSelection.Current;
            _group.SetShown(true);
            UiSelection.Select(_music.Toggle);
            _back.Enable();
        }

        private void Close()
        {
            if (!_isOpen)
            {
                return;
            }

            _isOpen = false;
            _back.Disable();
            SaveMove(); // closed with a finger still on a slider
            _group.SetShown(false);
            UiSelection.ClearInside(transform);
            if (_selectedBefore != null)
            {
                UiSelection.Select(_selectedBefore.transform);
            }
        }

        private void OnBack(InputAction.CallbackContext context)
        {
            _closeRequested.Raise(); // like the BACK button, with its click
        }

        private void OnSettingsLoaded(AudioSettingsInfo settings)
        {
            _music.Show(settings.IsMusicOn, settings.MusicVolume);
            _sfx.Show(settings.IsSfxOn, settings.SfxVolume);
        }

        private void OnMusicMoved()
        {
            _hasUnsavedMove = true;
            _musicVolumeChanged.Raise(ReadSettings().MusicLevel);
        }

        private void OnSfxMoved()
        {
            _hasUnsavedMove = true;
            _sfxVolumeChanged.Raise(ReadSettings().SfxLevel);
        }

        private void OnMusicToggled()
        {
            _musicVolumeChanged.Raise(ReadSettings().MusicLevel);
            Save();
            _uiClicked.Raise();
        }

        private void OnSfxToggled()
        {
            _sfxVolumeChanged.Raise(ReadSettings().SfxLevel);
            Save();
            _uiClicked.Raise(); // silent when it was turned off, because the volume is 0 by now
        }

        private void OnSfxReleased()
        {
            // The finger can still be down when Esc closes the screen; letting go must not click then.
            if (_isOpen)
            {
                SaveMove();
                _uiClicked.Raise();
            }
        }

        private void SaveMove()
        {
            if (_hasUnsavedMove)
            {
                Save();
            }
        }

        private void Save()
        {
            _hasUnsavedMove = false;
            _settingsChanged.Raise(ReadSettings());
        }

        private AudioSettingsInfo ReadSettings()
        {
            return new AudioSettingsInfo(_music.IsOn, _music.Volume, _sfx.IsOn, _sfx.Volume);
        }
    }
}
