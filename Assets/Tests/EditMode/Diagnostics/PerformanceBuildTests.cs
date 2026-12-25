using System.IO;
using System.Linq;
using Game.Core.Events;
using Game.Diagnostics;
using Game.Editor.Performance;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Player;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools.Constraints;

namespace Game.Tests.EditMode.Diagnostics
{
    /// <summary>The switch, the checks and the scene step. Never changes the project settings or the scene file.</summary>
    public class PerformanceBuildTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string CompileFolder = "Temp/PerformanceBuildTests";

        private const string Gradle = "android {\n    defaultConfig {\n        applicationId \"a.b\"\n    }\n}";
        private const string Manifest = "<application android:icon=\"@mipmap/app_icon\" android:label=\"@string/app_name\" />";

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [Test]
        public void Define_IsAddedOnceAndRemoved_AndOthersStay()
        {
            string[] on = PerformanceBuild.WithDefine(new[] { "OTHER" }, true);
            Assert.AreEqual(new[] { "OTHER", "VOLTWRECK_PERF" }, on);
            Assert.AreEqual(on, PerformanceBuild.WithDefine(on, true));
            Assert.AreEqual(new[] { "OTHER" }, PerformanceBuild.WithDefine(on, false));
        }

        [TestCase(BuildTarget.WebGL)]
        [TestCase(BuildTarget.iOS)]
        public void OtherPlatforms_AreNeverTestBuilds(BuildTarget target)
        {
            Assert.IsFalse(PerformanceBuild.IsOn(target));
        }

        [TestCase(false, false, false, true)]
        [TestCase(false, true, true, true)]
        [TestCase(true, false, false, true)]
        [TestCase(true, true, false, false)]
        [TestCase(true, false, true, false)]
        public void TestBuild_MustBeAReleaseApk(bool isOn, bool isAppBundle, bool isDevelopment, bool isAllowed)
        {
            Assert.AreEqual(isAllowed, PerformanceBuild.FindProblem(isOn, isAppBundle, isDevelopment) == null);
        }

        [Test]
        public void Gradle_GetsTheSuffixesOnce_AndANormalBuildRemovesThem()
        {
            string test = AndroidTestApp.EditGradle(Gradle, true);

            StringAssert.Contains("defaultConfig { applicationIdSuffix \".perf\"; versionNameSuffix \"-perf\"\n", test);
            Assert.AreEqual(test, AndroidTestApp.EditGradle(test, true));
            Assert.AreEqual(Gradle, AndroidTestApp.EditGradle(test, false));
            Assert.AreEqual(Gradle, AndroidTestApp.EditGradle(Gradle, false));
            Assert.Throws<BuildFailedException>(() => AndroidTestApp.EditGradle("android { }", true));
        }

        [Test]
        public void Manifest_GetsTheTestName_AndANormalBuildRestoresIt()
        {
            string test = AndroidTestApp.EditManifest(Manifest, true);

            StringAssert.Contains("android:label=\"Voltwreck PERF\"", test);
            Assert.AreEqual(test, AndroidTestApp.EditManifest(test, true));
            Assert.AreEqual(Manifest, AndroidTestApp.EditManifest(test, false));
            Assert.Throws<BuildFailedException>(() => AndroidTestApp.EditManifest("<application />", true));
        }

        [Test]
        public void Scene_WhenOff_StaysAsItIs()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int objects = scene.rootCount;

