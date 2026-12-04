using System;
using System.Collections.Generic;
using BMX.Core.States;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class StateMachineTests
    {
        private List<string> _log;
        private StateMachine<IState> _machine;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _machine = new StateMachine<IState>();
        }

        [Test]
        public void ChangeState_FromNone_EntersAndBecomesCurrent()
        {
            var a = new RecordingState("A", _log);
            _machine.ChangeState(a);
            Assert.AreSame(a, _machine.Current);
            CollectionAssert.AreEqual(new[] { "A.Enter" }, _log);
        }

        [Test]
        public void ChangeState_FromExisting_ExitsOldBeforeEnteringNew()
        {
            _machine.ChangeState(new RecordingState("A", _log));
            _machine.ChangeState(new RecordingState("B", _log));
            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit", "B.Enter" }, _log);
        }

        [Test]
        public void ChangeState_SameState_DoesNothing()
        {
            var a = new RecordingState("A", _log);
            _machine.ChangeState(a);
            _machine.ChangeState(a);
            CollectionAssert.AreEqual(new[] { "A.Enter" }, _log);
        }

        [Test]
        public void ChangeState_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _machine.ChangeState(null));
        }

        [Test]
        public void ChangeState_NewState_RaisesChanged()
        {
            var a = new RecordingState("A", _log);
            IState received = null;
            _machine.Changed += state => received = state;
            _machine.ChangeState(a);
            Assert.AreSame(a, received);
        }

        [Test]
        public void Tick_WithCurrent_ForwardsDeltaTime()
        {
            var a = new RecordingState("A", _log);
            _machine.ChangeState(a);
            _machine.Tick(0.5f);
            Assert.AreEqual(0.5f, a.LastDeltaTime);
        }

        [Test]
        public void Tick_WithoutState_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _machine.Tick(0.1f));
        }

        private sealed class RecordingState : IState
        {
            private readonly string _name;
            private readonly List<string> _log;

            public RecordingState(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public float LastDeltaTime { get; private set; }

            public void Enter() => _log.Add(_name + ".Enter");
            public void Tick(float deltaTime) => LastDeltaTime = deltaTime;
            public void Exit() => _log.Add(_name + ".Exit");
        }
    }
}
