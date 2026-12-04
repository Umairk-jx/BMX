using BMX.Gameplay.Bikes;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class BikeLeanTests
    {
        private const float Dt = 1f / 60f;
        private const float MaxYaw = 12f;
        private const float LeanGain = 0.8f;
        private const float MaxLean = 25f;
        private const float CounterAngle = 6f;
        private const float CounterTime = 0.15f;

        private static BikeLean Create(float lag = 0.12f) => new BikeLean(
            new SteeringTuning(
                AnimationCurve.Linear(0f, 0f, 1f, 1f), AnimationCurve.Constant(0f, 2f, 1f),
                1f, 1f, 30f, MaxYaw, LeanGain, lag, CounterAngle, CounterTime),
            MaxLean);

        private static void Run(BikeLean lean, int ticks, float steer, float speed, float lateralVelocity, float lateralAccel, bool grounded)
        {
            for (int i = 0; i < ticks; i++) lean.Tick(Dt, steer, speed, lateralVelocity, lateralAccel, grounded);
        }

        [Test]
        public void Tick_MovingSideways_YawsTowardTravel()
        {
            BikeLean lean = Create();
            Run(lean, 120, 0f, 18f, 2f, 0f, true);
            Assert.AreEqual(Mathf.Atan2(2f, 18f) * Mathf.Rad2Deg, lean.Yaw, 0.05f);
        }

        [Test]
        public void Tick_FastSideways_YawClampedToMax()
        {
            BikeLean lean = Create();
            Run(lean, 120, 0f, 5f, 6f, 0f, true);
            Assert.AreEqual(MaxYaw, lean.Yaw, 0.05f);
        }

        [Test]
        public void Tick_CorneringRight_LeansRightProportionally()
        {
            BikeLean lean = Create();
            Run(lean, 120, 0f, 18f, 0f, 10f, true);
            Assert.AreEqual(-10f * LeanGain, lean.Lean, 0.05f);
        }

        [Test]
        public void Tick_HugeCorneringForce_LeanClampedToMax()
        {
            BikeLean lean = Create();
            Run(lean, 120, 0f, 18f, 0f, -200f, true);
            Assert.AreEqual(MaxLean, lean.Lean, 0.05f);
        }

        [Test]
        public void Tick_Lag_LeanTrailsTarget()
        {
            BikeLean lean = Create(0.2f);
            Run(lean, 1, 0f, 18f, 0f, 10f, true);
            Assert.Less(Mathf.Abs(lean.Lean), 10f * LeanGain * 0.5f);
            Assert.Greater(Mathf.Abs(lean.Lean), 0f);
        }

        [Test]
        public void Tick_TurnInRight_FlicksBarsLeftThenReturns()
        {
            BikeLean lean = Create();
            float peak = 0f;
            for (int i = 0; i < 6; i++)
            {
                lean.Tick(Dt, 1f, 18f, 0f, 0f, true);
                peak = Mathf.Min(peak, lean.CounterSteer);
            }
            Assert.Less(peak, -CounterAngle * 0.5f);

            Run(lean, 30, 1f, 18f, 0f, 0f, true);
            Assert.AreEqual(0f, lean.CounterSteer, 1e-4f);
        }

        [Test]
        public void Tick_HoldingSameSteer_NoSecondFlick()
        {
            BikeLean lean = Create();
            Run(lean, 60, 1f, 18f, 0f, 0f, true);
            lean.Tick(Dt, 0.8f, 18f, 0f, 0f, true);
            Assert.AreEqual(0f, lean.CounterSteer, 1e-4f);
        }

        [Test]
        public void Tick_Airborne_NoCounterSteerAndPoseReturnsToNeutral()
        {
            BikeLean lean = Create();
            Run(lean, 60, 0f, 18f, 2f, 10f, true);
            Run(lean, 120, 1f, 18f, 2f, 10f, false);
            Assert.AreEqual(0f, lean.CounterSteer, 1e-4f);
            Assert.AreEqual(0f, lean.Yaw, 0.01f);
            Assert.AreEqual(0f, lean.Lean, 0.01f);
        }
    }
}
