using System.Collections.Generic;
using Game.Editor.Ui;
using Game.Gameplay.Combat;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies;
using Game.Gameplay.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    /// <summary>Hull turning, blade spin, pop-in, the shared scale owner, multi-sprite flash and shard directions.</summary>
    public class VisualMotionTests
    {
        private const float Tolerance = 1e-3f;

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        [Test]
        public void Hull_TurnsAtItsSpeed_AndStopsAtTheMoveDirection()
        {
            PlayerHull hull = CreateHull(out Transform sprite);

            hull.Tick(Vector2.up, 0.1f); // 540 degrees per second
            Assert.AreEqual(54f, Angle(sprite), Tolerance);

            hull.Tick(Vector2.up, 0.1f);
            Assert.AreEqual(90f, Angle(sprite), Tolerance);
        }

        [Test]
        public void Hull_TurnsTheShortestWay_AcrossTheBackSide()
        {
            PlayerHull hull = CreateHull(out Transform sprite);
            hull.Tick(Direction(170f), 1f);

            hull.Tick(Direction(-170f), 0.01f);

            Assert.AreEqual(175.4f, Angle(sprite), Tolerance, "through 180, not back through 0");
        }

        [Test]
        public void Hull_KeepsItsAngle_WhileStanding()
        {
            PlayerHull hull = CreateHull(out Transform sprite);
            hull.Tick(Direction(130f), 1f);

            hull.Tick(Vector2.zero, 1f);

            Assert.AreEqual(130f, Angle(sprite), Tolerance);
        }

        [TestCase(0f, 0.25f, 90f)]
        [TestCase(350f, 0.05f, 8f)]
        [TestCase(10f, 0f, 10f)] // paused
        [TestCase(10f, 10f, 10f)] // whole turns
        public void Blade_SpinsAndWraps(float angle, float deltaTime, float expected)
        {
            Assert.AreEqual(expected, SpinMath.Advance(angle, 360f, deltaTime), 1e-2f);
        }

        [Test]
        public void PopIn_StartsSmall_GoesPastFullSize_AndEndsAtExactlyOne()
        {
            Assert.AreEqual(0.2f, PopInCurve.Scale(0f, 0.2f, 0.2f), Tolerance);
            Assert.AreEqual(1f, PopInCurve.Scale(0.2f, 0.2f, 0.2f));
            Assert.AreEqual(1f, PopInCurve.Scale(5f, 0.2f, 0.2f));
            Assert.AreEqual(1f, PopInCurve.Scale(0f, 0f, 0.2f), "no duration = no pop-in");

            float peak = 0f;
            for (int i = 0; i <= 100; i++)
            {
                peak = Mathf.Max(peak, PopInCurve.Scale(i * 0.002f, 0.2f, 0.2f));
            }

            Assert.That(peak, Is.InRange(1.05f, 1.15f));
        }

        [Test]
        public void PopInAndTelegraph_ShareTheScale()
        {
            GameObject enemy = CreateObject("Enemy");
            Transform visual = CreateChild(enemy, "Visual");
            visual.localScale = Vector3.one * 2f;
            var scaler = enemy.AddComponent<VisualScaler>();
            SerializedWiring.Set(scaler, "_visual", visual);
            var popIn = enemy.AddComponent<SpawnPopIn>();
            SerializedWiring.Set(popIn, "_scaler", scaler);

            popIn.OnSpawn(null);
            Assert.AreEqual(0.4f, visual.localScale.x, Tolerance);

            scaler.SetTelegraphFactor(1.5f);
            Assert.AreEqual(0.6f, visual.localScale.x, Tolerance, "both factors");

            popIn.Step(0.2f);
            Assert.AreEqual(3f, visual.localScale.x, Tolerance, "only the telegraph is left");

            scaler.SetTelegraphFactor(1f);
            Assert.AreEqual(2f, visual.localScale.x, Tolerance);
            Assert.AreEqual(Vector3.one, enemy.transform.localScale, "never the root");
        }

        [Test]
        public void PopIn_InterruptedByDeath_LeavesFullSize()
        {
            GameObject enemy = CreateObject("Enemy");
            Transform visual = CreateChild(enemy, "Visual");
            var scaler = enemy.AddComponent<VisualScaler>();
            SerializedWiring.Set(scaler, "_visual", visual);
            var popIn = enemy.AddComponent<SpawnPopIn>();
            SerializedWiring.Set(popIn, "_scaler", scaler);

            popIn.OnSpawn(null);
            popIn.OnDespawn();

            Assert.AreEqual(1f, visual.localScale.x);
        }

        [Test]
        public void HitFlash_FlashesEverySprite_AndRestoresEachMaterial()
        {
            GameObject robot = CreateObject("Robot");
            var hull = CreateChild(robot, "Hull").gameObject.AddComponent<SpriteRenderer>();
            var turret = CreateChild(robot, "Turret").gameObject.AddComponent<SpriteRenderer>();
            Material hullMaterial = CreateMaterial();
            Material turretMaterial = CreateMaterial();
            Material flashMaterial = CreateMaterial();
            hull.sharedMaterial = hullMaterial;
            turret.sharedMaterial = turretMaterial;
            var flash = robot.AddComponent<HitFlash>();
            flash.Configure(new[] { hull, turret }, flashMaterial);

            flash.Flash(0.1f);
            Assert.AreEqual(flashMaterial, hull.sharedMaterial);
            Assert.AreEqual(flashMaterial, turret.sharedMaterial);

            flash.ResetFlash();
            Assert.AreEqual(hullMaterial, hull.sharedMaterial);
            Assert.AreEqual(turretMaterial, turret.sharedMaterial);
        }

        [Test]
        public void Telegraph_ShowsOnlyDuringTheWarning_AndLeavesTheSpriteColor()
        {
            GameObject enemy = CreateObject("Enemy");
            var visual = CreateChild(enemy, "Visual").gameObject.AddComponent<SpriteRenderer>();
            var overlay = CreateChild(enemy, "Telegraph").gameObject.AddComponent<SpriteRenderer>();
            var cue = enemy.AddComponent<TelegraphCue>();
            SerializedWiring.Set(cue, "_renderer", visual);
            SerializedWiring.Set(cue, "_overlay", overlay);

            cue.SetProgress(1f);
            Assert.IsTrue(overlay.enabled);
            Assert.AreEqual(0.6f, overlay.color.a, Tolerance);
            Assert.AreEqual(Color.white, visual.color);

            cue.Clear();
            Assert.IsFalse(overlay.enabled);
        }

        [Test]
        public void Shards_FlyEvenlyAroundTheCircle()
        {
            Vector2 sum = Vector2.zero;
            for (int i = 0; i < 7; i++)
            {
                Vector2 direction = ShardPattern.Direction(i, 7, 33f);
                Assert.AreEqual(1f, direction.magnitude, Tolerance);
                sum += direction;
            }

            Assert.AreEqual(0f, sum.magnitude, Tolerance);
            Assert.AreEqual(1f, ShardPattern.Direction(0, 7, 90f).y, Tolerance);
        }

        private PlayerHull CreateHull(out Transform sprite)
        {
            GameObject player = CreateObject("Player");
            sprite = CreateChild(player, "Hull");
            var hull = player.AddComponent<PlayerHull>();
            SerializedWiring.Set(hull, "_hull", sprite);
            return hull;
        }

        private GameObject CreateObject(string name)
        {
            var go = new GameObject(name);
            _created.Add(go);
            return go;
        }

        private Material CreateMaterial()
        {
            var material = new Material(Shader.Find("Sprites/Default"));
            _created.Add(material);
            return material;
        }

        private static Transform CreateChild(GameObject parent, string name)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent.transform, false);
            return child;
        }

        private static Vector2 Direction(float degrees)
        {
            return new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));
        }

        private static float Angle(Transform t)
        {
            return Mathf.DeltaAngle(0f, t.localEulerAngles.z);
        }
    }
}
