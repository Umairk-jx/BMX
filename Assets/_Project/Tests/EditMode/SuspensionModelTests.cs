using BMX.Gameplay.Bikes;
using BMX.Gameplay.Stunts;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class SuspensionModelTests
    {
        private const float Dt = 1f / 60f;
        private const float Rest = 0.3f;
        private const float Stiffness = 260f;
        private const float LiftGain = 3f;
        private const float DipThreshold = 6f;
        private const float Wheelbase = 1.2f;

        private static SuspensionModel Create(float rippleStrength = 0f) => new SuspensionModel(
            new SuspensionTuning(
                Stiffness, 18f, Rest, 0f, 0.08f,
                3f, 5f, 7f, 2f, 4f,
                rippleStrength, 3.5f, 15f,
                LiftGain, DipThreshold, 4f, 8f, 10f),
            Wheelbase);

        private static void Run(SuspensionModel model, float seconds, float speed, bool grounded)
        {
            for (float t = 0f; t < seconds; t += Dt) model.Tick(Dt, speed, 0f, grounded);
        }

        private static float PeakAfterLanding(LandingResult result)
        {
            SuspensionModel model = Create();
            model.Land(result);
            float peak = 0f;
            for (int i = 0; i < 30; i++)
            {
                model.Tick(Dt, 10f, 0f, true);
                peak = Mathf.Max(peak, model.Compression);
            }
            return peak;
        }

        [Test]
        public void Tick_GroundedSteady_SettlesAtRestWithNoPitch()
        {
            SuspensionModel model = Create();
            Run(model, 3f, 10f, true);
            Assert.AreEqual(Rest, model.Compression, 1e-3f);
            Assert.AreEqual(0f, model.FramePitch, 1e-2f);
        }

        [Test]
        public void Tick_Airborne_ExtendsForkAndFadesPitch()
        {
            SuspensionModel model = Create();
            Run(model, 2f, 10f, false);
            Assert.AreEqual(0f, model.Compression, 1e-3f);
            Assert.AreEqual(0f, model.FramePitch, 1e-2f);
        }

        [Test]
        public void Land_HarderResult_CompressesFurther()
        {
            float clean = PeakAfterLanding(LandingResult.Clean);
            float rough = PeakAfterLanding(LandingResult.Rough);
            float failed = PeakAfterLanding(LandingResult.Failed);
            Assert.Greater(clean, Rest);
            Assert.Greater(rough, clean);
            Assert.GreaterOrEqual(failed, rough);
        }

        [Test]
        public void HitObstacle_CompressesMoreThanBump()
        {
            SuspensionModel bump = Create();
            SuspensionModel obstacle = Create();
            bump.Bump();
            obstacle.HitObstacle();
            bump.Tick(Dt, 10f, 0f, true);
            obstacle.Tick(Dt, 10f, 0f, true);
            Assert.Greater(obstacle.Compression, bump.Compression);
        }

        [Test]
        public void Tick_Accelerating_LiftsFrontAndPitchesNoseUp()
        {
            SuspensionModel model = Create();
            float speed = 0f;
            for (int i = 0; i < 120; i++)
            {
                speed += 20f * Dt;
                model.Tick(Dt, speed, 0f, true);
            }
            Assert.AreEqual(Rest - 20f * LiftGain / Stiffness, model.Compression, 0.02f);
            Assert.Less(model.FramePitch, 0f);
        }

        [Test]
        public void Tick_DecelBelowThreshold_NoDip()
        {
            SuspensionModel model = Create();
            float speed = 18f;
            for (int i = 0; i < 120; i++)
            {
                speed -= (DipThreshold - 2f) * Dt;
                model.Tick(Dt, speed, 0f, true);
            }
            Assert.AreEqual(Rest, model.Compression, 1e-3f);
        }

        [Test]
        public void Tick_HardDecel_DipsFrontAndPitchesNoseDown()
        {
            SuspensionModel model = Create();
            float speed = 30f;
            for (int i = 0; i < 60; i++)
            {
                speed -= 25f * Dt;
                model.Tick(Dt, speed, 0f, true);
            }
            Assert.Greater(model.Compression, Rest + 0.1f);
            Assert.Greater(model.FramePitch, 0f);
        }

        [Test]
        public void Tick_RippleAtSpeed_MovesForkButStandingStillDoesNot()
        {
            SuspensionModel moving = Create(25f);
            SuspensionModel still = Create(25f);
            for (int i = 0; i < 60; i++)
            {
                moving.Tick(Dt, 15f, i * 15f * Dt, true);
                still.Tick(Dt, 0f, 0f, true);
            }
            Assert.Greater(Mathf.Abs(moving.Compression - Rest), 1e-3f);
            Assert.AreEqual(Rest, still.Compression, 1e-4f);
        }

        [Test]
        public void Reset_AfterImpulse_ReturnsToRest()
        {
            SuspensionModel model = Create();
            model.Land(LandingResult.Failed);
            model.Tick(Dt, 10f, 0f, true);
            model.Reset();
            Assert.AreEqual(Rest, model.Compression);
            Assert.AreEqual(0f, model.FramePitch);
        }
    }
}
