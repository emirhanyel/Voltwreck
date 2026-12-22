using System.Collections.Generic;
using Game.Core.Stats;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay.Boss
{
    /// <summary>Player bullets and the dash's wall check against real Physics2D colliders of the boss's size.</summary>
    public class BossPhysicsTests
    {
        private const float BossRadius = 1f;
        private const float BulletRadius = 0.1f;
        private const float BulletSpeed = 18f;
        private const float Damage = 10f;
        private const float Hp = 1000f;

        private readonly List<GameObject> _objects = new List<GameObject>();
        private Health _boss;

        [SetUp]
        public void SetUp()
        {
            GameObject boss = Create("Boss", "Enemy", Vector2.zero);
            boss.AddComponent<CircleCollider2D>().radius = BossRadius;
            _boss = boss.AddComponent<Health>();
            _boss.Initialize(new Stat(Hp));
            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _objects)
            {
                Object.DestroyImmediate(go);
            }

            _objects.Clear();
        }

        [TestCase(0, 0.016f)]
        [TestCase(1, 0.016f)]
        [TestCase(2, 0.016f)]
        [TestCase(2, 0.002f)] // many steps inside the boss
        public void OneBullet_HitsTheBossOnce_WithAnyPierce(int pierce, float step)
        {
            Projectile bullet = Launch(new Vector2(-4f, 0f), Vector2.right, pierce);

            Fly(bullet, step);

            Assert.AreEqual(Hp - Damage, _boss.Model.Current, 1e-3f);
            Assert.AreEqual(pierce > 0, bullet.IsFlying, "only a piercing bullet flies on");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void Multishot_EachBulletHitsOnce(int pierce)
        {
            const int Count = 3;
            var bullets = new Projectile[Count];
            for (int i = 0; i < Count; i++)
            {
                bullets[i] = Launch(new Vector2(-4f, 0f), SpreadPattern.Direction(Vector2.right, i, Count, 6f), pierce);
            }

            foreach (Projectile bullet in bullets)
            {
                Fly(bullet, 0.016f);
            }

            Assert.AreEqual(Hp - Damage * Count, _boss.Model.Current, 1e-3f);
        }

        [Test]
        public void DashWallProbe_SeesOnlyWallsAhead()
        {
            GameObject wall = Create("Wall", "Wall", new Vector2(2f, 0f));
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1f, 6f); // left face at 1.5
            GameObject dasher = Create("Dasher", "Enemy", new Vector2(0.4f, 0f)); // 0.1 from the wall
            dasher.AddComponent<CircleCollider2D>().radius = BossRadius;
            var body = dasher.AddComponent<Rigidbody2D>();
            Physics2D.SyncTransforms();
            var probe = new DashWallProbe(body, LayerMask.GetMask("Wall"));

            Assert.IsTrue(probe.IsWallAhead(Vector2.right, 0.24f), "ahead");
            Assert.IsFalse(probe.IsWallAhead(Vector2.right, 0.02f), "out of reach");
            Assert.IsFalse(probe.IsWallAhead(Vector2.left, 0.24f), "behind");
        }

        private GameObject Create(string name, string layer, Vector2 position)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer(layer) };
            go.transform.position = position;
            _objects.Add(go);
            return go;
        }

        private Projectile Launch(Vector2 position, Vector2 direction, int pierce)
        {
            var bullet = Create("Bullet", "Default", position).AddComponent<Projectile>();
            bullet.Configure(LayerMask.GetMask("Enemy", "Wall"), BulletRadius);
            bullet.Launch(position, direction, BulletSpeed, 1.5f, Damage, pierce);
            return bullet;
        }

        // Far enough to come out on the other side, but not to the end of its lifetime.
        private static void Fly(Projectile bullet, float step)
        {
            for (float time = 0f; time < 0.5f && bullet.IsFlying; time += step)
            {
                bullet.Step(step);
            }
        }
    }
}
