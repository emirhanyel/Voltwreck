using System.Collections.Generic;
using Game.Editor.Art;
using Game.Editor.Ui;
using Game.Gameplay.Arena;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// The wiring of Apply Volt Lab on the real scene and on copies of the real prefabs, in memory. Nothing is saved;
    /// sprites and data are stand-ins. The import settings and the atlas are not covered.
    /// </summary>
    public class VoltLabTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const float Tolerance = 1e-3f;

        // Only for sounds, and set by Set Up Audio instead (see AudioSetupTests).
        private static readonly HashSet<string> SoundChannels = new HashSet<string>
        {
            "_windUpStarted",
            "_telegraphStarted",
            "_phaseTwoStarted",
        };

        private readonly List<Object> _created = new List<Object>();
        private VoltLabAssets _assets;

        [SetUp]
        public void SetUp()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var material = new Material(Shader.Find("Sprites/Default"));
            _created.Add(material);
            var shards = Create<ShardBurstSO>();
            var theme = Create<ArenaThemeSO>();
            _assets = new VoltLabAssets
            {
                PlayerHull = CreateSprite(),
                PlayerTurret = CreateSprite(),
                PlayerRing = CreateSprite(),
                ChaserBody = CreateSprite(),
                ChaserBlade = CreateSprite(),
                Gunner = CreateSprite(),
                Charger = CreateSprite(),
                Boss = CreateSprite(),
                Shadow = CreateSprite(),
                PlayerBullet = CreateSprite(),
                EnemyBullet = CreateSprite(),
                MuzzleFlash = CreateSprite(),
                TelegraphOverlay = material,
                Shards = shards,
                Theme = theme,
            };
            SerializedWiring.Set(theme, "_arena", CreateSprite());
            SerializedWiring.Set(theme, "_obstacle", CreateSprite());
            SerializedWiring.Set(theme, "_backgroundColor", Color.blue);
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
        public void Walls_KeepTheirOuterBounds_AndTheObstacleMatchesItsPicture()
        {
            string[] outer = { "Wall_Top", "Wall_Bottom", "Wall_Left", "Wall_Right" };
            var before = new Dictionary<string, Bounds>();
            foreach (string name in outer)
            {
                before[name] = BoundsOf(name);
            }

            VoltLabScene.Apply(_assets);
            VoltLabScene.Apply(_assets);

            foreach (string name in outer)
            {
                AssertBounds(before[name].center, before[name].size, name);
                var renderer = GameObject.Find(name).GetComponent<SpriteRenderer>();
                Assert.IsFalse(renderer.enabled, name);
                Assert.IsNull(renderer.sprite, name);
            }

            AssertBounds(new Vector2(0f, 6f), new Vector2(20f, 1f), "Wall_Top");
            AssertBounds(new Vector2(0f, -6f), new Vector2(20f, 1f), "Wall_Bottom");
            AssertBounds(new Vector2(-10f, 0f), new Vector2(1f, 12f), "Wall_Left");
            AssertBounds(new Vector2(10f, 0f), new Vector2(1f, 12f), "Wall_Right");
            AssertBounds(new Vector2(4f, 0f), new Vector2(0.4f, 4f), "Wall_Thin");
        }

        [Test]
        public void Arena_ShowsTheTheme()
        {
            // The saved scene is already converted, and the menu keeps a theme it finds.
            var existing = Object.FindAnyObjectByType<ArenaThemeView>(FindObjectsInactive.Include);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            VoltLabScene.Apply(_assets);

            var floor = GameObject.Find("Floor").GetComponent<SpriteRenderer>();
            Assert.AreEqual(_assets.Theme.Arena, floor.sprite);
            Assert.AreEqual(SpriteDrawMode.Simple, floor.drawMode);
            Assert.AreEqual(-10, floor.sortingOrder);
            Assert.AreEqual(Vector3.one, floor.transform.localScale, "Unity bakes the tiled size into it");
            var obstacle = GameObject.Find("Wall_Thin").GetComponent<SpriteRenderer>();
            Assert.IsTrue(obstacle.enabled);
            Assert.AreEqual(_assets.Theme.Obstacle, obstacle.sprite);
            Assert.AreEqual(SpriteDrawMode.Simple, obstacle.drawMode);
            Assert.AreEqual(Vector3.one, obstacle.transform.localScale);
            Assert.AreEqual(Color.blue, Camera.main.backgroundColor);
        }

        [Test]
        public void EffectsAndBossDeath_GetTheShards_AndEnoughPooledPieces()
        {
            VoltLabScene.Apply(_assets);

            var effects = UiSceneWiring.Find<ImpactEffects>();
            Assert.AreEqual(_assets.Shards, SerializedWiring.Get<ShardBurstSO>(effects, "_shards"));
            var death = effects.GetComponent<BossDeathSequence>();
            Assert.AreEqual(_assets.Shards, SerializedWiring.Get<ShardBurstSO>(death, "_shards"));
            using (var pool = new SerializedObject(SerializedWiring.Get<SpriteEffectPool>(effects, "_pool")))
            {
                Assert.GreaterOrEqual(pool.FindProperty("_prewarmCount").intValue, 64);
            }
        }

        [Test]
        public void FlashShader_CompilesWithTheOverlaySwitch()
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Project/Art/Shaders/SpriteFlash.shader");
            var material = new Material(shader);
            _created.Add(material);

            Assert.IsTrue(material.HasFloat("_UseVertexColor"));
            Assert.AreEqual(0f, material.GetFloat("_UseVertexColor"), "existing flash materials stay as they are");
            ShaderUtil.CompilePass(material, 0, true);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
        }

        [Test]
        public void Player_HasTheNewParts_AndNoOldOnes()
        {
            VoltLabScene.Apply(_assets);

            Transform player = UiSceneWiring.Find<PlayerController>().transform;
            Transform pivot = player.GetComponentInChildren<Weapon>(true).transform;
            Assert.IsFalse(player.TryGetComponent(out SpriteRenderer _), "the capsule");
            Assert.IsNull(pivot.Find("Body"));
            Assert.IsNull(pivot.Find("Barrel"));
            Assert.IsNotNull(player.Find("Hull"));
            Assert.IsNotNull(player.Find("Ring"));
            Assert.IsNotNull(player.Find("Shadow"));
            Assert.IsNotNull(pivot.Find("Turret"));
            Assert.AreEqual(new Vector3(0.86f, 0f, 0f), pivot.Find("Muzzle").localPosition);
            using (var weapon = new SerializedObject(pivot.GetComponent<Weapon>()))
            {
                Assert.AreEqual(LayerMask.GetMask("Wall"), weapon.FindProperty("_wallMask").intValue);
            }
        }

        [Test]
        public void Scene_Twice_AddsNothing_AndKeepsTuning()
        {
            VoltLabScene.Apply(_assets);
            int components = CountComponents();
            Transform player = UiSceneWiring.Find<PlayerController>().transform;
            player.Find("Shadow").localScale = Vector3.one * 2f;
            Transform muzzle = player.GetComponentInChildren<Weapon>(true).transform.Find("Muzzle");
            muzzle.localPosition = new Vector3(0.9f, 0f, 0f);

            VoltLabScene.Apply(_assets);

            Assert.AreEqual(components, CountComponents());
            Assert.AreEqual(Vector3.one * 2f, player.Find("Shadow").localScale);
            Assert.AreEqual(0.9f, muzzle.localPosition.x, Tolerance);
        }

        [TestCase("Chaser")]
        [TestCase("Gunner")]
        [TestCase("Charger")]
        [TestCase("Boss")]
        public void Enemy_GetsItsLook_Once_AndEveryReference(string name)
        {
            GameObject enemy = CopyPrefab(name);
            float radius = enemy.GetComponent<CircleCollider2D>().radius;

            SetUpEnemy(name, enemy);
            int components = enemy.GetComponentsInChildren<Component>(true).Length;
            Transform visual = enemy.transform.Find("Visual");
            Assert.AreEqual(Color.white, visual.GetComponent<SpriteRenderer>().color);
            Assert.AreEqual(Vector3.one, visual.localScale);
            Assert.AreEqual(radius, enemy.GetComponent<CircleCollider2D>().radius);

            visual.localScale = Vector3.one * 1.1f;
            SetUpEnemy(name, enemy);

            Assert.AreEqual(components, enemy.GetComponentsInChildren<Component>(true).Length);
            Assert.AreEqual(1.1f, visual.localScale.x, Tolerance, "manual tuning");
            Transform muzzle = visual.Find("Muzzle");
            if (muzzle != null)
            {
                Assert.AreEqual(new Vector3(name == "Boss" ? 1.44f : 0.86f, 0f, 0f), muzzle.localPosition);
            }

            foreach (MonoBehaviour behaviour in enemy.GetComponentsInChildren<MonoBehaviour>(true))
            {
                using (var serialized = new SerializedObject(behaviour))
                {
                    SerializedProperty property = serialized.GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference
                            && !SoundChannels.Contains(property.propertyPath))
                        {
                            Assert.IsTrue(property.objectReferenceValue != null,
                                $"{behaviour.GetType().Name}.{property.propertyPath}");
                        }
                    }
                }
            }
        }

        [Test]
        public void Bullet_ChangesItsLook_NotItsHitRadius()
        {
            GameObject bullet = CopyPrefab("EnemyBullet");

            VoltLabPrefabs.SetUpBullet(bullet, _assets.EnemyBullet, 0.8f, 10);

            Assert.AreEqual(0.8f, bullet.transform.localScale.x, Tolerance);
            Assert.AreEqual(Color.white, bullet.GetComponent<SpriteRenderer>().color);
            using (var serialized = new SerializedObject(bullet.GetComponent<Projectile>()))
            {
                Assert.AreEqual(0.15f, serialized.FindProperty("_radius").floatValue, Tolerance);
            }
        }

        [Test]
        public void Effect_IsConvertedOnce()
        {
            var effect = Create<SpriteEffectDefinitionSO>();
            Sprite sprite = CreateSprite();
            VoltLabAssetLoader.SetEffect(effect, sprite, 0.35f, 1f, 4);
            SerializedWiring.Set(effect, "_endScale", 1.4f);

            VoltLabAssetLoader.SetEffect(effect, sprite, 0.35f, 1f, 4);

            Assert.AreEqual(0.35f, effect.StartScale);
            Assert.AreEqual(1.4f, effect.EndScale);
        }

        private void SetUpEnemy(string name, GameObject enemy)
        {
            switch (name)
            {
                case "Chaser":
                    VoltLabPrefabs.SetUpChaser(enemy, _assets);
                    break;
                case "Gunner":
                    VoltLabPrefabs.SetUpGunner(enemy, _assets);
                    break;
                case "Charger":
                    VoltLabPrefabs.SetUpCharger(enemy, _assets);
                    break;
                default:
                    VoltLabPrefabs.SetUpBoss(enemy, _assets);
                    break;
            }
        }

        private static GameObject CopyPrefab(string name)
        {
            return Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + name + ".prefab"));
        }

        private static int CountComponents()
        {
            return Object.FindObjectsByType<Component>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        }

        private static Bounds BoundsOf(string wall)
        {
            Physics2D.SyncTransforms();
            return GameObject.Find(wall).GetComponent<BoxCollider2D>().bounds;
        }

        private static void AssertBounds(Vector2 center, Vector2 size, string wall)
        {
            Bounds bounds = BoundsOf(wall);
            Assert.AreEqual(center.x, bounds.center.x, Tolerance, wall);
            Assert.AreEqual(center.y, bounds.center.y, Tolerance, wall);
            Assert.AreEqual(size.x, bounds.size.x, Tolerance, wall);
            Assert.AreEqual(size.y, bounds.size.y, Tolerance, wall);
        }

        private T Create<T>() where T : ScriptableObject
        {
            var created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }

        private Sprite CreateSprite()
        {
            var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), Vector2.one * 0.5f);
            _created.Add(sprite);
            return sprite;
        }
    }
}
