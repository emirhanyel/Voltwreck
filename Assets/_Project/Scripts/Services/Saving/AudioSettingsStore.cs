using System;
using Game.Core.Events;

namespace Game.Services.Saving
{
    /// <summary>Loads and saves the audio settings. Each missing or invalid value falls back to its default.</summary>
    public sealed class AudioSettingsStore
    {
        private const int Off = 0;
        private const int On = 1;

        private readonly ISaveStore _store;

        /// <summary>Creates the store.</summary>
        public AudioSettingsStore(ISaveStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Reads the saved settings.</summary>
        public AudioSettingsInfo Load()
        {
            AudioSettingsInfo defaults = AudioSettingsInfo.Default;
            return new AudioSettingsInfo(
                LoadSwitch(SaveKeys.MusicOn, defaults.IsMusicOn),
                LoadVolume(SaveKeys.MusicVolume, defaults.MusicVolume),
                LoadSwitch(SaveKeys.SfxOn, defaults.IsSfxOn),
                LoadVolume(SaveKeys.SfxVolume, defaults.SfxVolume));
        }

        /// <summary>Writes the settings to disk.</summary>
        public void Save(AudioSettingsInfo settings)
        {
            _store.SetInt(SaveKeys.MusicOn, settings.IsMusicOn ? On : Off);
            _store.SetFloat(SaveKeys.MusicVolume, settings.MusicVolume);
            _store.SetInt(SaveKeys.SfxOn, settings.IsSfxOn ? On : Off);
            _store.SetFloat(SaveKeys.SfxVolume, settings.SfxVolume);
            _store.Save();
        }

        private bool LoadSwitch(string key, bool fallback)
        {
            int value = _store.GetInt(key, fallback ? On : Off);
            return value == On || (value != Off && fallback);
        }

        private float LoadVolume(string key, float fallback)
        {
            float value = _store.GetFloat(key, fallback);
            return value >= 0f && value <= 1f ? value : fallback; // NaN fails both
        }
    }
}
