namespace Game.Services.Saving
{
    /// <summary>The browser's text storage. An interface, so <see cref="BrowserSaveStore"/> can be tested without a browser.</summary>
    /// <remarks>
    /// Implementations never throw: a value the browser refuses must still be readable until the page closes.
    /// </remarks>
    public interface IBrowserStorage
    {
        /// <summary>Reads a text, or null if the key is missing.</summary>
        string Read(string key);

        /// <summary>Writes a text right away.</summary>
        void Write(string key, string value);

        /// <summary>Removes a key right away.</summary>
        void Remove(string key);
    }
}
