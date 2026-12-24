using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Core.Events;
using Game.Core.Stats;
using Game.Editor.Enemies;
using Game.Editor.Ui;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Waves;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>The boss as Set Up Boss builds it, in memory: references, starting values, death, and a missing boss.</summary>
    public class BossSetupTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";

        private readonly List<Object> _created = new List<Object>();
        private BossPrefabAssets _assets;

        [SetUp]
        public void SetUp()
        {
            CreateAssets();
        }

        private void CreateAssets()
        {
            BossConfigSO config = BossAssetFactory.CreateConfig();
            _created.Add(config);
            var material = new Material(Shader.Find("Sprites/Default"));
            _created.Add(material);
            var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), Vector2.one * 0.5f);
            _created.Add(sprite);
            _assets = new BossPrefabAssets
            {
                Config = config,
                Navigation = Create<NavigationConfigSO>(),
                Sprite = sprite,
                Shadow = sprite,
                TelegraphOverlay = material,
                SpriteMaterial = material,
                FlashMaterial = material,
                Killed = Create<EnemyKilledEventChannelSO>(),
                Launch = Create<ProjectileLaunchEventChannelSO>(),
                HealthChanged = Create<HealthChangedEventChannelSO>(),
                Defeated = Create<BossDefeatedEventChannelSO>(),
                Moved = Create<ScreenPositionEventChannelSO>(),
                Summon = Create<EnemySummonEventChannelSO>(),
                Telegraph = Create<VoidEventChannelSO>(),
                PhaseTwo = Create<VoidEventChannelSO>(),
            };
        }

        [TearDown]
        public void TearDown()
        {
            // Throws the changed scene away.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        [Test]
        public void Config_HasTheAgreedStartingValues()
        {
            BossConfigSO config = _assets.Config;

            Assert.AreEqual(4200f, config.MaxHealth);
            Assert.AreEqual(3, config.SpreadBullets);
            Assert.AreEqual(12, config.RingBullets);
            Assert.AreEqual(2, config.ChaserCount);
            Assert.AreEqual(1, config.GunnerCount);
            Assert.AreEqual(1f, config.DeathSeconds);
            Assert.Greater(config.MaxLivingSummons, 0);
            Assert.Greater(config.PhaseTwoSpeedFactor, 1f);
            Assert.IsNotNull(config.CreateBrain());
        }

        [Test]
        public void Boss_HasEveryReference()
        {
            GameObject boss = BossAssetFactory.CreateBoss(_assets);

            foreach (MonoBehaviour behaviour in boss.GetComponents<MonoBehaviour>())
            {
                using (var serialized = new SerializedObject(behaviour))
                {
                    SerializedProperty property = serialized.GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            Assert.IsTrue(property.objectReferenceValue != null, $"{behaviour.GetType().Name}.{property.propertyPath}");
                        }
                    }
                }
            }
        }

        [Test]
        public void WiringAgain_AddsNothing_AndKeepsTheLook()
        {
            GameObject boss = BossAssetFactory.CreateBoss(_assets);
            int components = boss.GetComponentsInChildren<Component>(true).Length;
            Assert.AreEqual(Vector3.one, boss.transform.Find("Visual").localScale);
            var renderer = boss.transform.Find("Visual").GetComponent<SpriteRenderer>();
            renderer.color = Color.green;
            renderer.transform.localScale = Vector3.one * 3f;

            BossAssetFactory.Wire(boss, _assets);

            Assert.AreEqual(components, boss.GetComponentsInChildren<Component>(true).Length);
            Assert.AreEqual(Color.green, renderer.color);
            Assert.AreEqual(Vector3.one * 3f, renderer.transform.localScale);
        }

        [Test]
        public void BossDeath_KillsItsSummons_AndReportsHealthAndDefeatOnce()
        {
            var summons = new List<Enemy>();
            int kills = 0;
            int defeats = 0;
            float lastHealth = -1f;
            _assets.Summon.OnEventRaised += request =>
            {
                Enemy summon = CreateSummon();
                summons.Add(summon);
                request.OnSpawned(summon);
            };
            _assets.Killed.OnEventRaised += _ => kills++;
            _assets.HealthChanged.OnEventRaised += info => lastHealth = info.Current;
            _assets.Defeated.OnEventRaised += info =>
            {
                defeats++;
                Assert.AreEqual(1f, info.Seconds);
                Assert.IsNotNull(info.Look);
            };

            Enemy boss = SpawnBoss();
            var summoner = boss.GetComponent<BossSummoner>();
            Assert.AreEqual(4200f, lastHealth);

            summoner.Summon(_assets.Config, 2);
            summons[0].Kill();
            Assert.AreEqual(1, summoner.LivingCount);

            summoner.Summon(_assets.Config, 10);
            Assert.AreEqual(_assets.Config.MaxLivingSummons, summoner.LivingCount);
            Assert.IsFalse(summoner.HasRoom);
            Assert.AreEqual(0, defeats);

            boss.GetComponent<Health>().TakeDamage(5000f);

            Assert.AreEqual(0, summoner.LivingCount);
            Assert.AreEqual(summons.Count + 1, kills, "every summon and the boss, once each");
            Assert.AreEqual(1, defeats);
            Assert.AreEqual(0f, lastHealth);
            foreach (Enemy summon in summons)
            {
                Assert.IsFalse(summon.gameObject.activeSelf);
            }
        }

        [Test]
        public void DashThatHits_CostsOnlyTheDash_UntilTheRecoveryIsOver()
        {
            const float Step = 0.02f;
            var player = new GameObject("Player") { layer = LayerMask.NameToLayer("Player") };
            var playerCollider = player.AddComponent<CircleCollider2D>();
            playerCollider.radius = 0.5f;
            player.transform.position = new Vector3(1.45f, 0f, 0f); // touches the boss
            var playerHealth = player.AddComponent<Health>();
            playerHealth.Initialize(new Stat(100f));

            var enemy = BossAssetFactory.CreateBoss(_assets).GetComponent<Enemy>();
            enemy.Initialize(_assets.Config, null);
            enemy.Spawn(player.transform);
            enemy.GetComponent<Health>().TakeDamage(2500f); // phase 2, which starts with a dash
            var boss = enemy.GetComponent<BossController>();
            var contact = enemy.GetComponent<ContactDamage>();
            var bossCollider = enemy.GetComponent<CircleCollider2D>();
            Physics2D.SyncTransforms();

            for (int i = 0; i < 500 && boss.State != BossState.Dash; i++)
            {
                boss.Step(Step);
            }

            Assert.AreEqual(BossState.Dash, boss.State);
            int recoverSteps = 0;
            while (boss.State == BossState.Dash || boss.State == BossState.Recover)
            {
                recoverSteps += boss.State == BossState.Recover ? 1 : 0;
                Touch();
                boss.Step(Step);
            }

            Assert.AreEqual(0.9f, recoverSteps * Step, 0.05f, "the whole recovery was tested");
            Assert.AreEqual(75f, playerHealth.Model.Current, "25 for the dash, nothing after it");

            Touch();
            Assert.AreEqual(60f, playerHealth.Model.Current, "normal contact damage is back");

            // What Unity's collision messages and FixedUpdate do in the game.
            void Touch()
            {
                contact.Tick(Step);
                Assert.IsTrue(bossCollider.IsTouching(playerCollider) || bossCollider.Distance(playerCollider).isOverlapped);
                contact.TryDamage(playerCollider);
            }
        }

        [Test]
        public void EveryWindUp_AndPhaseTwo_AreAnnouncedOnce()
        {
            int telegraphs = 0;
            int phaseTwos = 0;
            int windUps = 0;
            _assets.Telegraph.OnEventRaised += () => telegraphs++;
            _assets.PhaseTwo.OnEventRaised += () => phaseTwos++;
            Enemy enemy = SpawnBoss(new Vector3(5f, 0f, 0f));
            var boss = enemy.GetComponent<BossController>();
            BossState last = boss.State;

            Run(500);
            Assert.Greater(windUps, 0);
            Assert.AreEqual(windUps, telegraphs, "phase one");
            Assert.AreEqual(0, phaseTwos);

            enemy.GetComponent<Health>().TakeDamage(2500f);
            Run(500);
            Assert.AreEqual(windUps, telegraphs, "phase two");
            Assert.AreEqual(1, phaseTwos);

            void Run(int steps)
            {
                for (int i = 0; i < steps; i++)
                {
                    boss.Step(0.02f);
                    windUps += boss.State == BossState.WindUp && last != BossState.WindUp ? 1 : 0;
                    last = boss.State;
                }
            }
        }

        [TestCase(BossState.Approach, 15f)]
        [TestCase(BossState.WindUp, 15f)]
        [TestCase(BossState.Dash, 25f)]
        [TestCase(BossState.Recover, 0f)]
        [TestCase(BossState.PhaseChange, 15f)]
        public void ContactRule_DependsOnTheState(BossState state, float expected)
        {
            Assert.AreEqual(expected, BossContactRule.Damage(state, 15f, 25f));
        }

        [Test]
        public void InvulnerableHealth_IgnoresDamage()
        {
            var health = new GameObject("Player").AddComponent<Health>();
            health.Initialize(new Stat(100f));

            health.IsInvulnerable = true;
            health.TakeDamage(500f);

            Assert.AreEqual(100f, health.Model.Current);
        }

        [Test]
        public void MakeBossWave_ReplacesTheEnemies_ThenKeepsChanges()
        {
            var wave = Create<WaveDefinitionSO>();

            BossSetupMenu.MakeBossWave(wave, _assets.Config);
            SerializedWiring.Set(wave, "_maxAlive", 7);
            BossSetupMenu.MakeBossWave(wave, _assets.Config);

            WaveSpec spec = wave.CreateSpec();
            Assert.IsTrue(spec.IsBossWave);
            Assert.AreEqual(1, spec.TotalCount);
            Assert.AreEqual(_assets.Config, spec.Entries[0].Enemy);
            Assert.AreEqual(7, spec.MaxAlive);
        }

        [Test]
        public void MissingBossPool_LogsTheMenu_AndNeverWins()
        {
            WaveSpawner spawner = OpenSceneWithBossWave();
            var error = new Regex("Wave 1 can't spawn its boss.*Voltwreck > Enemies > Set Up Boss");
            Assert.IsTrue(_assets.Config != null, "the wave must have a boss, only its pool is missing");
            LogAssert.Expect(LogType.Error, error);
            spawner.Initialize();

            int cleared = 0;
            WaveScheduler scheduler = spawner.Scheduler;
            scheduler.AllWavesCleared += () => cleared++;
            LogAssert.Expect(LogType.Error, error);
            scheduler.Begin();
            for (int i = 0; i < 1000; i++)
            {
                scheduler.Tick(1f);
            }

            Assert.AreEqual(0, cleared);
            Assert.AreEqual(WavePhase.Spawning, scheduler.Phase);
        }

        [Test]
        public void AddPool_Twice_AddsOne_AndTheSpawnerAcceptsTheBossWave()
        {
            WaveSpawner spawner = OpenSceneWithBossWave();

            BossSetupMenu.AddPool(spawner, _assets.Config);
            BossSetupMenu.AddPool(spawner, _assets.Config);

            int pools = 0;
            foreach (EnemyPool pool in Object.FindObjectsByType<EnemyPool>(FindObjectsSortMode.None))
            {
                pools += pool.Definition == _assets.Config ? 1 : 0;
            }

            Assert.AreEqual(1, pools);
            spawner.Initialize(); // an error log would fail the test
        }

        private T Create<T>() where T : ScriptableObject
        {
            var created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }

        // The real scene, but its only wave is the boss.
        private WaveSpawner OpenSceneWithBossWave()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CreateAssets(); // opening a scene destroys the ones made in memory before
            var wave = Create<WaveDefinitionSO>();
            BossSetupMenu.MakeBossWave(wave, _assets.Config);
            var set = Create<WaveSetSO>();
            SerializedWiring.Set(set, "_waves", new Object[] { wave });

            WaveSpawner spawner = UiSceneWiring.Find<WaveSpawner>();
            SerializedWiring.Set(spawner, "_waveSet", set);
            return spawner;
        }

        private Enemy SpawnBoss(Vector3 playerPosition = default)
        {
            var boss = BossAssetFactory.CreateBoss(_assets).GetComponent<Enemy>();
            boss.Initialize(_assets.Config, null);
            Transform player = new GameObject("Player").transform;
            player.position = playerPosition;
            boss.Spawn(player);
            return boss;
        }

        private Enemy CreateSummon()
        {
            var go = new GameObject("Summon", typeof(Rigidbody2D));
            var enemy = go.AddComponent<Enemy>();
            SerializedWiring.Set(enemy, "_health", go.AddComponent<Health>());
            SerializedWiring.Set(enemy, "_contactDamage", go.AddComponent<ContactDamage>());
            SerializedWiring.Set(enemy, "_killedChannel", _assets.Killed);
            enemy.Initialize(_assets.Config, null);
            enemy.Spawn(null);
            return enemy;
        }
    }
}
