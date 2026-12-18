using UnityEngine;

namespace Game.Services.Performance
{
    /// <summary>Decides which platforms need an explicit target frame rate. Pure logic, no side effects.</summary>
    public static class FrameRatePolicy
    {
        /// <summary>Target frame rate of the native mobile apps, in frames per second.</summary>
        public const int MobileFrameRate = 60;

        /// <summary>
        /// Gets the frame rate to set on a platform. Native Android and iOS default to 30 fps and need one.
        /// Everything else keeps Unity's default, including WebGL in a mobile browser, which reports
        /// <see cref="RuntimePlatform.WebGLPlayer"/> and is already paced by the browser.
        /// </summary>
        /// <param name="platform">The running platform, normally <c>Application.platform</c>.</param>
        /// <param name="frameRate">The target frame rate, or 0 when there is none to set.</param>
        /// <returns>True if <paramref name="frameRate"/> should be applied.</returns>
        public static bool TryGetTarget(RuntimePlatform platform, out int frameRate)
        {
            bool isNativeMobile = platform == RuntimePlatform.Android || platform == RuntimePlatform.IPhonePlayer;
            frameRate = isNativeMobile ? MobileFrameRate : 0;
            return isNativeMobile;
        }
    }
}
