using BMX.Gameplay.Bikes;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class BikeSteeringTests
    {
        private const float HalfWidth = 4f;
        /// <summary>Wide enough that steady-state tests never reach the track edge (the edge clamp zeroes sideways speed).</summary>
        private const float WideTrack = 10000f;
        private const float FullSteerSpeed = 6f;
        private const float Cruise = 18f;
        private const float MaxLateralSpeed = 6f;
        private const float Dt = 0.02f;

        private static BikeStats Stats() =>
            new BikeStats(Cruise, 8f, 6f, MaxLateralSpeed, 8f, FullSteerSpeed, 0.5f, 0.05f, 2f, 0f);

        private static SteeringTuning Tuning(
            AnimationCurve inputCurve = null, AnimationCurve bySpeed = null,
            float buildUp = 1f, float release = 1f, float maxLateralAccel = 1000f) =>
            new SteeringTuning(
                inputCurve ?? AnimationCurve.Linear(0f, 0f, 1f, 1f),
                bySpeed ?? AnimationCurve.Constant(0f, 2f, 1f),
                buildUp, release, maxLateralAccel, 12f, 0.8f, 0.12f, 6f, 0.15f);

        private static BikeSteering CreateSteering(SteeringTuning tuning) => new BikeSteering(Stats(), tuning, 0f);

        private static BikeSteering CreateSteering() => CreateSteering(Tuning());

        private static float VelocityAfter(BikeSteering steering, float steer, float speed, int ticks, float halfWidth = HalfWidth)
        {
            for (int i = 0; i < ticks; i++) steering.Tick(steer, speed, halfWidth, Dt);
            return steering.LateralVelocity;
        }

        [Test]
        public void Tick_SteerRight_MovesRight()
        {
            BikeSteering steering = CreateSteering();
            VelocityAfter(steering, 1f, Cruise, 10);
            Assert.Greater(steering.Lateral, 0f);
        }

        [Test]
        public void Tick_SteerLeftLong_ClampsToHalfWidthAndStops()
        {
            BikeSteering steering = CreateSteering();
            VelocityAfter(steering, -1f, Cruise, 500);
            Assert.AreEqual(-HalfWidth, steering.Lateral, 1e-4f);
            Assert.AreEqual(0f, steering.LateralVelocity, 1e-4f);
            Assert.AreEqual(0f, steering.LateralAcceleration, 1e-4f);
        }

        [Test]
        public void Tick_ZeroForwardSpeed_DoesNotMoveSideways()
        {
            BikeSteering steering = CreateSteering();
            VelocityAfter(steering, 1f, 0f, 50);
            Assert.AreEqual(0f, steering.Lateral, 1e-4f);
        }

        [Test]
        public void Tick_SteerReleased_LateralVelocityDecaysToZero()
        {
            BikeSteering steering = CreateSteering();
            VelocityAfter(steering, 1f, Cruise, 5);
            VelocityAfter(steering, 0f, Cruise, 200);
            Assert.AreEqual(0f, steering.LateralVelocity, 1e-3f);
        }

        [Test]
        public void Tick_InputCurve_ShapesTargetSpeed()
        {
            var halfAtHalf = AnimationCurve.Linear(0f, 0f, 1f, 1f);
            var quarterAtHalf = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 0.25f), new Keyframe(1f, 1f));
            float linear = VelocityAfter(CreateSteering(Tuning(halfAtHalf)), 0.5f, Cruise, 300, WideTrack);
            float shaped = VelocityAfter(CreateSteering(Tuning(quarterAtHalf)), 0.5f, Cruise, 300, WideTrack);
            Assert.AreEqual(MaxLateralSpeed * 0.5f, linear, 1e-2f);
            Assert.AreEqual(MaxLateralSpeed * 0.25f, shaped, 1e-2f);
        }

        [Test]
        public void Tick_SteerBySpeedCurve_ReducesAuthorityAtTopSpeed()
        {
            var falloff = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.5f));
            float velocity = VelocityAfter(CreateSteering(Tuning(bySpeed: falloff)), 1f, Cruise, 300, WideTrack);
            Assert.AreEqual(MaxLateralSpeed * 0.5f, velocity, 1e-2f);
        }

        [Test]
        public void Tick_SlowReleaseRate_KeepsSidewaysSpeedLongerThanBuildUp()
        {
            BikeSteering fast = CreateSteering(Tuning(release: 1f));
            BikeSteering slow = CreateSteering(Tuning(release: 0.3f));
            VelocityAfter(fast, 1f, Cruise, 100, WideTrack);
            VelocityAfter(slow, 1f, Cruise, 100, WideTrack);
            Assert.Greater(VelocityAfter(slow, 0f, Cruise, 5, WideTrack), VelocityAfter(fast, 0f, Cruise, 5, WideTrack));
        }

        [Test]
        public void Tick_MaxLateralAcceleration_CapsChangePerTick()
        {
            const float maxAccel = 10f;
            BikeSteering steering = CreateSteering(Tuning(maxLateralAccel: maxAccel));
            steering.Tick(1f, Cruise, HalfWidth, Dt);
            Assert.AreEqual(maxAccel * Dt, steering.LateralVelocity, 1e-4f);
            Assert.AreEqual(maxAccel, steering.LateralAcceleration, 1e-3f);
        }

        [Test]
        public void StopLateral_ClearsVelocityAndAcceleration()
        {
            BikeSteering steering = CreateSteering();
            VelocityAfter(steering, 1f, Cruise, 3);
            steering.StopLateral();
            Assert.AreEqual(0f, steering.LateralVelocity);
            Assert.AreEqual(0f, steering.LateralAcceleration);
        }
    }
}
