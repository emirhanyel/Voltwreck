using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;

namespace Game.Editor.Performance
{
    /// <summary>
    /// Turns a performance test build into an app of its own ("Voltwreck PERF", package ending in .perf), so it
    /// installs next to the one from Google Play and can't be mistaken for it.
    /// </summary>
    /// <remarks>
    /// Edits the Gradle project that Unity generates, not the project settings. Unity can reuse those files in the
    /// next build, so a normal build takes the changes back.
    /// </remarks>
    public sealed class AndroidTestApp : IPostGenerateGradleAndroidProject
    {
        internal const string AppName = "Voltwreck PERF";

        private const string NormalLabel = "android:label=\"@string/app_name\"";
        private const string TestLabel = "android:label=\"" + AppName + "\"";

        // Gradle adds these to the package and the version.
        private const string Suffixes = " applicationIdSuffix \".perf\"; versionNameSuffix \"-perf\"";

        private static readonly Regex DefaultConfig = new Regex(@"\bdefaultConfig\s*\{");

        int IOrderedCallback.callbackOrder => 0;

        /// <inheritdoc />
        /// <param name="path">The unityLibrary folder. The app itself is in the launcher folder next to it.</param>
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            bool isOn = PerformanceBuild.IsOn(BuildTarget.Android);
            string launcher = Path.Combine(path, "..", "launcher");
            Rewrite(Path.Combine(launcher, "build.gradle"), text => EditGradle(text, isOn));
            Rewrite(Path.Combine(launcher, "src", "main", "AndroidManifest.xml"), text => EditManifest(text, isOn));
        }

        /// <summary>Adds the suffixes to build.gradle, or removes them. Safe to repeat.</summary>
        internal static string EditGradle(string text, bool isOn)
        {
            string normal = text.Replace(Suffixes, string.Empty);
            if (!isOn)
            {
                return normal;
            }

            Match match = DefaultConfig.Match(normal);
            return match.Success
                ? normal.Insert(match.Index + match.Length, Suffixes)
                : throw new BuildFailedException("Can't name the test app: build.gradle has no defaultConfig block.");
        }

        /// <summary>Changes the app's name in the manifest, or restores it. Safe to repeat.</summary>
        internal static string EditManifest(string text, bool isOn)
        {
            string normal = text.Replace(TestLabel, NormalLabel);
            if (!isOn)
            {
                return normal;
            }

            return normal.Contains(NormalLabel)
                ? normal.Replace(NormalLabel, TestLabel)
                : throw new BuildFailedException("Can't name the test app: the launcher manifest has no app name.");
        }

        private static void Rewrite(string file, System.Func<string, string> edit)
        {
            string before = File.ReadAllText(file);
            string after = edit(before);
            if (after != before)
            {
                File.WriteAllText(file, after);
            }
        }
    }
}
