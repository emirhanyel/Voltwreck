using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.Editor.Performance
{
    /// <summary>
    /// The switch for performance test builds, and the check that keeps them out of the stores. The switch is the
    /// scripting define <see cref="Define"/>, for Android only. Without it the recorder's assembly isn't compiled.
    /// </summary>
    public sealed class PerformanceBuild : IPreprocessBuildWithReport
    {
        /// <summary>Must match the define constraint in Game.Diagnostics.asmdef.</summary>
        internal const string Define = "VOLTWRECK_PERF";

        // Unity's build runs this for every platform, before anything else happens.
        int IOrderedCallback.callbackOrder => 0;

        /// <summary>Whether a build for this platform is a performance test build.</summary>
        internal static bool IsOn(BuildTarget target)
        {
            if (target != BuildTarget.Android)
            {
                return false;
            }

            PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Android, out string[] defines);
            return Array.IndexOf(defines, Define) >= 0;
        }

        /// <summary>Saves the switch in the project settings.</summary>
        internal static void Set(bool on)
        {
            PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Android, out string[] defines);
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Android, WithDefine(defines, on));
            AssetDatabase.SaveAssets(); // PlayerSettings changes live in memory until the project is saved
        }

        /// <summary>Adds or removes the define and keeps all others.</summary>
        internal static string[] WithDefine(string[] defines, bool on)
        {
            string[] others = defines.Where(define => define != Define).ToArray();
            return on ? others.Append(Define).ToArray() : others;
        }

        /// <summary>Why a build must not happen, or null if it may.</summary>
        internal static string FindProblem(bool isOn, bool isAppBundle, bool isDevelopment)
        {
            if (!isOn)
            {
                return null;
            }

            if (isAppBundle)
            {
                return "The frame recorder is on, so this must not become an app bundle for Google Play. Turn off "
                    + $"{PerformanceMenu.MenuPath}, or turn off Build App Bundle for a test APK.";
            }

            return isDevelopment
                ? "Development builds are slower, so their numbers are wrong. Turn off Development Build."
                : null;
        }

        /// <inheritdoc />
        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
            {
                return;
            }

            bool isOn = IsOn(BuildTarget.Android);
            bool isDevelopment = (report.summary.options & BuildOptions.Development) != 0;
            string problem = FindProblem(isOn, EditorUserBuildSettings.buildAppBundle, isDevelopment);
            if (problem != null)
            {
                throw new BuildFailedException(problem);
            }

            if (isOn)
            {
                Debug.LogWarning($"PERFORMANCE TEST BUILD '{AndroidTestApp.AppName}': contains the frame recorder. "
                    + "Never upload it.");
            }
            else
            {
                Debug.Log("NORMAL BUILD: no frame recorder.");
            }
        }
    }
}
