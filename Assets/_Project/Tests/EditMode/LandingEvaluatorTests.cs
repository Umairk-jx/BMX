using BMX.Gameplay.Cameras;
using BMX.Gameplay.Stunts;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class LandingEvaluatorTests
    {
        private sealed class FakeStunt : IStunt
        {
            public StuntId Id => StuntId.Barspin;
            public float Duration { get; set; } = 0.6f;
            public float Recovery { get; set; } = 0.25f;
            public int Score => 100;
            public int Coins => 5;
            public StuntCameraMode CameraMode => StuntCameraMode.None;
            public StuntCameraSettings CameraSettings => null;
        }

        private readonly FakeStunt _stunt = new FakeStunt();

        [Test]
        public void NoStunt_IsClean() => Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(null, 0f, 0f));

        [TestCase(0f)]
        [TestCase(0.3f)]
        [TestCase(0.599f)]
        public void BeforeDuration_IsFailed(float elapsed) =>
            Assert.AreEqual(LandingResult.Failed, LandingEvaluator.Evaluate(_stunt, elapsed, 0f));

        [TestCase(0.6f)]
        [TestCase(0.7f)]
        [TestCase(0.849f)]
        public void InsideRecovery_IsRough(float elapsed) =>
            Assert.AreEqual(LandingResult.Rough, LandingEvaluator.Evaluate(_stunt, elapsed, 0f));

        [TestCase(0.851f)]
        [TestCase(2f)]
        public void AfterDurationPlusRecovery_IsClean(float elapsed) =>
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(_stunt, elapsed, 0f));

        [Test]
        public void Tolerance_TurnsLateRecoveryIntoClean()
        {
            Assert.AreEqual(LandingResult.Rough, LandingEvaluator.Evaluate(_stunt, 0.76f, 0f));
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(_stunt, 0.76f, 0.1f));
        }

        [Test]
        public void Tolerance_KeepsEarlyRecoveryRough()
        {
            Assert.AreEqual(LandingResult.Rough, LandingEvaluator.Evaluate(_stunt, 0.65f, 0.1f));
        }

        [Test]
        public void Tolerance_CoveringWholeRecovery_CleanRightAfterTrick()
        {
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(_stunt, 0.6f, 0.25f));
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(_stunt, 0.6f, 5f));
        }

        [Test]
        public void Tolerance_NeverForgivesUnfinishedTrick()
        {
            Assert.AreEqual(LandingResult.Failed, LandingEvaluator.Evaluate(_stunt, 0.59f, 5f));
        }

        [Test]
        public void NegativeTolerance_TreatedAsZero()
        {
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(_stunt, 0.851f, -1f));
            Assert.AreEqual(LandingResult.Rough, LandingEvaluator.Evaluate(_stunt, 0.84f, -1f));
        }

        [Test]
        public void ZeroRecovery_CleanAtDuration()
        {
            Assert.AreEqual(LandingResult.Clean, LandingEvaluator.Evaluate(0.5f, 0f, 0.5f, 0f));
            Assert.AreEqual(LandingResult.Failed, LandingEvaluator.Evaluate(0.5f, 0f, 0.49f, 0f));
        }
    }
}
