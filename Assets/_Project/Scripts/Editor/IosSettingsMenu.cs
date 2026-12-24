using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.iOS;

namespace Game.Editor
{
    /// <summary>
    /// Menu command that applies the iOS release settings through the PlayerSettings API. Safe to run repeatedly.
    /// It never switches platform and works without iOS Build Support installed.
    /// </summary>
    /// <remarks>
    /// Version and orientation are shared by every platform, so this only reads them. The build number and the
    /// signing belong to the iOS workflow on GitHub.
    /// </remarks>
    public static class IosSettingsMenu
    {
        private const string MenuPath = "Voltwreck/Apply iOS Settings";

        internal const string BundleId = "com.yelapps.voltwreck";

        // The lowest version Unity 6.3 supports, and Apple's minimum for uploads from April 2027.
        internal const string MinOsVersion = "15.0";

        // PlayerSettings.SetArchitecture takes a plain number. 1 = ARM64, the only choice on iOS.
        private const int Arm64 = 1;

        [MenuItem(MenuPath)]
        private static void ApplyAndSave()
        {
            Apply();

            // PlayerSettings changes live in memory until the project is saved.
            AssetDatabase.SaveAssets();

            Debug.Log($"iOS settings applied: {BundleId} {PlayerSettings.bundleVersion}, IL2CPP, ARM64, "
                + $"iOS {MinOsVersion}+, iPhone only.");
            if (!IsLandscapeOnly())
            {
                Debug.LogWarning("The project is not landscape only. Run Voltwreck > Apply Android Settings, "
                    + "which sets the orientation for every platform.");
            }
        }

        /// <summary>Applies the settings without saving the project. The build on GitHub uses this too.</summary>
        internal static void Apply()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetArchitecture(NamedBuildTarget.iOS, Arm64);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetOSVersionString = MinOsVersion;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;

            // The thumbs play near the screen edges. With this, iOS needs a second swipe to leave the game or open
            // the notifications. Unity ignores it while the home indicator is hidden, so that stays visible.
            PlayerSettings.iOS.hideHomeButton = false;
            PlayerSettings.iOS.deferSystemGesturesMode = SystemGestureDeferMode.All;
        }

        /// <summary>Whether the shared orientation settings allow landscape and nothing else.</summary>
        internal static bool IsLandscapeOnly()
        {
            UIOrientation orientation = PlayerSettings.defaultInterfaceOrientation;
            if (orientation != UIOrientation.AutoRotation)
            {
                return orientation == UIOrientation.LandscapeLeft || orientation == UIOrientation.LandscapeRight;
            }

            return (PlayerSettings.allowedAutorotateToLandscapeLeft || PlayerSettings.allowedAutorotateToLandscapeRight)
                && !PlayerSettings.allowedAutorotateToPortrait
                && !PlayerSettings.allowedAutorotateToPortraitUpsideDown;
        }
    }
}
