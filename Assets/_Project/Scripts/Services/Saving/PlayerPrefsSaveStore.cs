using UnityEngine;

namespace Game.Services.Saving
{
    /// <summary>Saves with Unity's PlayerPrefs: SharedPreferences on Android, the browser's IndexedDB on WebGL.</summary>
    /// <remarks>
    /// On WebGL the data belongs to the page's address, so a build uploaded to a new address starts empty.
    /// If the storage is full, the game goes on with the values in memory.
    /// </remarks>
    public sealed class PlayerPrefsSaveStore : ISaveStore
    {
        /// <inheritdoc />
        public int GetInt(string key, int fallback)
        {
            return PlayerPrefs.GetInt(key, fallback);
        }

        /// <inheritdoc />
        public float GetFloat(string key, float fallback)
        {
            return PlayerPrefs.GetFloat(key, fallback);
        }

        /// <inheritdoc />
        public void SetInt(string key, int value)
        {
            try
            {
                PlayerPrefs.SetInt(key, value);
            }
            catch (PlayerPrefsException exception)
            {
                Warn(exception);
            }
        }

        /// <inheritdoc />
        public void SetFloat(string key, float value)
        {
            try
            {
                PlayerPrefs.SetFloat(key, value);
            }
            catch (PlayerPrefsException exception)
            {
                Warn(exception);
            }
        }

        /// <inheritdoc />
        public void Delete(string key)
        {
            PlayerPrefs.DeleteKey(key);
        }

        /// <inheritdoc />
        public void Save()
        {
            try
            {
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException exception)
            {
                Warn(exception);
            }
        }

        private static void Warn(PlayerPrefsException exception)
        {
            Debug.LogWarning($"Could not save: {exception.Message}");
        }
    }
}
