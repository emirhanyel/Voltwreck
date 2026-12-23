using System.Collections.Generic;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Navigation;
using NUnit.Framework;
using UnityEngine;
using S = Game.Tests.EditMode.Gameplay.Navigation.TestNavigationSettings;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    /// <summary>
    /// <see cref="EnemyNavigator"/> against real Physics2D colliders laid out like the Sandbox arena. The
    /// queries work in EditMode without stepping the simulation; transforms are synced by hand.
    /// </summary>
    public class EnemyNavigatorPhysicsTests
    {
        private const float Step = 0.02f;
        private const float Speed = 3f;
        private const float PlayerRadius = 0.5f;
        private const float BulletRadius = 0.15f;
        private const float RightWallInnerEdge = 9.5f;
        private const float ThinWallX = 4f;
        private const float ThinWallHalfWidth = 0.2f;

        private readonly List<GameObject> _objects = new List<GameObject>();
        private readonly Collider2D[] _overlaps = new Collider2D[4];
        private int _wallMask;
        private int _enemyMask;
        private ContactFilter2D _wallFilter;
        private Transform _player;

        [SetUp]
        public void SetUp()
        {
            _wallMask = LayerMask.GetMask("Wall");
            _enemyMask = LayerMask.GetMask("Enemy");
            Assert.That(_wallMask, Is.Not.Zero, "the Wall layer must exist");
            Assert.That(_enemyMask, Is.Not.Zero, "the Enemy layer must exist");

            _wallFilter = new ContactFilter2D();
            _wallFilter.SetLayerMask(_wallMask);
            _wallFilter.useTriggers = false;

            // The Sandbox walls.
            AddWall("Wall_Thin", new Vector2(ThinWallX, 0f), new Vector2(ThinWallHalfWidth * 2f, 4f));
            AddWall("Wall_Top", new Vector2(0f, 6f), new Vector2(20f, 1f));
            AddWall("Wall_Bottom", new Vector2(0f, -6f), new Vector2(20f, 1f));
            AddWall("Wall_Right", new Vector2(10f, 0f), new Vector2(1f, 12f));
            AddWall("Wall_Left", new Vector2(-10f, 0f), new Vector2(1f, 12f));

            var player = new GameObject("Player");
            _objects.Add(player);
            player.AddComponent<CircleCollider2D>().radius = PlayerRadius;
            _player = player.transform;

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

        [TestCase(0.45f)]
        [TestCase(1.0f)]
        public void TouchingThinWall_WalksAroundItToThePlayer(float radius)
        {
            PlacePlayer(new Vector2(7f, 0f));

            Assert.That(WalkFromThinWall(radius, 1, checkOverlap: true), Is.Null);
        }

        // The seed decides on which step the path checks fall. Corners used to be cut on about 1 in 6 of them.
        [TestCase(0.45f)]
        [TestCase(1.0f)]
        public void TouchingThinWall_WalksAroundIt_WithEveryCheckTiming(float radius)
        {
            const int Seeds = 200;
            PlacePlayer(new Vector2(7f, 0f));

            int failures = 0;
            string last = null;
            for (int seed = 0; seed < Seeds; seed++)
            {
                string failure = WalkFromThinWall(radius, seed, checkOverlap: true);
                if (failure != null)
                {
                    failures++;
                    last = failure;
                }
            }

            Assert.That(failures, Is.Zero, $"of {Seeds} seeds; last: {last}");
        }

        // The straight path to such a player always brushes the wall, so an enemy that is too strict about it would
        // wait at the corner. No overlap check: brushing along the wall is allowed, the solver keeps bodies apart.
        [TestCase(0.45f, 0f)]
        [TestCase(0.45f, 1.4f)]
        [TestCase(1.0f, 0f)]
        [TestCase(1.0f, 1.4f)]
        public void PlayerCloseBehindThinWall_IsReached(float radius, float y)
        {
            const int Seeds = 25;
            PlacePlayer(new Vector2(ThinWallX + ThinWallHalfWidth + PlayerRadius + 0.05f, y));

            for (int seed = 0; seed < Seeds; seed++)
            {
                Assert.That(WalkFromThinWall(radius, seed, checkOverlap: false), Is.Null, $"seed {seed}");
            }
        }

        // Walks from the left face of Wall_Thin to the player. Returns what went wrong, or null.
        private string WalkFromThinWall(float radius, int seed, bool checkOverlap)
        {
            Vector2 position = new Vector2(ThinWallX - ThinWallHalfWidth - radius, 0.1f); // touching the wall
            EnemyNavigator navigator = CreateEnemy(radius, position, seed);

            // Until its (randomly delayed) first check an enemy heads straight at the player; here it has
            // already been walking, so start with a check done. In the game the solver stops that first push.
            CheckOnce(navigator);

            string failure = null;
            bool reached = false;
            for (int i = 0; i < 500 && !reached && failure == null; i++) // 10 seconds
            {
                navigator.UpdateNavigation(_player.position, Step);
                Vector2 desired = ChaserSteering.DesiredVelocity(position, navigator.Waypoint, Speed);
                position += navigator.Refine(desired, Speed, out _) * Step;
                Move(navigator, position);

                if (checkOverlap
                    && Physics2D.OverlapCircle(position, radius - S.CastSkin - 0.01f, _wallFilter, _overlaps) > 0)
                {
                    failure = $"pushed into a wall at step {i}: {position}";
                }

                reached = Vector2.Distance(position, _player.position) <= radius + PlayerRadius + 0.05f;
            }

            // Out of the way of the next walk's separation.
            _objects.Remove(navigator.gameObject);
            Object.DestroyImmediate(navigator.gameObject);
            return failure ?? (reached ? null : $"stuck at {position}");
        }

        [TestCase(0.45f, 6f, 0f)]
        [TestCase(0.45f, 6f, 3.5f)]
        [TestCase(0.45f, 7.5f, -4f)]
        [TestCase(1.0f, 6f, 0f)]
        [TestCase(1.0f, 6f, 3.5f)]
        [TestCase(1.0f, 7.5f, -4f)]
        public void PlayerAgainstOuterWall_IsReachableAndShootable(float radius, float x, float y)
        {
            PlacePlayer(new Vector2(RightWallInnerEdge - PlayerRadius, 0f));
            EnemyNavigator navigator = CreateEnemy(radius, new Vector2(x, y));

            CheckOnce(navigator);

            Assert.That(navigator.HasClearPath, Is.True, "path");
            Assert.That(navigator.HasLineOfFire, Is.True, "line of fire");
        }

        [TestCase(0.45f)]
        [TestCase(1.0f)]
        public void PlayerAgainstOuterWall_ApproachAlongTheWall_IsReachable(float radius)
        {
            // Coming up along the right wall, nearly touching it: the sweep only grazes the wall.
            PlacePlayer(new Vector2(RightWallInnerEdge - PlayerRadius, 0f));
            EnemyNavigator navigator = CreateEnemy(radius, new Vector2(RightWallInnerEdge - radius - 0.02f, -4f));

            CheckOnce(navigator);

            Assert.That(navigator.HasClearPath, Is.True, "path");
            Assert.That(navigator.HasLineOfFire, Is.True, "line of fire");
        }

        [TestCase(0.45f)]
        [TestCase(1.0f)]
        public void PlayerBehindThinWall_IsBlocked(float radius)
        {
            PlacePlayer(new Vector2(6f, 0f));
            EnemyNavigator navigator = CreateEnemy(radius, new Vector2(2f, 0f));

            CheckOnce(navigator);

            Assert.That(navigator.HasClearPath, Is.False, "path");
            Assert.That(navigator.HasLineOfFire, Is.False, "line of fire");
        }

        private void CheckOnce(EnemyNavigator navigator)
        {
            // A full interval always reaches the first (randomly delayed) check.
            navigator.UpdateNavigation(_player.position, S.CheckInterval);
        }

        private void AddWall(string name, Vector2 center, Vector2 size)
        {
            var wall = new GameObject(name) { layer = LayerMask.NameToLayer("Wall") };
            _objects.Add(wall);
            wall.transform.position = center;
            wall.AddComponent<BoxCollider2D>().size = size;
        }

        private void PlacePlayer(Vector2 position)
        {
            _player.position = position;
            Physics2D.SyncTransforms();
        }

        private EnemyNavigator CreateEnemy(float radius, Vector2 position, int seed = 1)
        {
            var enemy = new GameObject("Enemy") { layer = LayerMask.NameToLayer("Enemy") };
            _objects.Add(enemy);
            enemy.transform.position = position;

            var body = enemy.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            enemy.AddComponent<CircleCollider2D>().radius = radius;

            var navigator = enemy.AddComponent<EnemyNavigator>();
            Physics2D.SyncTransforms();
            navigator.Configure(S.Default, _wallMask, _enemyMask, seed);
            navigator.SetLineOfFireRadius(BulletRadius);
            navigator.OnSpawn(_player);
            return navigator;
        }

        private static void Move(EnemyNavigator navigator, Vector2 position)
        {
            navigator.transform.position = position;
            Physics2D.SyncTransforms();
        }
    }
}
