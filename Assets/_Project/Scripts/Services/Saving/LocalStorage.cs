// The functions only exist in a WebGL build. UNITY_WEBGL alone is also defined in the Editor.
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace Game.Services.Saving
{
    /// <summary>The browser's localStorage, through LocalStorage.jslib, which also handles a blocked or full storage.</summary>
    internal sealed class LocalStorage : IBrowserStorage
    {
        /// <inheritdoc />
        public string Read(string key)
        {
            return VoltwreckStorageRead(key);
        }

        /// <inheritdoc />
        public void Write(string key, string value)
        {
            VoltwreckStorageWrite(key, value);
        }

        /// <inheritdoc />
        public void Remove(string key)
        {
            VoltwreckStorageRemove(key);
        }

        // "__Internal": linked into the build itself, not loaded from a separate library.
        [DllImport("__Internal")]
        private static extern string VoltwreckStorageRead(string key);

        [DllImport("__Internal")]
        private static extern void VoltwreckStorageWrite(string key, string value);

        [DllImport("__Internal")]
        private static extern void VoltwreckStorageRemove(string key);
    }
}
#endif
