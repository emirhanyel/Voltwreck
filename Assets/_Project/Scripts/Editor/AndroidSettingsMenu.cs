using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Menu command that applies the Android release settings through the PlayerSettings API.
    /// Safe to run repeatedly. It never switches platform and never touches signing.
    /// </summary>
    /// <remarks>
    /// Company, product name, version and orientation are shared by every platform in Unity, so WebGL
    /// sees them too (it ignores orientation). Everything else here is Android-only.
    /// </remarks>
    public static class AndroidSettingsMenu
    {
        private const string MenuPath = "Voltwreck/Apply Android Settings";

        private const string CompanyName = "yelapps";
        private const string ProductName = "Voltwreck";
        private const string PackageName = "com.yelapps.voltwreck";

        // Value of android:appCategory in the Android manifest.
        private const string AppCategory = "game";

        // The source of truth for the version: change it here, then run the menu again.
        internal const string Version = "0.4.0";

        // Google Play rejects a version code it has already seen, so this is only a lower bound. 0.3.0 used 4.
        internal const int MinVersionCode = 5;

        // API 25 (Android 7.1) is the lowest level Unity 6.3 supports.
        private const AndroidSdkVersions MinSdk = AndroidSdkVersions.AndroidApiLevel25;
        private const AndroidSdkVersions TargetSdk = AndroidSdkVersions.AndroidApiLevel36;

        [MenuItem(MenuPath)]
        private static void Apply()
        {
            ApplyShared();
            ApplyAndroid();

            // PlayerSettings changes live in memory until the project is saved.
            AssetDatabase.SaveAssets();

            Debug.Log($"Android settings applied: {PackageName} {Version} "
                + $"(version code {PlayerSettings.Android.bundleVersionCode}), IL2CPP, ARM64, "
                + $"min {MinSdk}, target {TargetSdk}, landscape only.");
        }

        private static void ApplyShared()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = Version;

            // Auto-rotation limited to the two landscape directions, so the phone can be flipped.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        }

        private static void ApplyAndroid()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = MinSdk;
            PlayerSettings.Android.targetSdkVersion = TargetSdk;

            PlayerSettings.Android.bundleVersionCode = NextVersionCode(PlayerSettings.Android.bundleVersionCode);

            // Android 16 ignores orientation locks on large screens, except for apps marked as games.
            PlayerSettings.Android.appCategory = AppCategory;

            // With target API 36, Android 16 stops sending the back key to apps that don't opt out of
            // predictive back. BackButtonRelay needs that key.
            PlayerSettings.Android.predictiveBackSupport = false;
        }

        // Never lowered: running the menu again after later uploads must not reset the code.
        internal static int NextVersionCode(int current)
        {
            return Mathf.Max(current, MinVersionCode);
        }
    }
}
