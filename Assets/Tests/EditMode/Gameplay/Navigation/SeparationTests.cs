using Game.Gameplay.Enemies.Navigation;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    public class SeparationTests
    {
        private const float Tolerance = 1e-4f;
        private const float Radius = 0.5f;
        private const float Range = 0.6f;

        private static Vector2 Push(Vector2 position, params Vector2[] neighbours)
        {
            var radii = new float[neighbours.Length];
            for (int i = 0; i < radii.Length; i++)
            {
                radii[i] = Radius;
            }

            return Separation.Push(position, Radius, neighbours, radii, neighbours.Length, Range, Vector2.up);
        }

        [Test]
        public void NoNeighbours_IsZero()
        {
            Assert.That(Push(Vector2.zero), Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void TouchingNeighbour_PushesAwayAtFullWeight()
        {
            Vector2 push = Push(Vector2.zero, new Vector2(1f, 0f)); // surfaces touch: gap 0

            Assert.That(push.x, Is.EqualTo(-1f).Within(Tolerance));
            Assert.That(push.y, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void NeighbourHalfwayThroughRange_PushesAtHalfWeight()
        {
            Vector2 push = Push(Vector2.zero, new Vector2(1f + Range * 0.5f, 0f));

            Assert.That(push.x, Is.EqualTo(-0.5f).Within(Tolerance));
        }

        [Test]
        public void NeighbourOutOfRange_IsIgnored()
        {
            Assert.That(Push(Vector2.zero, new Vector2(1f + Range + 0.01f, 0f)), Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void NeighbourOnSameSpot_UsesTieBreakWithoutNaN()
        {
            Vector2 push = Push(new Vector2(2f, 2f), new Vector2(2f, 2f));

            Assert.That(float.IsNaN(push.x) || float.IsNaN(push.y), Is.False);
            Assert.That(push.y, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void ManyNeighbours_ClampedToLengthOne()
        {
            Vector2 push = Push(Vector2.zero, new Vector2(1f, 0.1f), new Vector2(1f, -0.1f), new Vector2(0.9f, 0f));

            Assert.That(push.magnitude, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(push.x, Is.LessThan(0f));
        }

        [Test]
        public void CountBelowArrayLength_IgnoresExtraEntries()
        {
            var positions = new[] { new Vector2(1f, 0f), new Vector2(-1f, 0f) };
            var radii = new[] { Radius, Radius };

            Vector2 push = Separation.Push(Vector2.zero, Radius, positions, radii, 1, Range, Vector2.up);

            Assert.That(push.x, Is.EqualTo(-1f).Within(Tolerance));
        }
    }
}
