using BMX.Gameplay.Cameras;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class StuntCameraDirectorTests
    {
        private sealed class FakeProbe : IStuntViewProbe
        {
            public bool Blocked;
            public int Calls;

            public bool IsViewBlocked()
            {
                Calls++;
                return Blocked;
            }
        }

        private const float Threshold = 2.5f;
        private const float ReturnLead = 0.35f;

        private FakeProbe _probe;

        [SetUp]
        public void SetUp() => _probe = new FakeProbe();

        private static StuntCameraDirector Create(StuntCameraMode plainJumpMode) =>
            new StuntCameraDirector(plainJumpMode, Threshold, ReturnLead);

        [Test]
        public void PlainJump_UsesPlainJumpMode()
        {
            StuntCameraDirector director = Create(StuntCameraMode.StuntCamera);

            director.BeginJump(3f);

            Assert.AreEqual(StuntCameraMode.StuntCamera, director.Mode);
            Assert.IsTrue(director.Tick(1f, _probe));
        }

        [Test]
        public void NoneMode_StaysOnRideAndNeverProbes()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(5f);

            Assert.IsFalse(director.Tick(1f, _probe));
            Assert.AreEqual(0, _probe.Calls);
        }

        [Test]
        public void StuntMode_OverridesPlainJumpMode()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(3f);

            director.StartStunt(StuntCameraMode.StuntCamera, Threshold, ReturnLead);

            Assert.IsTrue(director.HasStunt);
            Assert.IsTrue(director.Tick(1f, _probe));
        }

        [Test]
        public void StuntCamera_ApexBelowThreshold_StaysOnRideWithoutProbing()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(2f);
            director.StartStunt(StuntCameraMode.StuntCamera, Threshold, ReturnLead);

            Assert.IsFalse(director.Tick(1f, _probe));
            Assert.AreEqual(0, _probe.Calls);
        }

        [Test]
        public void StuntCamera_OverrideThreshold_Applies()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(2f);
            director.StartStunt(StuntCameraMode.StuntCamera, 1.5f, ReturnLead);

            Assert.IsTrue(director.Tick(1f, _probe));
        }

        [Test]
        public void StuntCamera_ViewBlocked_StaysOnRide()
        {
            StuntCameraDirector director = Create(StuntCameraMode.StuntCamera);
            director.BeginJump(3f);
            _probe.Blocked = true;

            Assert.IsFalse(director.Tick(1f, _probe));
            Assert.AreEqual(1, _probe.Calls);
        }

        [Test]
        public void StuntCamera_ReturnsAtReturnLeadAndStaysReturned()
        {
            StuntCameraDirector director = Create(StuntCameraMode.StuntCamera);
            director.BeginJump(3f);

            Assert.IsTrue(director.Tick(1f, _probe));
            Assert.IsFalse(director.Tick(0.3f, _probe));
            Assert.IsFalse(director.Tick(1f, _probe));
            Assert.IsFalse(director.IsStuntCameraActive);
        }

        [Test]
        public void StuntCamera_OverrideReturnLead_Applies()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(3f);
            director.StartStunt(StuntCameraMode.StuntCamera, Threshold, 0.8f);

            Assert.IsFalse(director.Tick(0.6f, _probe));
        }

        [Test]
        public void Impulse_OnPlainTakeoffAndLanding()
        {
            StuntCameraDirector director = Create(StuntCameraMode.Impulse);

            Assert.IsTrue(director.BeginJump(1f));
            Assert.IsFalse(director.Tick(1f, _probe));
            Assert.IsTrue(director.Land());
        }

        [Test]
        public void Impulse_OnStuntStartAndLanding()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);

            Assert.IsFalse(director.BeginJump(3f));
            Assert.IsTrue(director.StartStunt(StuntCameraMode.Impulse, Threshold, ReturnLead));
            Assert.IsTrue(director.Land());
        }

        [Test]
        public void NonImpulseModes_NoImpulse()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(3f);

            Assert.IsFalse(director.StartStunt(StuntCameraMode.StuntCamera, Threshold, ReturnLead));
            Assert.IsFalse(director.Land());
        }

        [Test]
        public void StartStunt_OutsideJump_Ignored()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);

            Assert.IsFalse(director.StartStunt(StuntCameraMode.Impulse, Threshold, ReturnLead));
            Assert.IsFalse(director.InJump);
            Assert.IsFalse(director.Land());
        }

        [Test]
        public void Land_ResetsForNextJump()
        {
            StuntCameraDirector director = Create(StuntCameraMode.None);
            director.BeginJump(3f);
            director.StartStunt(StuntCameraMode.StuntCamera, Threshold, ReturnLead);
            director.Tick(1f, _probe);

            director.Land();

            Assert.IsFalse(director.InJump);
            Assert.IsFalse(director.HasStunt);
            Assert.IsFalse(director.IsStuntCameraActive);
            director.BeginJump(3f);
            Assert.AreEqual(StuntCameraMode.None, director.Mode);
        }

        [Test]
        public void Reset_DropsJumpWithoutImpulse()
        {
            StuntCameraDirector director = Create(StuntCameraMode.Impulse);
            director.BeginJump(3f);

            director.Reset();

            Assert.IsFalse(director.InJump);
            Assert.IsFalse(director.Land());
        }
    }
}
