using System;
using System.Collections.Generic;
using Game.Gameplay.Enemies;
using Game.Gameplay.Waves;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.Gameplay
{
    public class WaveSchedulerTests
    {
        private sealed class FakeSpawner : IWaveSpawnHandler
        {
            public readonly List<EnemyDefinitionSO> Spawned = new List<EnemyDefinitionSO>();
            public bool Succeed = true;

            public bool TrySpawn(EnemyDefinitionSO enemy)
            {
                Spawned.Add(enemy);
                return Succeed;
            }
        }

        private const float Interval = 1f;
        private const float Intermission = 2f;

        private EnemyDefinitionSO _a;
        private EnemyDefinitionSO _b;
        private FakeSpawner _spawner;
        private List<int> _wavesStarted;
        private int _clearedCount;

        [SetUp]
        public void SetUp()
        {
            _a = ScriptableObject.CreateInstance<EnemyDefinitionSO>();
            _b = ScriptableObject.CreateInstance<EnemyDefinitionSO>();
            _spawner = new FakeSpawner();
            _wavesStarted = new List<int>();
            _clearedCount = 0;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_a);
            Object.DestroyImmediate(_b);
        }

        private WaveSpec Wave(int countA, int maxAlive = 10, int countB = 0, float interval = Interval)
        {
            return new WaveSpec(new[] { new WaveEntry(_a, countA), new WaveEntry(_b, countB) }, interval, maxAlive);
        }

        private WaveScheduler Create(int seed, params WaveSpec[] waves)
        {
            var scheduler = new WaveScheduler(waves, Intermission, seed, _spawner);
            scheduler.WaveStarted += i => _wavesStarted.Add(i);
            scheduler.AllWavesCleared += () => _clearedCount++;
            return scheduler;
        }

        private static void KillAll(WaveScheduler scheduler)
        {
            while (scheduler.AliveCount > 0)
            {
                scheduler.NotifyEnemyDied();
            }
        }

        // Spawns the whole queue (cap permitting) and kills everything, ending the wave.
        private static void ClearCurrentWave(WaveScheduler scheduler)
        {
            int guard = 1000;
            while (scheduler.RemainingToSpawn > 0 && guard-- > 0)
            {
                KillAll(scheduler);
                scheduler.Tick(Interval);
            }

            KillAll(scheduler);
            scheduler.Tick(0.01f); // completion is checked on Tick
        }

        [Test]
        public void BeforeBegin_NothingHappens()
        {
            WaveScheduler s = Create(1, Wave(3));

            s.Tick(10f);

            Assert.AreEqual(WavePhase.NotStarted, s.Phase);
            Assert.AreEqual(-1, s.CurrentWaveIndex);
            Assert.IsEmpty(_spawner.Spawned);
        }

        [Test]
        public void Begin_StartsFirstWave_AndSpawnsImmediately()
        {
            WaveScheduler s = Create(1, Wave(3), Wave(3));

            s.Begin();

            Assert.AreEqual(WavePhase.Spawning, s.Phase);
            Assert.AreEqual(0, s.CurrentWaveIndex);
            Assert.AreEqual(2, s.TotalWaves);
            CollectionAssert.AreEqual(new[] { 0 }, _wavesStarted);
            Assert.AreEqual(1, _spawner.Spawned.Count);
            Assert.AreEqual(1, s.AliveCount);
            Assert.AreEqual(2, s.RemainingToSpawn);
        }

        [Test]
        public void Begin_Twice_IsIgnored()
        {
            WaveScheduler s = Create(1, Wave(3));

            s.Begin();
            s.Begin();

            Assert.AreEqual(1, _wavesStarted.Count);
            Assert.AreEqual(1, _spawner.Spawned.Count);
        }

        [Test]
        public void Spawns_OncePerInterval()
        {
            WaveScheduler s = Create(1, Wave(5));
            s.Begin();

            s.Tick(Interval * 0.5f);
            Assert.AreEqual(1, _spawner.Spawned.Count);

            s.Tick(Interval * 0.5f);
            Assert.AreEqual(2, _spawner.Spawned.Count);

            s.Tick(Interval);
            Assert.AreEqual(3, _spawner.Spawned.Count);
        }

        [Test]
        public void AtMostOneSpawnPerTick_EvenWithLargeDelta()
        {
            WaveScheduler s = Create(1, Wave(5));
            s.Begin();

            s.Tick(Interval * 10f);

            Assert.AreEqual(2, _spawner.Spawned.Count);
        }

        [Test]
        public void ZeroOrNegativeDelta_DoesNothing()
        {
            WaveScheduler s = Create(1, Wave(5));
            s.Begin();

            s.Tick(0f);
            s.Tick(-5f);

            Assert.AreEqual(1, _spawner.Spawned.Count);
        }

        [Test]
        public void PausesAtMaxAlive_AndResumesAfterADeath()
        {
            WaveScheduler s = Create(1, Wave(5, maxAlive: 2));
            s.Begin();
            s.Tick(Interval);
            Assert.AreEqual(2, s.AliveCount);

            s.Tick(Interval);
            s.Tick(Interval);
            Assert.AreEqual(2, _spawner.Spawned.Count, "no spawn at the cap");

            s.NotifyEnemyDied();
            s.Tick(0.01f);

            Assert.AreEqual(3, _spawner.Spawned.Count, "spawns as soon as there is room");
            Assert.AreEqual(2, s.AliveCount);
        }

        [Test]
        public void WaveNotComplete_WhileEnemiesAlive()
        {
            WaveScheduler s = Create(1, Wave(2), Wave(2));
            s.Begin();
            s.Tick(Interval);
            Assert.AreEqual(0, s.RemainingToSpawn);

            s.NotifyEnemyDied();
            s.Tick(Interval);

            Assert.AreEqual(WavePhase.Spawning, s.Phase);
            Assert.AreEqual(0, s.CurrentWaveIndex);
        }

        [Test]
        public void WaveComplete_WaitsIntermission_ThenStartsNextWave()
        {
            WaveScheduler s = Create(1, Wave(2), Wave(3));
            s.Begin();

            ClearCurrentWave(s);
            Assert.AreEqual(WavePhase.Intermission, s.Phase);
            int spawnedBefore = _spawner.Spawned.Count;

            s.Tick(Intermission * 0.9f);
            Assert.AreEqual(WavePhase.Intermission, s.Phase);
            Assert.AreEqual(spawnedBefore, _spawner.Spawned.Count);

            s.Tick(Intermission * 0.2f);
            Assert.AreEqual(WavePhase.Spawning, s.Phase);
            Assert.AreEqual(1, s.CurrentWaveIndex);
            CollectionAssert.AreEqual(new[] { 0, 1 }, _wavesStarted);
            Assert.AreEqual(spawnedBefore + 1, _spawner.Spawned.Count, "next wave spawns at once");
        }

        [Test]
        public void LastWaveCleared_RaisesAllWavesClearedOnce()
        {
            WaveScheduler s = Create(1, Wave(2), Wave(1));
            s.Begin();
            ClearCurrentWave(s);
            s.Tick(Intermission);

            ClearCurrentWave(s);
            s.Tick(100f);
            s.NotifyEnemyDied();
            s.Tick(1f);

            Assert.AreEqual(WavePhase.Finished, s.Phase);
            Assert.AreEqual(1, _clearedCount);
            Assert.AreEqual(1, s.CurrentWaveIndex);
            Assert.AreEqual(3, _spawner.Spawned.Count);
        }

        [Test]
        public void NotClearedBeforeLastWave()
        {
            WaveScheduler s = Create(1, Wave(1), Wave(1));
            s.Begin();

            ClearCurrentWave(s);

            Assert.AreEqual(0, _clearedCount);
        }

        [Test]
        public void Queue_ContainsExactlyTheEntryCounts()
        {
            WaveScheduler s = Create(7, Wave(4, countB: 3));
            s.Begin();

            ClearCurrentWave(s);

            Assert.AreEqual(7, _spawner.Spawned.Count);
            Assert.AreEqual(4, _spawner.Spawned.FindAll(e => e == _a).Count);
            Assert.AreEqual(3, _spawner.Spawned.FindAll(e => e == _b).Count);
        }

        [Test]
        public void SameSeed_GivesSameOrder()
        {
            List<EnemyDefinitionSO> first = RunOrder(42);
            List<EnemyDefinitionSO> second = RunOrder(42);

            CollectionAssert.AreEqual(first, second);
        }

        [Test]
        public void DifferentSeeds_GiveDifferentOrders()
        {
            List<EnemyDefinitionSO> reference = RunOrder(1);
            bool anyDifferent = false;
            for (int seed = 2; seed < 12 && !anyDifferent; seed++)
            {
                anyDifferent = !SameSequence(reference, RunOrder(seed));
            }

            Assert.IsTrue(anyDifferent);
        }

        [Test]
        public void MixedEntries_AreInterleaved()
        {
            // 10 A then 10 B in the data; a shuffled queue should not keep them in two blocks.
            List<EnemyDefinitionSO> order = RunOrder(3);

            bool allAFirst = true;
            for (int i = 0; i < 10; i++)
            {
                allAFirst &= order[i] == _a;
            }

            Assert.IsFalse(allAFirst);
        }

        [Test]
        public void FailedSpawn_IsDropped_SoTheWaveStillCompletes()
        {
            _spawner.Succeed = false;
            WaveScheduler s = Create(1, Wave(3));
            s.Begin();

            s.Tick(Interval);
            s.Tick(Interval);
            Assert.AreEqual(0, s.AliveCount);
            Assert.AreEqual(0, s.RemainingToSpawn);

            s.Tick(0.01f);

            Assert.AreEqual(WavePhase.Finished, s.Phase);
            Assert.AreEqual(1, _clearedCount);
        }

        private WaveSpec BossWave(int count)
        {
            return new WaveSpec(new[] { new WaveEntry(_a, count) }, Interval, 1, isBossWave: true);
        }

        [Test]
        public void KilledSummon_DoesNotClearTheBossWave()
        {
            WaveScheduler s = Create(1, BossWave(1));
            s.Begin();
            s.NotifyEnemyAdded();
            s.NotifyEnemyAdded();
            Assert.AreEqual(3, s.AliveCount);

            s.NotifyEnemyDied();
            s.NotifyEnemyDied();
            s.Tick(Interval);

            Assert.AreEqual(WavePhase.Spawning, s.Phase);
            Assert.AreEqual(0, _clearedCount);
        }

        [Test]
        public void BossAndSummonsDead_ClearTheWaveOnce()
        {
            WaveScheduler s = Create(1, BossWave(1));
            s.Begin();
            s.NotifyEnemyAdded();

            s.NotifyEnemyDied();
            s.NotifyEnemyDied();
            s.Tick(0.01f);
            s.Tick(Interval);

            Assert.AreEqual(1, _clearedCount);
        }

        [Test]
        public void NotifyEnemyAdded_OutsideAWave_IsIgnored()
        {
            WaveScheduler s = Create(1, Wave(1));
            s.NotifyEnemyAdded();
            Assert.AreEqual(0, s.AliveCount);
        }

        [TestCase(1)]
        [TestCase(0)]
        public void BossWave_WithoutItsBoss_IsNeverCleared(int count)
        {
            _spawner.Succeed = false;
            WaveScheduler s = Create(1, BossWave(count));
            s.Begin();

            for (int i = 0; i < 1000; i++)
            {
                s.Tick(Interval);
            }

            Assert.IsTrue(s.IsBlocked);
            Assert.AreEqual(WavePhase.Spawning, s.Phase);
            Assert.AreEqual(0, _clearedCount);
        }

        [Test]
        public void ExtraDeathReports_AreClampedAtZero()
        {
            WaveScheduler s = Create(1, Wave(3));
            s.Begin();

            s.NotifyEnemyDied();
            s.NotifyEnemyDied();
            s.NotifyEnemyDied();

            Assert.AreEqual(0, s.AliveCount);
            s.Tick(Interval);
            Assert.AreEqual(1, s.AliveCount);
        }

        [Test]
        public void EmptyWave_CompletesOnNextTick()
        {
            WaveScheduler s = Create(1, Wave(0), Wave(1));
            s.Begin();

            Assert.IsEmpty(_spawner.Spawned);
            s.Tick(0.01f);

            Assert.AreEqual(WavePhase.Intermission, s.Phase);
        }

        [Test]
        public void WaveCleared_ComesAfterTheClearDelay_BeforeTheIntermission()
        {
            const float ClearDelay = 1f;
            var cleared = new List<int>();
            var s = new WaveScheduler(new[] { Wave(1), Wave(1) }, Intermission, 1, _spawner, ClearDelay);
            s.WaveCleared += cleared.Add;
            s.Begin();
            ClearCurrentWave(s);
            Assert.AreEqual(WavePhase.Clearing, s.Phase);

            s.Tick(ClearDelay * 0.9f);
            CollectionAssert.IsEmpty(cleared);

            s.Tick(ClearDelay * 0.2f);
            CollectionAssert.AreEqual(new[] { 0 }, cleared);
            Assert.AreEqual(WavePhase.Intermission, s.Phase);

            // Frozen, as during the upgrade pick: the next wave waits.
            s.Tick(0f);
            Assert.AreEqual(0, s.CurrentWaveIndex);

            s.Tick(Intermission);
            Assert.AreEqual(1, s.CurrentWaveIndex);
        }

        [Test]
        public void WaveCleared_IsRaisedForEveryWaveButTheLast()
        {
            var cleared = new List<int>();
            WaveScheduler s = Create(1, Wave(1), Wave(1), Wave(1), Wave(1), Wave(1));
            s.WaveCleared += cleared.Add;
            s.Begin();
            for (int i = 0; i < s.TotalWaves; i++)
            {
                ClearCurrentWave(s);
                s.Tick(Intermission);
            }

            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, cleared);
            Assert.AreEqual(1, _clearedCount);
        }

        [Test]
        public void ZeroIntermission_StartsNextWaveOnNextTick()
        {
            var s = new WaveScheduler(new[] { Wave(1), Wave(1) }, 0f, 1, _spawner);
            s.Begin();
            ClearCurrentWave(s);

            s.Tick(0.01f);

            Assert.AreEqual(1, s.CurrentWaveIndex);
            Assert.AreEqual(WavePhase.Spawning, s.Phase);
        }

        [Test]
        public void Constructor_RejectsInvalidArguments()
        {
            Assert.Throws<ArgumentNullException>(() => new WaveScheduler(null, 1f, 0, _spawner));
            Assert.Throws<ArgumentException>(() => new WaveScheduler(new WaveSpec[0], 1f, 0, _spawner));
            Assert.Throws<ArgumentNullException>(() => new WaveScheduler(new WaveSpec[] { null }, 1f, 0, _spawner));
            Assert.Throws<ArgumentNullException>(() => new WaveScheduler(new[] { Wave(1) }, 1f, 0, null));
        }

        [Test]
        public void WaveSpec_RejectsInvalidArguments()
        {
            var ok = new[] { new WaveEntry(_a, 1) };
            Assert.Throws<ArgumentNullException>(() => new WaveSpec(null, 1f, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveSpec(ok, 0f, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveSpec(ok, 1f, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveSpec(new[] { new WaveEntry(_a, -1) }, 1f, 1));
        }

        [Test]
        public void WaveSpec_CopiesEntries_AndSumsCount()
        {
            var entries = new[] { new WaveEntry(_a, 2), new WaveEntry(_b, 5) };
            var spec = new WaveSpec(entries, 0.5f, 3);
            entries[0] = new WaveEntry(_b, 99);

            Assert.AreEqual(7, spec.TotalCount);
            Assert.AreEqual(_a, spec.Entries[0].Enemy);
            Assert.AreEqual(0.5f, spec.SpawnInterval);
            Assert.AreEqual(3, spec.MaxAlive);
        }

        private List<EnemyDefinitionSO> RunOrder(int seed)
        {
            _spawner.Spawned.Clear();
            var s = new WaveScheduler(new[] { Wave(10, maxAlive: 100, countB: 10) }, 0f, seed, _spawner);
            s.Begin();
            ClearCurrentWave(s);
            return new List<EnemyDefinitionSO>(_spawner.Spawned);
        }

        private static bool SameSequence(List<EnemyDefinitionSO> x, List<EnemyDefinitionSO> y)
        {
            if (x.Count != y.Count)
            {
                return false;
            }

            for (int i = 0; i < x.Count; i++)
            {
                if (x[i] != y[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
