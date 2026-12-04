using BMX.Gameplay.Bikes;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class SpringDamperTests
    {
        private const float Dt = 1f / 120f;

        private static SpringDamper Create(float position) => new SpringDamper(200f, 20f, 0f, 1f, position);

        [Test]
        public void Step_FromOffset_SettlesAtTarget()
        {
            SpringDamper spring = Create(0.9f);
            for (int i = 0; i < 600; i++) spring.Step(0.3f, 0f, Dt);
            Assert.AreEqual(0.3f, spring.Position, 1e-3f);
            Assert.AreEqual(0f, spring.Velocity, 1e-3f);
        }

        [Test]
        public void Step_ConstantForce_SettlesAtTargetPlusForceOverStiffness()
        {
            SpringDamper spring = Create(0.3f);
            for (int i = 0; i < 600; i++) spring.Step(0.3f, 40f, Dt);
            Assert.AreEqual(0.3f + 40f / 200f, spring.Position, 1e-3f);
        }

        [Test]
        public void AddImpulse_Positive_MovesPositionUp()
        {
            SpringDamper spring = Create(0.3f);
            spring.AddImpulse(2f);
            spring.Step(0.3f, 0f, Dt);
            Assert.Greater(spring.Position, 0.3f);
        }

        [Test]
        public void Step_ImpulsePastTravel_ClampsAndStopsAtEndStop()
        {
            SpringDamper spring = Create(0.9f);
            spring.AddImpulse(100f);
            spring.Step(0.3f, 0f, Dt);
            Assert.AreEqual(1f, spring.Position);
            Assert.LessOrEqual(spring.Velocity, 0f);
        }

        [Test]
        public void Step_ZeroDeltaTime_DoesNothing()
        {
            SpringDamper spring = Create(0.9f);
            spring.Step(0.3f, 0f, 0f);
            Assert.AreEqual(0.9f, spring.Position);
        }

        [Test]
        public void Reset_OutOfRange_ClampsAndClearsVelocity()
        {
            SpringDamper spring = Create(0.5f);
            spring.AddImpulse(3f);
            spring.Reset(-2f);
            Assert.AreEqual(0f, spring.Position);
            Assert.AreEqual(0f, spring.Velocity);
        }
    }
}
