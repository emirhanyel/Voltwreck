using System.Collections.Generic;

namespace Game.Services.Saving
{
    /// <summary>The Null version of <see cref="ISaveStore"/>: forgets everything when the app closes. Used by tests.</summary>
    public sealed class MemorySaveStore : ISaveStore
    {
        private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

        /// <summary>How often <see cref="Save"/> was called.</summary>
        public int SaveCount { get; private set; }

        /// <summary>Every key that has a value.</summary>
        public IReadOnlyCollection<string> Keys => _values.Keys;

        /// <inheritdoc />
        public int GetInt(string key, int fallback)
        {
            return _values.TryGetValue(key, out object value) && value is int number ? number : fallback;
        }

        /// <inheritdoc />
        public float GetFloat(string key, float fallback)
        {
            return _values.TryGetValue(key, out object value) && value is float number ? number : fallback;
        }

        /// <inheritdoc />
        public void SetInt(string key, int value)
        {
            _values[key] = value;
        }

        /// <inheritdoc />
        public void SetFloat(string key, float value)
        {
            _values[key] = value;
        }

        /// <inheritdoc />
        public void Delete(string key)
        {
            _values.Remove(key);
        }

        /// <inheritdoc />
        public void Save()
        {
            SaveCount++;
        }
    }
}
