using BMX.Gameplay.Stunts;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class SlowMotionCurveTests
    {
        private const float Tolerance = 1e-4f;
        private const float Target = 0.4f;
        private const float EaseIn = 0.2f;
        private const float Hold = 0.5f;
        private const float EaseOut = 0.3f;

        private SlowMotionCurve _curve;

        [SetUp]
        public void SetUp()
        {
            _curve = new SlowMotionCurve();
            _curve.Configure(Target, EaseIn, Hold, EaseOut, null); // null ease = linear
        }

        [Test]
        public void EaseIn_GoesFromOneToTarget()
        {
            Assert.AreEqual(1f, _curve.Evaluate(0f), Tolerance);
            Assert.AreEqual(0.7f, _curve.Evaluate(EaseIn * 0.5f), Tolerance);
            Assert.AreEqual(Target, _curve.Evaluate(EaseIn), Tolerance);
        }

        [Test]
        public void Hold_StaysAtTarget()
        {
            Assert.AreEqual(Target, _curve.Evaluate(EaseIn + 0.01f), Tolerance);
            Assert.AreEqual(Target, _curve.Evaluate(EaseIn + Hold * 0.5f), Tolerance);
            Assert.AreEqual(Target, _curve.Evaluate(EaseIn + Hold - 0.01f), Tolerance);
        }

        [Test]
        public void EaseOut_ReturnsToOne_ThenFinishes()
        {
            float start = EaseIn + Hold;
            Assert.AreEqual(0.7f, _curve.Evaluate(start + EaseOut * 0.5f), Tolerance);
            Assert.AreEqual(1f, _curve.Evaluate(start + EaseOut), Tolerance);
            Assert.AreEqual(1f, _curve.Evaluate(start + EaseOut + 5f), Tolerance);
            Assert.IsFalse(_curve.IsFinished(start + EaseOut - 0.01f));
            Assert.IsTrue(_curve.IsFinished(start + EaseOut + Tolerance));
        }

        [Test]
        public void EarlyEnd_DuringHold_EasesOutFromTargetAndEndsSooner()
        {
            const float releaseAt = EaseIn + 0.1f;
            _curve.Release(releaseAt);

            Assert.IsTrue(_curve.IsReleased);
            Assert.AreEqual(releaseAt + EaseOut, _curve.EndTime, Tolerance);
            Assert.AreEqual(Target, _curve.Evaluate(releaseAt), Tolerance);
            Assert.AreEqual(0.7f, _curve.Evaluate(releaseAt + EaseOut * 0.5f), Tolerance);
            Assert.IsTrue(_curve.IsFinished(releaseAt + EaseOut + Tolerance));
        }

        [Test]
        public void EarlyEnd_DuringEaseIn_StartsFromCurrentScale_WithoutJump()
        {
            const float releaseAt = EaseIn * 0.5f;
            float before = _curve.Evaluate(releaseAt);
            _curve.Release(releaseAt);

            Assert.AreEqual(before, _curve.Evaluate(releaseAt), Tolerance);
            Assert.AreEqual(1f, _curve.Evaluate(releaseAt + EaseOut), Tolerance);
            Assert.Greater(_curve.Evaluate(releaseAt + EaseOut * 0.5f), before);
        }

        [Test]
        public void EarlyEnd_IgnoredAfterHoldAndWhenRepeated()
        {
            _curve.Release(EaseIn + Hold + 0.05f);
            Assert.IsFalse(_curve.IsReleased);

            _curve.Release(EaseIn);
            float end = _curve.EndTime;
            _curve.Release(EaseIn + 0.2f);
            Assert.AreEqual(end, _curve.EndTime, Tolerance);
        }

        [Test]
        public void ZeroDurations_SnapWithoutDividingByZero()
        {
            _curve.Configure(0.5f, 0f, 0f, 0f, null);

            Assert.AreEqual(1f, _curve.Evaluate(0f), Tolerance);
            Assert.IsTrue(_curve.IsFinished(0f));
            Assert.AreEqual(1f, _curve.Evaluate(0.1f), Tolerance);
        }

        [Test]
        public void Configure_ResetsAnEarlierRelease()
        {
            _curve.Release(EaseIn);
            _curve.Configure(Target, EaseIn, Hold, EaseOut, null);

            Assert.IsFalse(_curve.IsReleased);
            Assert.AreEqual(EaseIn + Hold + EaseOut, _curve.EndTime, Tolerance);
        }
    }
}
