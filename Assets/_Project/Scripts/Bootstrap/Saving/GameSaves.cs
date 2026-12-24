using Game.Core.Events;
using Game.Services.Saving;
using UnityEngine;

namespace Game.Bootstrap.Saving
{
    /// <summary>
    /// Connects the saved data to the event channels: publishes settings and records when the scene starts, and saves
    /// changed settings and the results of finished runs. The rules are in <see cref="AudioSettingsStore"/> and
    /// <see cref="RecordStore"/>.
    /// </summary>
    /// <remarks>
    /// Every scene load brings a new one that reads the saved data again, so RESTART, RETRY, MENU and an app start all
    /// work the same way. It publishes in Start: by then every listener has subscribed in Awake or OnEnable, and the
    /// first sound only plays in LateUpdate.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class GameSaves : MonoBehaviour
    {
        [Header("Listens to")]
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [Tooltip("Raised by the settings screen when a change should be saved.")]
        [SerializeField] private AudioSettingsEventChannelSO _audioSettingsChanged;

        [Header("Raises")]
        [SerializeField] private AudioSettingsEventChannelSO _audioSettingsLoaded;
        [SerializeField] private FloatEventChannelSO _musicVolumeChanged;
        [SerializeField] private FloatEventChannelSO _sfxVolumeChanged;
        [SerializeField] private RunRecordsEventChannelSO _recordsChanged;

        private AudioSettingsStore _settings;
        private RecordStore _records;

        /// <summary>Set by tests, so they never touch the player's saved data. Null in the game.</summary>
        internal static ISaveStore StoreOverride { get; set; }

        private void Awake()
        {
            if (_runEnded == null || _audioSettingsChanged == null || _audioSettingsLoaded == null
                || _musicVolumeChanged == null || _sfxVolumeChanged == null || _recordsChanged == null)
            {
                Debug.LogError($"{nameof(GameSaves)} on '{name}' has unassigned channels.", this);
                enabled = false; // Unity then skips OnEnable and Start
                return;
            }

            ISaveStore store = StoreOverride ?? SaveStoreFactory.Create(Application.platform);
            _settings = new AudioSettingsStore(store);
            _records = new RecordStore(store);
        }

        private void OnEnable()
        {
            _runEnded.OnEventRaised += OnRunEnded;
            _audioSettingsChanged.OnEventRaised += OnAudioSettingsChanged;
        }

        private void OnDisable()
        {
            if (_settings != null)
            {
                _runEnded.OnEventRaised -= OnRunEnded;
                _audioSettingsChanged.OnEventRaised -= OnAudioSettingsChanged;
            }
        }

        private void Start()
        {
            AudioSettingsInfo settings = _settings.Load();
            _audioSettingsLoaded.Raise(settings);
            _musicVolumeChanged.Raise(settings.MusicLevel);
            _sfxVolumeChanged.Raise(settings.SfxLevel);
            _recordsChanged.Raise(_records.Load());
        }

        private void OnRunEnded(RunSummary summary)
        {
            _recordsChanged.Raise(_records.Submit(summary));
        }

        private void OnAudioSettingsChanged(AudioSettingsInfo settings)
        {
            _settings.Save(settings);
        }
    }
}
