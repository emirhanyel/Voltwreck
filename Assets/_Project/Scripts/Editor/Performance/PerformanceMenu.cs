using UnityEditor;
using UnityEngine;

namespace Game.Editor.Performance
{
    /// <summary>Menu entry with a check mark that turns performance test builds on and off.</summary>
    internal static class PerformanceMenu
    {
        internal const string MenuPath = "Voltwreck/Performance/Frame Recorder (Android test build)";

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            bool on = !PerformanceBuild.IsOn(BuildTarget.Android);
            PerformanceBuild.Set(on);
            if (on)
            {
                Debug.LogWarning("Frame recorder ON: Android builds are now performance test builds. Turn it off "
                    + "again before you commit ProjectSettings.asset.");
            }
            else
            {
                Debug.Log("Frame recorder OFF: Android builds are normal again.");
            }
        }

        // Unity calls this each time the menu opens, so the check mark always shows the real state.
        [MenuItem(MenuPath, true)]
        private static bool ShowState()
        {
            Menu.SetChecked(MenuPath, PerformanceBuild.IsOn(BuildTarget.Android));
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
