using BMX.Gameplay.AI;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class AIDrivingTests
    {
        [Test]
        public void Steer_OnLaneAndStill_IsZero()
        {
            Assert.AreEqual(0f, AIDriving.Steer(1f, 0f, 1f, 0.6f, 0.12f), 1e-5f);
        }

        [Test]
        public void Steer_TargetToTheRight_SteersRight()
        {
            Assert.Greater(AIDriving.Steer(0f, 0f, 1f, 0.6f, 0.12f), 0f);
            Assert.Less(AIDriving.Steer(0f, 0f, -1f, 0.6f, 0.12f), 0f);
        }

        [Test]
        public void Steer_LargeError_ClampedToOne()
        {
            Assert.AreEqual(1f, AIDriving.Steer(-4f, 0f, 4f, 0.6f, 0.12f), 1e-5f);
            Assert.AreEqual(-1f, AIDriving.Steer(4f, 0f, -4f, 0.6f, 0.12f), 1e-5f);
        }

        [Test]
        public void Steer_MovingTowardTarget_Damped()
        {
            float still = AIDriving.Steer(0f, 0f, 1f, 0.6f, 0.12f);
            float moving = AIDriving.Steer(0f, 3f, 1f, 0.6f, 0.12f);
            Assert.Less(moving, still);
        }

        [Test]
        public void TargetSpeed_Straight_IsBaseSpeed()
        {
            Assert.AreEqual(17f, AIDriving.TargetSpeed(17f, 0.5f, 1.2f, 0.8f), 1e-5f);
        }

        [Test]
        public void TargetSpeed_Corner_Reduced()
        {
            Assert.AreEqual(13.6f, AIDriving.TargetSpeed(17f, 2f, 1.2f, 0.8f), 1e-4f);
        }

        [Test]
        public void Throttle_BelowTarget_On_AboveTarget_Off()
        {
            Assert.IsTrue(AIDriving.Throttle(10f, 17f));
            Assert.IsFalse(AIDriving.Throttle(17.5f, 17f));
        }

        [Test]
        public void LineError_PerfectAccuracy_IsZero()
        {
            Assert.AreEqual(0f, AIDriving.LineError(1f, 1.5f, 0.9f), 1e-5f);
        }

        [Test]
        public void LineError_ZeroAccuracy_SpansAmplitude()
        {
            Assert.AreEqual(-1.5f, AIDriving.LineError(0f, 1.5f, 0f), 1e-5f);
            Assert.AreEqual(1.5f, AIDriving.LineError(0f, 1.5f, 1f), 1e-5f);
        }

        [Test]
        public void AvoidanceRange_IsSpeedTimesReaction_NeverNegative()
        {
            Assert.AreEqual(24f, AIDriving.AvoidanceRange(20f, 1.2f), 1e-4f);
            Assert.AreEqual(0f, AIDriving.AvoidanceRange(20f, 0f), 1e-5f);
            Assert.AreEqual(0f, AIDriving.AvoidanceRange(-5f, 1f), 1e-5f);
        }

        [Test]
        public void TryAvoid_PassesOnTheSideTheTargetLeansTo()
        {
            Assert.IsTrue(AIDriving.TryAvoid(0.3f, 0f, 0.5f, 0.9f, 4f, out float right));
            Assert.AreEqual(1.4f, right, 1e-5f);
            Assert.IsTrue(AIDriving.TryAvoid(-0.3f, 0f, 0.5f, 0.9f, 4f, out float left));
            Assert.AreEqual(-1.4f, left, 1e-5f);
        }

        [Test]
        public void TryAvoid_NoRoomOnPreferredSide_UsesOtherSide()
        {
            Assert.IsTrue(AIDriving.TryAvoid(3f, 2.5f, 0.5f, 0.9f, 3.5f, out float lateral));
            Assert.AreEqual(1.1f, lateral, 1e-5f);
        }

        [Test]
        public void Roll01_DeterministicAndInRange()
        {
            for (int seed = 0; seed < 8; seed++)
            for (int index = 0; index < 32; index++)
            {
                float roll = AIDriving.Roll01(seed, index);
                Assert.That(roll, Is.InRange(0f, 1f));
                Assert.Less(roll, 1f);
                Assert.AreEqual(roll, AIDriving.Roll01(seed, index));
            }

            Assert.AreNotEqual(AIDriving.Roll01(0, 0), AIDriving.Roll01(1, 0));
        }

        [Test]
        public void Roll01_SpreadMatchesConsistency()
        {
            int taken = 0;
            const int samples = 2000;
            for (int i = 0; i < samples; i++)
                if (AIDriving.TakesRamp(0.7f, AIDriving.Roll01(i / 50, i % 50))) taken++;
            Assert.AreEqual(0.7f, taken / (float)samples, 0.05f);
        }

        [Test]
        public void TakesRamp_ConsistencyBounds()
        {
            Assert.IsTrue(AIDriving.TakesRamp(1f, 0.999f));
            Assert.IsFalse(AIDriving.TakesRamp(0f, 0f));
            Assert.IsTrue(AIDriving.TakesRamp(0.5f, 0.49f));
            Assert.IsFalse(AIDriving.TakesRamp(0.5f, 0.5f));
        }

        [Test]
        public void TryAvoid_NoRoomEitherSide_FailsAndClamps()
        {
            Assert.IsFalse(AIDriving.TryAvoid(0.2f, 0f, 2f, 0.9f, 2f, out float lateral));
            Assert.AreEqual(2f, lateral, 1e-5f);
        }
    }
}