            Assert.IsNull(FrameRecorderInstaller.Install(scene, false));
            Assert.AreEqual(objects, scene.rootCount);
        }

        [Test]
        public void Scene_WhenOn_ConnectsEveryPool()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            FrameRecorder recorder = FrameRecorderInstaller.Install(scene, true);

            Assert.IsNotNull(recorder);
            Assert.IsTrue(recorder.gameObject.activeSelf);
            Assert.IsNotNull(SerializedWiring.Get<GamePhaseChangedEventChannelSO>(recorder, "_phaseChanged"));
            Assert.IsNotNull(SerializedWiring.Get<WaveChangedEventChannelSO>(recorder, "_waveChanged"));
            Assert.IsNotNull(SerializedWiring.Get<RunEndedEventChannelSO>(recorder, "_runEnded"));
            using (var serialized = new SerializedObject(recorder))
            {
                Assert.AreEqual(Object.FindObjectsByType<EnemyPool>(FindObjectsInactive.Include,
                    FindObjectsSortMode.None).Length, serialized.FindProperty("_enemyPools").arraySize);
                Assert.AreEqual(Object.FindObjectsByType<ProjectilePool>(FindObjectsInactive.Include,
                    FindObjectsSortMode.None).Length, serialized.FindProperty("_projectilePools").arraySize);
            }
        }

        [Test]
        public void SceneWithoutPools_GetsNoRecorder()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Assert.IsNull(FrameRecorderInstaller.Install(scene, true));
        }

        [Test]
        public void RecordingAFrame_DoesNotAllocate()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            FrameRecorder recorder = FrameRecorderInstaller.Install(scene, true);
            recorder.Initialize();
            recorder.Log.BeginWave(1);
            recorder.SetPhase(GamePhase.Playing);
            recorder.RecordFrame(0.016f); // the frame of the switch
            recorder.RecordFrame(0.016f);

            AssertDoesNotAllocate(() => recorder.RecordFrame(0.016f));
            Assert.Greater(recorder.Log.FrameCount, 1, "the frames were not recorded");
        }

        [Test]
        public void ReadingAMemoryCounter_DoesNotAllocate()
        {
            using (var counter = new PeakCounter(PeakCounter.ManagedMemory))
            {
                AssertDoesNotAllocate(() => counter.Sample());
            }
        }

        // The fast version of the test below, for every run.
        [Test]
        public void RecorderAssembly_NeedsAndroidAndTheDefine()
        {
            string json = File.ReadAllText("Assets/_Project/Scripts/Diagnostics/Game.Diagnostics.asmdef");

            StringAssert.Contains("\"includePlatforms\": [\"Android\", \"Editor\"]", json);
            StringAssert.Contains($"\"defineConstraints\": [\"UNITY_EDITOR || {PerformanceBuild.Define}\"]", json);
        }

        // Explicit: takes minutes, so it only runs when chosen in the Test Runner. Run it after changing the assembly.
        // Compiles the scripts like a real build does, for another platform than the active one if necessary.
        [Explicit]
        [TestCase(BuildTarget.Android, false, false)]
        [TestCase(BuildTarget.Android, true, true)]
        [TestCase(BuildTarget.WebGL, true, false)]
        public void Recorder_IsOnlyCompiledIntoAndroidTestBuilds(BuildTarget target, bool withDefine, bool expected)
        {
            BuildTargetGroup group = BuildPipeline.GetBuildTargetGroup(target);
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
            {
                Assert.Ignore($"{target} build support is not installed.");
            }

            if (!withDefine && PerformanceBuild.IsOn(target))
            {
                Assert.Ignore("The frame recorder is turned on in this project.");
            }

            ScriptCompilationResult result;
            try
            {
                result = PlayerBuildInterface.CompilePlayerScripts(new ScriptCompilationSettings
                {
                    target = target,
                    group = group,
                    options = ScriptCompilationOptions.None,
                    extraScriptingDefines = withDefine ? new[] { PerformanceBuild.Define } : new string[0],
                }, CompileFolder);
            }
            finally
            {
                if (Directory.Exists(CompileFolder))
                {
                    Directory.Delete(CompileFolder, true);
                }
            }

            string[] assemblies = result.assemblies.Select(Path.GetFileName).ToArray();
            CollectionAssert.Contains(assemblies, "Game.Gameplay.dll", "the compilation itself failed");
            Assert.AreEqual(expected, assemblies.Contains("Game.Diagnostics.dll"));
        }

        // The first measurements of Unity's constraint can report allocations even for an empty method. A call that
        // really allocates does so every time, so one clean measurement is enough.
        private static void AssertDoesNotAllocate(TestDelegate action)
        {
            Assert.IsTrue(AllocatesEveryTime(() => new FrameLog(1, 1)), "the measurement itself doesn't work");
            Assert.IsFalse(AllocatesEveryTime(action));
        }

        private static bool AllocatesEveryTime(TestDelegate action)
        {
            const int Measurements = 5;
            for (int i = 0; i < Measurements; i++)
            {
                if (!new AllocatingGCMemoryConstraint().ApplyTo(action).IsSuccess)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
