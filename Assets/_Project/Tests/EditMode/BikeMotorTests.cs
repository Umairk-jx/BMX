using BMX.Gameplay.Bikes;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class BikeMotorTests
    {
        private const float Cruise = 18f;
        private const float Accel = 8f;
        private const float Coast = 6f;

        private static BikeMotor CreateMotor() =>
            new BikeMotor(new BikeStats(Cruise, Accel, Coast, 6f, 8f, 6f, 0.5f, 0.05f, 2f, 0f));

        [Test]
        public void Tick_ThrottleHeld_AcceleratesByAccelerationRate()
        {
            BikeMotor motor = CreateMotor();
            motor.Tick(true, 1f);
            Assert.AreEqual(Accel, motor.Speed, 1e-4f);
        }

        [Test]
        public void Tick_ThrottleHeldLong_CapsAtCruiseSpeed()
        {
            BikeMotor motor = CreateMotor();
            for (int i = 0; i < 100; i++) motor.Tick(true, 0.1f);
            Assert.AreEqual(Cruise, motor.Speed, 1e-4f);
        }

        [Test]
        public void Tick_ThrottleReleased_CoastsDown()
        {
            BikeMotor motor = CreateMotor();
            for (int i = 0; i < 100; i++) motor.Tick(true, 0.1f);
            motor.Tick(false, 1f);
            Assert.AreEqual(Cruise - Coast, motor.Speed, 1e-4f);
        }

        [Test]
        public void AddBoost_AtCruise_ExceedsCruiseThenSettlesBack()
        {
            BikeMotor motor = CreateMotor();
            for (int i = 0; i < 100; i++) motor.Tick(true, 0.1f);
            motor.AddBoost(5f, 1f);
            Assert.AreEqual(Cruise + 5f, motor.Speed, 1e-4f);

            for (int i = 0; i < 50; i++) motor.Tick(true, 0.1f);
            Assert.AreEqual(Cruise, motor.Speed, 1e-4f);
        }

        [Test]
        public void SetNitro_WithoutThrottle_DrivesAboveCruise()
        {
            BikeMotor motor = CreateMotor();
            for (int i = 0; i < 100; i++) motor.Tick(true, 0.1f);
            motor.SetNitro(8f, 20f);
            for (int i = 0; i < 10; i++) motor.Tick(false, 0.1f);
            Assert.AreEqual(Cruise + 8f, motor.Speed, 1e-4f);
        }

        [Test]
        public void SetNitro_Cleared_SpeedReturnsTowardCruise()
        {
            BikeMotor motor = CreateMotor();
            motor.SetNitro(8f, 20f);
            for (int i = 0; i < 50; i++) motor.Tick(true, 0.1f);
            motor.SetNitro(0f, 0f);
            for (int i = 0; i < 50; i++) motor.Tick(true, 0.1f);
            Assert.AreEqual(Cruise, motor.Speed, 1e-4f);
        }

        [Test]
        public void ApplySpeedLoss_Fraction_ReducesSpeedProportionally()
        {
            BikeMotor motor = CreateMotor();
            for (int i = 0; i < 100; i++) motor.Tick(true, 0.1f);
            motor.ApplySpeedLoss(0.25f);
            Assert.AreEqual(Cruise * 0.75f, motor.Speed, 1e-4f);
        }

        [Test]
        public void Brake_Long_StopsAtZero()
        {
            BikeMotor motor = CreateMotor();
            motor.Tick(true, 1f);
            for (int i = 0; i < 20; i++) motor.Brake(25f, 0.1f);
            Assert.AreEqual(0f, motor.Speed, 1e-4f);
        }

        [Test]
        public void Tick_ReleasedLong_StopsAtZero()
        {
            BikeMotor motor = CreateMotor();
            motor.Tick(true, 1f);
            for (int i = 0; i < 100; i++) motor.Tick(false, 0.1f);
            Assert.AreEqual(0f, motor.Speed, 1e-4f);
        }
    }
}
