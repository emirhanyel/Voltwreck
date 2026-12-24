using UnityEngine;

namespace Game.Services.Saving
{
    /// <summary>Picks the <see cref="ISaveStore"/> implementation for the running platform.</summary>
    public static class SaveStoreFactory
    {
        /// <summary>Creates the implementation for a platform.</summary>
        /// <param name="platform">The running platform, normally <c>Application.platform</c>.</param>
        public static ISaveStore Create(RuntimePlatform platform)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (platform == RuntimePlatform.WebGLPlayer)
            {
                return new BrowserSaveStore(new LocalStorage());
            }
#endif
            return new PlayerPrefsSaveStore();
        }
    }
}
