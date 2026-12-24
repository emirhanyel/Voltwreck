using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Exports the Xcode project. Called by .github/workflows/ios-testflight.yml with Unity's -executeMethod, not by a
    /// menu.
    /// </summary>
    /// <remarks>
    /// Every problem throws: in batch mode Unity then exits with an error code, which makes the job fail.
    /// </remarks>
    public static class IosExport
    {
        // GameCI passes the output folder under this name.
        internal const string OutputArgument = "-customBuildPath";

        // Unity always gives the project this name.
        internal const string XcodeProject = "Unity-iPhone.xcodeproj";

        /// <summary>Applies the iOS settings and exports the scenes that are enabled in the build settings.</summary>
        public static void Run()
        {
            string output = ReadOutputPath(Environment.GetCommandLineArgs());
            IosSettingsMenu.Apply();
            if (!IosSettingsMenu.IsLandscapeOnly())
            {
                throw new BuildFailedException("The project must be landscape only.");
            }

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.iOS,
                options = BuildOptions.None,
            });

            CheckResult(report.summary.result, report.summary.totalErrors, output);
            Debug.Log($"Exported the Xcode project of version {PlayerSettings.bundleVersion} to '{output}'.");
        }

        /// <summary>Finds the output folder in Unity's command line.</summary>
        internal static string ReadOutputPath(string[] arguments)
        {
            int index = Array.IndexOf(arguments, OutputArgument);
            string path = index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : string.Empty;
            if (string.IsNullOrWhiteSpace(path) || path.StartsWith("-"))
            {
                throw new BuildFailedException($"Missing {OutputArgument} <folder>.");
            }

            return path;
        }

        /// <summary>Throws unless the build succeeded and the Xcode project is really there.</summary>
        internal static void CheckResult(BuildResult result, int errors, string output)
        {
            if (result != BuildResult.Succeeded)
            {
                throw new BuildFailedException($"The iOS export ended with '{result}' and {errors} error(s).");
            }

            string project = Path.Combine(output, XcodeProject);
            if (!Directory.Exists(project)) // an .xcodeproj is a folder
            {
                throw new BuildFailedException($"The export reported success, but '{project}' does not exist.");
            }
        }
    }
}
