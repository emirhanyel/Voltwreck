using Game.UI.Touch;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    public class MoveZoneTests
    {
        private const float MinFraction = 0.2f;

        private static readonly Rect FullScreen = new Rect(0f, 0f, 2400f, 1080f);

        // The same phone with a 100 px notch on the left.
        private static readonly Rect Notched = new Rect(100f, 0f, 2300f, 1080f);

        [Test]
        public void RightEdge_WallBeyondTheMinimum_IsTheWall()
        {
            Assert.AreEqual(600f, MoveZone.RightEdge(FullScreen, 600f, MinFraction), 0.01f);
        }

        [TestCase(300f)]
        [TestCase(-50f)] // the wall is off screen
        [TestCase(float.NaN)] // not known yet
        public void RightEdge_WallTooCloseOrUnknown_IsTheMinimum(float wall)
        {
            Assert.AreEqual(480f, MoveZone.RightEdge(FullScreen, wall, MinFraction), 0.01f);
        }

        [Test]
        public void RightEdge_MinimumIsMeasuredFromTheSafeArea()
        {
            Assert.AreEqual(560f, MoveZone.RightEdge(Notched, 467f, MinFraction), 0.01f);
        }

        [TestCase(0f, true)]
        [TestCase(599f, true)]
        [TestCase(600f, false)]
        [TestCase(1100f, false)] // left half of the screen, but inside the arena
        public void Contains_SplitsAtTheRightEdge(float x, bool expected)
        {
            Assert.AreEqual(expected, MoveZone.Contains(new Vector2(x, 500f), FullScreen, 600f, MinFraction));
        }
    }
}
