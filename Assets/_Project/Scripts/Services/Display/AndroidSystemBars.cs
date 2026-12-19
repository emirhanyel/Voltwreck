#if UNITY_ANDROID
using System;
using UnityEngine;
using UnityEngine.Android;

namespace Game.Services.Display
{
    /// <summary>Hides the Android status and navigation bars (immersive fullscreen).</summary>
    /// <remarks>
    /// Unity already does this at launch and when the window regains focus, but not when the bars come back
    /// without a focus change. These are the same Android calls Unity makes. A swipe from the screen edge
    /// still shows the bars for a moment; Android then hides them again.
    /// </remarks>
    public sealed class AndroidSystemBars : ISystemBars
    {
        // Android 11. WindowInsetsController replaced the older system UI flags there.
        private const int InsetsControllerSdk = 30;

        // WindowInsetsController.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE
        private const int ShowTransientBarsBySwipe = 2;

        // android.view.View: LAYOUT_STABLE | LAYOUT_HIDE_NAVIGATION | LAYOUT_FULLSCREEN
        //                    | HIDE_NAVIGATION | FULLSCREEN | IMMERSIVE_STICKY
        private const int ImmersiveStickyFlags = 0x100 | 0x200 | 0x400 | 0x2 | 0x4 | 0x1000;

        private readonly Action _hide = HideOnUiThread;

        /// <inheritdoc />
        public void Hide()
        {
            // Android only lets its UI thread touch views; Unity scripts run on another thread.
            AndroidApplication.InvokeOnUIThread(_hide);
        }

        private static void HideOnUiThread()
        {
            try
            {
                // Shared object owned by Unity: not disposed here.
                AndroidJavaObject activity = AndroidApplication.currentActivity;
                using AndroidJavaObject window = activity?.Call<AndroidJavaObject>("getWindow");
                using AndroidJavaObject view = window?.Call<AndroidJavaObject>("getDecorView");
                if (view == null)
                {
                    return;
                }

                using var version = new AndroidJavaClass("android.os.Build$VERSION");
                if (version.GetStatic<int>("SDK_INT") >= InsetsControllerSdk)
                {
                    HideWithInsetsController(view);
                }
                else
                {
                    int flags = view.Call<int>("getSystemUiVisibility");
                    view.Call("setSystemUiVisibility", flags | ImmersiveStickyFlags);
                }
            }
            catch (AndroidJavaException exception)
            {
                // Visible bars are only cosmetic, so never let this break the game.
                Debug.LogException(exception);
            }
        }

        private static void HideWithInsetsController(AndroidJavaObject view)
        {
            using AndroidJavaObject controller = view.Call<AndroidJavaObject>("getWindowInsetsController");
            if (controller == null)
            {
                return; // the view is not attached to a window yet
            }

            using var insetTypes = new AndroidJavaClass("android.view.WindowInsets$Type");
            controller.Call("setSystemBarsBehavior", ShowTransientBarsBySwipe);
            controller.Call("hide", insetTypes.CallStatic<int>("systemBars"));
        }
    }
}
#endif
