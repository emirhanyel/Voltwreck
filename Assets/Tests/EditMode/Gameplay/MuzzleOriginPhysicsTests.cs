using System.Collections.Generic;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    /// <summary>Gun tips next to a real 0.4 wide wall, with each robot's body radius, muzzle and bullet radius.</summary>
    public class MuzzleOriginPhysicsTests
    {
        private const float WallWidth = 0.4f;
        private const float WallHalfHeight = 2f;
        private const float LeftFace = -WallWidth * 0.5f;
        private const float Gap = 0.01f; // the physics solver leaves about this much

        private readonly List<GameObject> _objects = new List<GameObject>();
        private int _wallMask;

        [SetUp]
        public void SetUp()
        {
            _wallMask = LayerMask.GetMask("Wall");
            GameObject wall = Create("Wall", Vector2.zero);
            wall.layer = LayerMask.NameToLayer("Wall");
            wall.AddComponent<BoxCollider2D>().size = new Vector2(WallWidth, WallHalfHeight * 2f);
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

        [TestCase(0.45f, 0.86f, 0.15f, TestName = "Gunner")]
        [TestCase(0.5f, 0.86f, 0.1f, TestName = "Player")]
        [TestCase(1f, 1.44f, 0.15f, TestName = "Boss")]
        public void TouchingTheWall_TheShotStartsAtTheCenter_AndTheWallStopsIt(float radius, float muzzleX, float bulletRadius)
        {
            var center = new Vector2(LeftFace - radius - Gap, 0f);
            for (int angle = -80; angle <= 80; angle += 5)
            {
                Transform muzzle = CreateMuzzle(center, muzzleX, angle);

                Vector2 origin = MuzzleOrigin.Resolve(center, muzzle, _wallMask);
                bool reachesWall = muzzle.position.x > LeftFace;

                Assert.AreEqual(reachesWall ? center : (Vector2)muzzle.position, origin, $"at {angle} degrees");
                if (angle == 0)
                {
                    Assert.IsTrue(reachesWall, "the case this test is about");
                }

                Projectile bullet = Fire(origin, muzzle.right, bulletRadius);
                if (Mathf.Abs(angle) <= 45)
                {
                    Assert.IsFalse(bullet.IsFlying, $"stopped by the wall at {angle} degrees");
                    Assert.Less(bullet.transform.position.x, LeftFace, $"on its own side at {angle} degrees");
                }
            }
        }

        [TestCase(0.45f, 0.86f)]
        [TestCase(0.5f, 0.86f)]
        [TestCase(1f, 1.44f)]
        public void AcrossACorner_TheShotStartsAtTheCenter(float radius, float muzzleX)
        {
            // Left of the wall, just below its top end, aiming up and across: the tip comes out above the wall.
            const float Angle = 30f;
            const float EntersBelowTop = 0.07f;
            var center = new Vector2(LeftFace - radius,
                WallHalfHeight - radius * Mathf.Tan(Angle * Mathf.Deg2Rad) - EntersBelowTop);
            Transform muzzle = CreateMuzzle(center, muzzleX, Angle);

            Assert.IsNull(Physics2D.OverlapPoint(muzzle.position, _wallMask), "the tip is in the open");
            Assert.IsTrue(Physics2D.Linecast(center, muzzle.position, _wallMask), "the barrel crosses the corner");
            Assert.AreEqual(center, MuzzleOrigin.Resolve(center, muzzle, _wallMask));
        }

        [Test]
        public void WithoutAWallInBetween_TheShotStartsAtTheMuzzle()
        {
            var center = new Vector2(-5f, 0f);
            Transform muzzle = CreateMuzzle(center, 0.86f, 0f);

            Assert.AreEqual((Vector2)muzzle.position, MuzzleOrigin.Resolve(center, muzzle, _wallMask));
            Assert.AreEqual(center, MuzzleOrigin.Resolve(center, null, _wallMask), "no muzzle");
        }

        [TestCase(0f)]
        [TestCase(90f)]
        [TestCase(-135f)]
        public void ABullet_IsTurnedToItsFlightDirection(float angle)
        {
            Transform muzzle = CreateMuzzle(new Vector2(-5f, 5f), 0.86f, angle);

            Projectile bullet = Fire(muzzle.position, muzzle.right, 0.1f);

            Assert.That(Vector2.Angle(bullet.transform.right, muzzle.right), Is.LessThan(0.1f));
        }

        private Projectile Fire(Vector2 origin, Vector2 direction, float radius)
        {
            var bullet = Create("Bullet", origin).AddComponent<Projectile>();
            bullet.Configure(_wallMask, radius);
            bullet.Launch(origin, direction, 18f, 1.5f, 10f);
            for (int i = 0; i < 20 && bullet.IsFlying; i++)
            {
                bullet.Step(0.016f);
            }

            return bullet;
        }

        private Transform CreateMuzzle(Vector2 center, float distance, float angle)
        {
            GameObject pivot = Create("Pivot", center);
            Transform muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(pivot.transform, false);
            muzzle.localPosition = new Vector3(distance, 0f, 0f);
            pivot.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            return muzzle;
        }

        private GameObject Create(string name, Vector2 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            _objects.Add(go);
            return go;
        }
    }
}
