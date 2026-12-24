using System;
using System.Collections;
using Game.Core.Events;
using Game.Gameplay.Enemies;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// Plays the real game scene, because a restart reloads it: only that shows whether something is left over.
    /// Drives the game through its channel assets, like the buttons do. The scene is never saved.
    /// </summary>
    public class RestartFromPauseTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string DataFolder = "Assets/_Project/Data/";
        private const float TimeoutSeconds = 30f;

        private GamePhaseChangedEventChannelSO _phaseChanged;
        private IntEventChannelSO _scoreChanged;
        private GamePhase _phase;
        private int _score;
        private int _enemiesAtStart;
        private int _bulletsAtStart;

        [SetUp]
        public void SetUp()
        {
            SceneSaveStore.Use();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_phaseChanged != null)
            {
                _phaseChanged.OnEventRaised -= OnPhaseChanged;
                _scoreChanged.OnEventRaised -= OnScoreChanged;
            }

            if (Application.isPlaying)
            {
                yield return new ExitPlayMode();
            }

            SceneSaveStore.Remove();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [UnityTest]
        public IEnumerator Restart_WhilePaused_StartsACleanRun()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            yield return new EnterPlayMode();

            _phaseChanged = Load<GamePhaseChangedEventChannelSO>("GamePhaseChangedChannel");
            _scoreChanged = Load<IntEventChannelSO>("ScoreChangedChannel");
            _phaseChanged.OnEventRaised += OnPhaseChanged;
            _scoreChanged.OnEventRaised += OnScoreChanged;
            yield return null; // every Start has run

            // A run with an upgrade, a score, an enemy and a bullet, then paused.
            Load<VoidEventChannelSO>("PlayRequestedChannel").Raise();
            Assert.AreEqual(GamePhase.Playing, _phase);
            var oldPlayer = Object.FindAnyObjectByType<PlayerController>();
            string freshStats = Describe(oldPlayer.Stats);
            Load<VoidEventChannelSO>("WaveClearedChannel").Raise();
            Assert.AreEqual(GamePhase.UpgradeSelect, _phase);
            Load<IntEventChannelSO>("UpgradeChosenChannel").Raise(0);
            Assert.AreNotEqual(freshStats, Describe(oldPlayer.Stats), "the upgrade must count");
            yield return WaitUntil(() => Object.FindAnyObjectByType<Enemy>() != null, "an enemy");

            Load<EnemyKilledEventChannelSO>("EnemyKilledChannel").Raise(new EnemyKilledInfo(Vector2.zero, 10));
            Load<ProjectileLaunchEventChannelSO>("EnemyProjectileLaunchChannel")
                .Raise(new ProjectileLaunchRequest(Vector2.zero, Vector2.right, 0.1f, 60f, 1f));
            var oldEnemy = Object.FindAnyObjectByType<Enemy>();
            var oldBullet = Object.FindAnyObjectByType<Projectile>();
            Assert.IsNotNull(oldBullet);
            Assert.AreEqual(10, _score);

            Load<VoidEventChannelSO>("PauseRequestedChannel").Raise();
            Assert.AreEqual(GamePhase.Paused, _phase);
            Assert.AreEqual(0f, Time.timeScale);
            _enemiesAtStart = _bulletsAtStart = -1; // must be counted again

            Load<VoidEventChannelSO>("RestartRequestedChannel").Raise();
            Assert.AreEqual(1f, Time.timeScale);
            yield return WaitUntil(() => _phase == GamePhase.Playing, "the new run, without the menu");

            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(0, _score);
            Assert.IsTrue(oldPlayer == null && oldEnemy == null && oldBullet == null, "the old scene must be gone");
            Assert.AreEqual(0, _enemiesAtStart, "enemies");
            Assert.AreEqual(0, _bulletsAtStart, "bullets");
            Assert.AreEqual(freshStats, Describe(Object.FindAnyObjectByType<PlayerController>().Stats), "upgrades");
        }

        private static IEnumerator WaitUntil(Func<bool> condition, string what)
        {
            double end = EditorApplication.timeSinceStartup + TimeoutSeconds;
            while (!condition())
            {
                Assert.Less(EditorApplication.timeSinceStartup, end, $"timed out waiting for {what}");
                yield return null;
            }
        }

        // Every stat an upgrade can change.
        private static string Describe(PlayerStats stats)
        {
            WeaponStats weapon = stats.Weapon;
            return string.Join(" | ", stats.MaxHealth.Value, stats.MoveSpeed.Value, stats.HealthPerKill.Value,
                weapon.FireRate.Value, weapon.Damage.Value, weapon.ProjectileSpeed.Value,
                weapon.ProjectileLifetime.Value, weapon.ProjectileCount.Value, weapon.Pierce.Value);
        }

        private static T Load<T>(string name) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(DataFolder + name + ".asset");
            Assert.IsNotNull(asset, name);
            return asset;
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            _phase = phase;
            if (phase == GamePhase.Playing)
            {
                // Counted here, because wave 1 spawns its first enemy in the very first frame of a run.
                _enemiesAtStart = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
                _bulletsAtStart = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length;
            }
        }

        private void OnScoreChanged(int score)
        {
            _score = score;
        }
    }
}
