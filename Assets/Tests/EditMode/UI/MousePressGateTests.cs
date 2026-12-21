using Game.UI.Pointer;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class MousePressGateTests
    {
        private MousePressGate _gate;

        [SetUp]
        public void SetUp()
        {
            _gate = new MousePressGate();
        }

        [Test]
        public void PressOnUi_BlocksOnTheSameFrame()
        {
            _gate.Tick(pressedThisFrame: true, isHeld: true, isOverUi: true);

            Assert.IsTrue(_gate.IsBlocked);
        }

        [Test]
        public void PressOnUi_DraggedOff_StaysBlockedUntilReleased()
        {
            _gate.Tick(true, true, true);
            _gate.Tick(false, true, false);
            Assert.IsTrue(_gate.IsBlocked);

            _gate.Tick(false, false, false);
            Assert.IsFalse(_gate.IsBlocked);
        }

        [Test]
        public void PressInArena_DraggedOverUi_IsNeverBlocked()
        {
            _gate.Tick(true, true, false);
            Assert.IsFalse(_gate.IsBlocked);

            _gate.Tick(false, true, true);
            Assert.IsFalse(_gate.IsBlocked);
        }

        [Test]
        public void HoverWithoutPress_IsNotBlocked()
        {
            _gate.Tick(false, false, true);

            Assert.IsFalse(_gate.IsBlocked);
        }

        [Test]
        public void PressInArena_AfterUiPress_IsNotBlocked()
        {
            _gate.Tick(true, true, true);

            // Released and pressed again within one frame.
            _gate.Tick(true, true, false);

            Assert.IsFalse(_gate.IsBlocked);
        }

        [Test]
        public void PressAndReleaseOnUi_WithinOneFrame_DoesNotStayBlocked()
        {
            _gate.Tick(true, false, true);

            Assert.IsFalse(_gate.IsBlocked);
        }
    }
}
