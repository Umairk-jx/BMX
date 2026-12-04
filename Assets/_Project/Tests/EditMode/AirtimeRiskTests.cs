using BMX.Gameplay.Cameras;
using BMX.Gameplay.Stunts;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class AirtimeRiskTests
    {
        private sealed class FakeStunt : IStunt
        {
            public StuntId Id => StuntId.Flip;
            public float Duration => 0.8f;
            public float Recovery => 0.3f;
            public int Score => 200;
            public int Coins => 10;
            public StuntCameraMode CameraMode => StuntCameraMode.None;
            public StuntCameraSettings CameraSettings => null;
        }

        private readonly FakeStunt _stunt = new FakeStunt();

        [Test]
        public void NoStunt_NeverAtRisk() => Assert.IsFalse(AirtimeRisk.IsAtRisk(0f, null, 0f));

        [Test]
        public void EnoughAirtime_NotAtRisk() => Assert.IsFalse(AirtimeRisk.IsAtRisk(1f, _stunt, 0f));

        [Test]
        public void TooLittleAirtime_AtRisk() => Assert.IsTrue(AirtimeRisk.IsAtRisk(0.5f, _stunt, 0.1f));

        [Test]
        public void ElapsedCountsTowardsFinishing() => Assert.IsFalse(AirtimeRisk.IsAtRisk(0.5f, _stunt, 0.4f));

        [Test]
        public void TrickDone_NotAtRiskEvenAtTouchdown() => Assert.IsFalse(AirtimeRisk.IsAtRisk(0f, _stunt, 0.9f));
    }
}
