using System;
using Game.Gameplay.Waves;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class SpawnPointPickerTests
    {
        private static readonly Vector2[] Points =
        {
            new Vector2(1f, 0f),   // 0: near
            new Vector2(10f, 0f),  // 1: far
            new Vector2(0f, 2f),   // 2: near
            new Vector2(0f, -12f), // 3: farthest
        };

        [Test]
        public void PicksOnlyPointsAtLeastMinDistanceAway()
        {
            bool sawOne = false;
            bool sawThree = false;
            for (int seed = 0; seed < 200; seed++)
            {
                int index = SpawnPointPicker.Pick(Points, Vector2.zero, 5f, new System.Random(seed));

                Assert.That(index == 1 || index == 3, $"seed {seed} picked {index}");
                sawOne |= index == 1;
                sawThree |= index == 3;
            }

            Assert.IsTrue(sawOne && sawThree, "both eligible points should come up");
        }

        [Test]
        public void PointExactlyAtMinDistance_IsEligible()
        {
            int index = SpawnPointPicker.Pick(Points, Vector2.zero, 12f, new System.Random(0));

            Assert.AreEqual(3, index);
        }

        [Test]
        public void NoPointFarEnough_FallsBackToFarthest()
        {
            int index = SpawnPointPicker.Pick(Points, Vector2.zero, 100f, new System.Random(0));

            Assert.AreEqual(3, index);
        }

        [Test]
        public void DistanceIsMeasuredFromThePlayer()
        {
            // Player standing on the far points: only the near ones (from the origin) are now far away.
            int index = SpawnPointPicker.Pick(Points, new Vector2(10f, -12f), 15f, new System.Random(0));

            Assert.That(index == 0 || index == 2, $"picked {index}");
        }

        [Test]
        public void ZeroMinDistance_AllPointsEligible()
        {
            var seen = new bool[Points.Length];
            for (int seed = 0; seed < 200; seed++)
            {
                seen[SpawnPointPicker.Pick(Points, Vector2.zero, 0f, new System.Random(seed))] = true;
            }

            CollectionAssert.AreEqual(new[] { true, true, true, true }, seen);
        }

        [Test]
        public void SinglePoint_IsAlwaysPicked()
        {
            int index = SpawnPointPicker.Pick(new[] { Vector2.one }, Vector2.one, 5f, new System.Random(0));

            Assert.AreEqual(0, index);
        }

        [Test]
        public void EmptyList_ReturnsMinusOne()
        {
            int index = SpawnPointPicker.Pick(new Vector2[0], Vector2.zero, 5f, new System.Random(0));

            Assert.AreEqual(-1, index);
        }

        [Test]
        public void SameSeed_SamePick()
        {
            int a = SpawnPointPicker.Pick(Points, Vector2.zero, 0f, new System.Random(9));
            int b = SpawnPointPicker.Pick(Points, Vector2.zero, 0f, new System.Random(9));

            Assert.AreEqual(a, b);
        }

        [Test]
        public void NullArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => SpawnPointPicker.Pick(null, Vector2.zero, 1f, new System.Random(0)));
            Assert.Throws<ArgumentNullException>(() => SpawnPointPicker.Pick(Points, Vector2.zero, 1f, null));
        }
    }
}
