using System;
using Game.UI.Touch;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    public class TouchRoleTrackerTests
    {
        private static readonly Vector2 Left = new Vector2(100f, 200f);
        private static readonly Vector2 Right = new Vector2(900f, 300f);

        private TouchRoleTracker _tracker;

        [SetUp]
        public void SetUp()
        {
            _tracker = new TouchRoleTracker(4);
        }

        private void Press(int id, bool left, bool canControl = true)
        {
            Vector2 position = left ? Left : Right;
            _tracker.Add(id, position, position, left, canControl);
        }

        // One frame in which only the given fingers are still down.
        private void Frame(params int[] heldIds)
        {
            _tracker.BeginFrame();
            foreach (int id in heldIds)
            {
                _tracker.TryUpdate(id, new Vector2(id, id));
            }

            _tracker.RemoveLifted();
        }

        // Frame() moves finger N to (N, N), so the position tells which finger has the role.
        private void AssertFinger(TouchRole role, int id)
        {
            Assert.IsTrue(_tracker.TryGet(role, out _, out Vector2 position), $"nobody has {role}");
            Assert.AreEqual(new Vector2(id, id), position);
        }

        private void AssertFree(TouchRole role)
        {
            Assert.IsFalse(_tracker.TryGet(role, out _, out _), $"{role} should be free");
        }

        [Test]
        public void Constructor_NonPositiveCapacity_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TouchRoleTracker(0));
        }

        [Test]
        public void LeftTouch_Moves()
        {
            Press(1, left: true);

            Assert.IsTrue(_tracker.TryGet(TouchRole.Move, out Vector2 start, out _));
            Assert.AreEqual(Left, start);
            AssertFree(TouchRole.Aim);
        }

        [Test]
        public void RightTouch_Aims()
        {
            Press(1, left: false);
            Frame(1);

            AssertFinger(TouchRole.Aim, 1);
            AssertFree(TouchRole.Move);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TwoFingers_MoveAndAimTogether(bool moveFirst)
        {
            Press(moveFirst ? 1 : 2, left: moveFirst);
            Press(moveFirst ? 2 : 1, left: !moveFirst);
            Frame(1, 2);

            AssertFinger(TouchRole.Move, 1);
            AssertFinger(TouchRole.Aim, 2);
        }

        [Test]
        public void SecondLeftTouch_WhileMoving_Aims()
        {
            Press(1, left: true);
            Press(2, left: true);
            Frame(1, 2);

            AssertFinger(TouchRole.Move, 1);
            AssertFinger(TouchRole.Aim, 2);
        }

        [Test]
        public void Drag_KeepsRoleAndStart()
        {
            Press(1, left: true);
            _tracker.BeginFrame();
            _tracker.TryUpdate(1, Right);
            _tracker.RemoveLifted();

            Assert.IsTrue(_tracker.TryGet(TouchRole.Move, out Vector2 start, out Vector2 position));
            Assert.AreEqual(Left, start);
            Assert.AreEqual(Right, position);
        }

        [Test]
        public void ExtraFinger_IsIgnored_EvenAfterTheRoleIsFree()
        {
            Press(1, left: false);
            Press(2, left: false);
            Frame(2);

            AssertFree(TouchRole.Aim);
        }

        [Test]
        public void LiftingOneFinger_KeepsTheOther()
        {
            Press(1, left: true);
            Press(2, left: false);
            Frame(2);

            AssertFree(TouchRole.Move);
            AssertFinger(TouchRole.Aim, 2);
        }

        [Test]
        public void LiftAndPressInTheSameFrame_HandsOverTheRole()
        {
            Press(1, left: true);
            Frame();
            Press(2, left: true);
            Frame(2);

            AssertFinger(TouchRole.Move, 2);
        }

        [Test]
        public void TouchThatCannotControl_IsIgnoredUntilLifted()
        {
            Press(1, left: true, canControl: false);
            Frame(1);

            AssertFree(TouchRole.Move);
            AssertFree(TouchRole.Aim);
        }

        [Test]
        public void IgnoredTouch_DoesNotBlockOthers()
        {
            Press(1, left: true, canControl: false);
            Press(2, left: true);
            Frame(1, 2);

            AssertFinger(TouchRole.Move, 2);
        }

        [Test]
        public void ReleaseAll_HeldFingersDoNothing_NewOnesWork()
        {
            Press(1, left: true);
            Press(2, left: false);
            _tracker.ReleaseAll();
            Frame(1, 2);

            AssertFree(TouchRole.Move);
            AssertFree(TouchRole.Aim);

            Frame(2);
            Press(3, left: true);
            Frame(2, 3);

            AssertFinger(TouchRole.Move, 3);
            AssertFree(TouchRole.Aim);
        }

        [Test]
        public void TryUpdate_UnknownFinger_ReturnsFalse()
        {
            Assert.IsFalse(_tracker.TryUpdate(7, Left));
        }

        [Test]
        public void Add_BeyondCapacity_IsDropped()
        {
            for (int id = 1; id <= 4; id++)
            {
                Press(id, left: false, canControl: false);
            }

            Assert.DoesNotThrow(() => Press(5, left: true));
            AssertFree(TouchRole.Move);
        }
    }
}
