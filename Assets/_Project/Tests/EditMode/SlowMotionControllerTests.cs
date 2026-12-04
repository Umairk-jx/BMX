using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class SlowMotionControllerTests
    {
        private const float BaseStep = 0.02f;
        private const float Tolerance = 1e-4f;
        private const float HighApex = 10f;
        private const float FarFromLanding = 5f;

        private sealed class FakeTarget : ITimeScaleTarget
        {
            public float TimeScale = 1f;
            public float Step = BaseStep;
            public bool CameraIgnores;
            public float Pitch = 1f;
            public int SetTimeCalls;

            public float FixedDeltaTime => Step;

            public void SetTime(float timeScale, float fixedDeltaTime)
            {
                TimeScale = timeScale;
                Step = fixedDeltaTime;
                SetTimeCalls++;
            }

            public void SetCameraIgnoresTimeScale(bool ignore) => CameraIgnores = ignore;

            public void SetAudioPitch(float pitch) => Pitch = pitch;
        }

        // Profile defaults: scale 0.35, ease in 0.15, hold 0.6, ease out 0.25 (real s), end 0.35 game s before landing,
        // min apex 2.5 m, camera ignores slow motion, pitch 0.7.
        private SlowMotionProfile _profile;
        private FakeTarget _target;
        private SlowMotionController _controller;

        [SetUp]
        public void SetUp()
        {
            _profile = ScriptableObject.CreateInstance<SlowMotionProfile>();
            _target = new FakeTarget();
            _controller = new SlowMotionController(_target);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_profile);

        [Test]
        public void NoProfileOrLowApex_DoesNotStart_OrTouchTime()
        {
            Assert.IsFalse(_controller.TryStart(null, HighApex));
            Assert.IsFalse(_controller.TryStart(_profile, _profile.MinApexHeight - 0.1f));

            _controller.Stop();
            Assert.IsFalse(_controller.IsActive);
            Assert.AreEqual(0, _target.SetTimeCalls);
        }

        [Test]
        public void Hold_SetsScaleFixedStepCameraAndPitch()
        {
            StartAndReachHold();

            Assert.AreEqual(_profile.TimeScale, _target.TimeScale, Tolerance);
            Assert.AreEqual(BaseStep * _profile.TimeScale, _target.Step, Tolerance);
            Assert.IsTrue(_target.CameraIgnores);
            Assert.AreEqual(_profile.AudioPitch, _target.Pitch, Tolerance);
        }

        [Test]
        public void Landing_Restores()
        {
            StartAndReachHold();

            _controller.Tick(0.016f, false, 0f);

            AssertRestored();
        }

        [Test]
        public void Stop_Restores_ForCrashFinishFailRestartAndPause()
        {
            StartAndReachHold();

            _controller.Stop();

            AssertRestored();
        }

        [Test]
        public void Dispose_Restores_WhenActive()
        {
            StartAndReachHold();

            _controller.Dispose();

            AssertRestored();
        }

        [Test]
        public void Dispose_AlwaysRestoresBaseTime_EvenWhenNeverStarted()
        {
            _target.TimeScale = 0.5f;
            _target.Step = 0.01f;
            _target.Pitch = 0.5f;

            _controller.Dispose();

            AssertRestored();
        }

        [Test]
        public void CurveEnd_WhileAirborne_Restores()
        {
            StartAndReachHold();

            _controller.Tick(_profile.Hold + _profile.EaseOut + 0.1f, true, FarFromLanding);

            AssertRestored();
        }

        [Test]
        public void NearLanding_EndsEarly_AndRestoresBeforeFullDuration()
        {
            StartAndReachHold();

            _controller.Tick(0.01f, true, _profile.EndBeforeLanding - 0.01f);
            Assert.IsTrue(_controller.IsActive);
            Assert.Less(_target.TimeScale, 1f);

            _controller.Tick(_profile.EaseOut * 0.5f, true, 0.2f);
            Assert.Greater(_target.TimeScale, _profile.TimeScale + Tolerance);

            _controller.Tick(_profile.EaseOut * 0.5f + 0.01f, true, 0.1f);
            AssertRestored();
        }

        [Test]
        public void SecondStart_WhileActive_IsIgnored_AndStopRestoresOnce()
        {
            StartAndReachHold();

            Assert.IsFalse(_controller.TryStart(_profile, HighApex));
            _controller.Stop();
            int calls = _target.SetTimeCalls;
            _controller.Stop();

            AssertRestored();
            Assert.AreEqual(calls, _target.SetTimeCalls);
        }

        private void StartAndReachHold()
        {
            Assert.IsTrue(_controller.TryStart(_profile, HighApex));
            _controller.Tick(_profile.EaseIn + _profile.Hold * 0.5f, true, FarFromLanding);
            Assert.IsTrue(_controller.IsActive);
        }

        private void AssertRestored()
        {
            Assert.IsFalse(_controller.IsActive);
            Assert.AreEqual(1f, _target.TimeScale, Tolerance);
            Assert.AreEqual(BaseStep, _target.Step, Tolerance);
            Assert.IsFalse(_target.CameraIgnores);
            Assert.AreEqual(1f, _target.Pitch, Tolerance);
        }
    }
}
