using System.Collections.Generic;
using Game.Core.States;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class StateMachineTests
    {
        // Records every call into a shared log, so tests can check ordering across states.
        private sealed class RecordingState : IState
        {
            private readonly string _name;
            private readonly List<string> _log;

            public RecordingState(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public System.Action OnEnter { get; set; }
            public float LastDelta { get; private set; }

            public void Enter()
            {
                _log.Add(_name + ".Enter");
                OnEnter?.Invoke();
            }

            public void Tick(float deltaTime)
            {
                LastDelta = deltaTime;
                _log.Add(_name + ".Tick");
            }

            public void Exit()
            {
                _log.Add(_name + ".Exit");
            }
        }

        private List<string> _log;
        private StateMachine _machine;
        private RecordingState _a;
        private RecordingState _b;
        private RecordingState _c;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _machine = new StateMachine();
            _a = new RecordingState("A", _log);
            _b = new RecordingState("B", _log);
            _c = new RecordingState("C", _log);
        }

        [Test]
        public void NewMachine_HasNoState_AndTickDoesNothing()
        {
            Assert.IsNull(_machine.CurrentState);
            Assert.DoesNotThrow(() => _machine.Tick(0.1f));
            Assert.IsEmpty(_log);
        }

        [Test]
        public void ChangeState_FromEmpty_EntersState()
        {
            _machine.ChangeState(_a);

            Assert.AreSame(_a, _machine.CurrentState);
            CollectionAssert.AreEqual(new[] { "A.Enter" }, _log);
        }

        [Test]
        public void ChangeState_ExitsOldBeforeEnteringNew()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_b);

            Assert.AreSame(_b, _machine.CurrentState);
            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit", "B.Enter" }, _log);
        }

        [Test]
        public void ChangeState_ToCurrentState_DoesNothing()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_a);

            CollectionAssert.AreEqual(new[] { "A.Enter" }, _log);
        }

        [Test]
        public void Tick_ForwardsDeltaToCurrentStateOnly()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_b);
            _log.Clear();

            _machine.Tick(0.25f);

            Assert.AreEqual(0.25f, _b.LastDelta);
            CollectionAssert.AreEqual(new[] { "B.Tick" }, _log);
        }

        [Test]
        public void Stop_ExitsCurrentAndLeavesNoState()
        {
            _machine.ChangeState(_a);
            _machine.Stop();

            Assert.IsNull(_machine.CurrentState);
            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit" }, _log);
        }

        [Test]
        public void Stop_WhenEmpty_DoesNothing()
        {
            Assert.DoesNotThrow(() => _machine.Stop());
            Assert.IsEmpty(_log);
        }

        [Test]
        public void ChangeState_FromInsideEnter_IsAppliedAfterEnterFinishes()
        {
            _a.OnEnter = () => _machine.ChangeState(_b);

            _machine.ChangeState(_a);

            Assert.AreSame(_b, _machine.CurrentState);
            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit", "B.Enter" }, _log);
        }

        [Test]
        public void ChainedChangesFromEnter_AreAllApplied()
        {
            _a.OnEnter = () => _machine.ChangeState(_b);
            _b.OnEnter = () => _machine.ChangeState(_c);

            _machine.ChangeState(_a);

            Assert.AreSame(_c, _machine.CurrentState);
            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit", "B.Enter", "B.Exit", "C.Enter" }, _log);
        }

        [Test]
        public void StateChanged_ReportsPreviousAndCurrent()
        {
            var changes = new List<(IState, IState)>();
            _machine.StateChanged += (from, to) => changes.Add((from, to));

            _machine.ChangeState(_a);
            _machine.ChangeState(_b);
            _machine.Stop();

            Assert.AreEqual(3, changes.Count);
            Assert.AreEqual(((IState)null, (IState)_a), changes[0]);
            Assert.AreEqual(((IState)_a, (IState)_b), changes[1]);
            Assert.AreEqual(((IState)_b, (IState)null), changes[2]);
        }

        [Test]
        public void StateChanged_NotRaisedForSameState()
        {
            int count = 0;
            _machine.ChangeState(_a);
            _machine.StateChanged += (_, __) => count++;

            _machine.ChangeState(_a);

            Assert.AreEqual(0, count);
        }
    }
}
