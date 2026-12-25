using System.Collections.Generic;
using Game.Core.Events;
using Game.Diagnostics;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using Game.Gameplay.Weapons;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Performance
{
    /// <summary>
    /// Adds the <see cref="FrameRecorder"/> to the game scene while a performance test build is made, or when Play
    /// mode starts with the recorder on. Unity works on a copy here, so the scene file never changes.
    /// </summary>
    // Unity reuses a scene it built before, unless this number changes. So the two kinds of build need their own.
#if VOLTWRECK_PERF
    [BuildCallbackVersion(2)]
#else
    [BuildCallbackVersion(1)]
#endif
    public sealed class FrameRecorderInstaller : IProcessSceneWithReport
    {
        private const string DataFolder = "Assets/_Project/Data/";

        int IOrderedCallback.callbackOrder => 0;

        /// <inheritdoc />
        public void OnProcessScene(Scene scene, BuildReport report)
        {
            // There is no report when Play mode starts.
            BuildTarget target = report != null ? report.summary.platform : EditorUserBuildSettings.activeBuildTarget;
            Install(scene, PerformanceBuild.IsOn(target));
        }

        /// <summary>Adds the recorder to a game scene. Does nothing when it is off or the scene has no pools.</summary>
        /// <returns>The recorder, or null.</returns>
        internal static FrameRecorder Install(Scene scene, bool isOn)
        {
            if (!isOn)
            {
                return null;
            }

            EnemyPool[] enemies = FindAll<EnemyPool>(scene);
            ProjectilePool[] projectiles = FindAll<ProjectilePool>(scene);
            if (enemies.Length == 0 || projectiles.Length == 0)
            {
                return null;
            }

            // Inactive until everything is connected, or Play mode would call Awake and OnEnable too early.
            var host = new GameObject(nameof(FrameRecorder));
            host.SetActive(false);
            SceneManager.MoveGameObjectToScene(host, scene);
            FrameRecorder recorder = host.AddComponent<FrameRecorder>();
            SerializedWiring.Set(recorder, "_phaseChanged", Load<GamePhaseChangedEventChannelSO>("GamePhaseChangedChannel"));
            SerializedWiring.Set(recorder, "_waveChanged", Load<WaveChangedEventChannelSO>("WaveChangedChannel"));
            SerializedWiring.Set(recorder, "_runEnded", Load<RunEndedEventChannelSO>("RunEndedChannel"));
            SerializedWiring.Set(recorder, "_enemyPools", enemies);
            SerializedWiring.Set(recorder, "_projectilePools", projectiles);
            host.SetActive(true);
            return recorder;
        }

        private static T[] FindAll<T>(Scene scene) where T : Component
        {
            var found = new List<T>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                found.AddRange(root.GetComponentsInChildren<T>(true));
            }

            return found.ToArray();
        }

        private static T Load<T>(string name) where T : ScriptableObject
        {
            string path = DataFolder + name + ".asset";
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            return asset != null ? asset : throw new BuildFailedException($"The frame recorder needs '{path}'.");
        }
    }
}
