using BMX.Gameplay.Track;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class RampFlightPathTests
    {
        private const float Face = 4f;
        private const float Lip = 1.2f;

        private static RampJump Plan(float speed) => new RampFlightPath().Plan(speed, Face, Lip, true);

        [Test]
        public void Plan_FasterApproach_FliesFurtherAndHigher()
        {
            RampJump slow = Plan(10f);
            RampJump fast = Plan(20f);
            Assert.Greater(fast.FlightDistance, slow.FlightDistance);
            Assert.Greater(fast.ArcHeight, slow.ArcHeight);
        }

        [Test]
        public void Plan_BelowMinSpeed_ClampsToMinJump()
        {
            Assert.AreEqual(Plan(8f).FlightDistance, Plan(0f).FlightDistance, 1e-4f);
            Assert.Greater(Plan(0f).Speed, 0f);
        }

        [Test]
        public void Plan_AboveMaxSpeed_ClampsToMaxJump()
        {
            Assert.AreEqual(Plan(24f).FlightDistance, Plan(100f).FlightDistance, 1e-4f);
        }

        [Test]
        public void HeightAt_FootAndTouchdown_IsZero()
        {
            RampJump jump = Plan(18f);
            Assert.AreEqual(0f, jump.HeightAt(0f), 1e-4f);
            Assert.AreEqual(0f, jump.HeightAt(jump.TotalLength), 1e-4f);
        }

        [Test]
        public void HeightAt_Lip_EqualsLipHeight()
        {
            Assert.AreEqual(Lip, Plan(18f).HeightAt(Face), 1e-3f);
        }

        [Test]
        public void HeightAt_MidFlight_AboveLip()
        {
            RampJump jump = Plan(18f);
            Assert.Greater(jump.HeightAt(Face + jump.FlightDistance * 0.4f), Lip);
        }

        [Test]
        public void IsPastLip_OnFace_False_AfterLip_True()
        {
            RampJump jump = Plan(18f);
            Assert.IsFalse(jump.IsPastLip(Face * 0.5f));
            Assert.IsTrue(jump.IsPastLip(Face + 0.1f));
        }
    }
}
