using System;
using System.Globalization;

namespace Game.Services.Saving
{
    /// <summary>
    /// Saves numbers as text in the browser's storage. Unlike PlayerPrefs, the data does not depend on the page's
    /// address, so it survives a new upload to itch.io.
    /// </summary>
    /// <remarks>
    /// Numbers look the same in every language ("0.5", never "0,5"). The browser writes at once, so
    /// <see cref="Save"/> has nothing left to do.
    /// </remarks>
    public sealed class BrowserSaveStore : ISaveStore
    {
        /// <summary>In front of every key: all games on itch.io can share one storage.</summary>
        public const string KeyPrefix = "com.yelapps.voltwreck.";

        // Nine digits are enough to read back exactly the same float.
        private const string FloatFormat = "G9";

        private readonly IBrowserStorage _storage;

        /// <summary>Creates the store.</summary>
        public BrowserSaveStore(IBrowserStorage storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        /// <inheritdoc />
        public int GetInt(string key, int fallback)
        {
            string text = _storage.Read(KeyPrefix + key);
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
                ? value
                : fallback;
        }

        /// <inheritdoc />
        public float GetFloat(string key, float fallback)
        {
            const NumberStyles Style =
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
            string text = _storage.Read(KeyPrefix + key);
            bool isValid = float.TryParse(text, Style, CultureInfo.InvariantCulture, out float value)
                && !float.IsNaN(value) && !float.IsInfinity(value);
            return isValid ? value : fallback;
        }

        /// <inheritdoc />
        public void SetInt(string key, int value)
        {
            _storage.Write(KeyPrefix + key, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <inheritdoc />
        public void SetFloat(string key, float value)
        {
            _storage.Write(KeyPrefix + key, value.ToString(FloatFormat, CultureInfo.InvariantCulture));
        }

        /// <inheritdoc />
        public void Delete(string key)
        {
            _storage.Remove(KeyPrefix + key);
        }

        /// <inheritdoc />
        public void Save()
        {
        }
    }
}
