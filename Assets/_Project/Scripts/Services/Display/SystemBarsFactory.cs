using UnityEngine;

namespace Game.Services.Display
{
    /// <summary>Picks the <see cref="ISystemBars"/> implementation for the running platform.</summary>
    public static class SystemBarsFactory
    {
        /// <summary>Creates the implementation for a platform.</summary>
        /// <param name="platform">The running platform, normally <c>Application.platform</c>.</param>
        public static ISystemBars Create(RuntimePlatform platform)
        {
#if UNITY_ANDROID
            // UNITY_ANDROID is also defined in the Editor when Android is the build target.
            if (platform == RuntimePlatform.Android)
            {
                return new AndroidSystemBars();
            }
#endif
            return new NullSystemBars();
        }
    }
}
