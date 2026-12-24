namespace Game.Services.Saving
{
    /// <summary>Small key-value storage that survives an app restart.</summary>
    public interface ISaveStore
    {
        /// <summary>Reads a whole number.</summary>
        /// <param name="key">One of <see cref="SaveKeys"/>.</param>
        /// <param name="fallback">Returned if the key is missing or its value is not valid.</param>
        int GetInt(string key, int fallback);

        /// <summary>Reads a decimal number.</summary>
        /// <param name="key">One of <see cref="SaveKeys"/>.</param>
        /// <param name="fallback">Returned if the key is missing or its value is not valid.</param>
        float GetFloat(string key, float fallback);

        /// <summary>Changes a whole number in memory. Call <see cref="Save"/> to keep it.</summary>
        void SetInt(string key, int value);

        /// <summary>Changes a decimal number in memory. Call <see cref="Save"/> to keep it.</summary>
        void SetFloat(string key, float value);

        /// <summary>Removes a key in memory. Call <see cref="Save"/> to keep the change.</summary>
        void Delete(string key);

        /// <summary>Writes all changes to disk. Slow: not for every frame.</summary>
        void Save();
    }
}
