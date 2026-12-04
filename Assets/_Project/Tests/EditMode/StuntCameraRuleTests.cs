using BMX.Gameplay.Cameras;
using BMX.Gameplay.Track;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class StuntCameraRuleTests
    {
        [Test]
        public void HighJumpWithTimeLeft_IsEligible() =>
            Assert.IsTrue(StuntCameraRule.IsEligible(3f, 2.5f, 1f, 0.35f, false));

        [Test]
        public void ApexBelowThreshold_NotEligible()
        {
            Assert.IsFalse(StuntCameraRule.IsEligible(2.49f, 2.5f, 1f, 0.35f, false));
            Assert.IsFalse(StuntCameraRule.IsEligible(1f, 2.5f, 1f, 0.35f, false));
        }

        [Test]
        public void ApexAtThreshold_IsEligible() =>
            Assert.IsTrue(StuntCameraRule.IsEligible(2.5f, 2.5f, 1f, 0.35f, false));

        [Test]
        public void InsideReturnLead_NotEligible() =>
            Assert.IsFalse(StuntCameraRule.IsEligible(3f, 2.5f, 0.3f, 0.35f, false));

        [Test]
        public void AlreadyReturnedThisJump_NotEligible() =>
            Assert.IsFalse(StuntCameraRule.IsEligible(3f, 2.5f, 1f, 0.35f, true));

        [Test]
        public void ApexHeight_FlatArcIsLipHeight()
        {
            var jump = new RampJump(AnimationCurve.Constant(0f, 1f, 0f), 2f, 1f, 10f, 0f, 10f, true);
            Assert.AreEqual(1f, jump.ApexHeight, 1e-4f);
        }

        [Test]
        public void ApexHeight_IncludesArcHeight()
        {
            var jump = new RampJump(AnimationCurve.Constant(0f, 1f, 1f), 2f, 1f, 10f, 2f, 10f, true);
            Assert.AreEqual(3f, jump.ApexHeight, 1e-4f);
        }
    }
}
