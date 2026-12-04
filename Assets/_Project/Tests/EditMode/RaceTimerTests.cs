using BMX.Gameplay.Race;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class RaceTimerTests
    {
        private static RaceSession Session(float limit)
        {
            var session = new RaceSession();
            session.SetTimeLimit(limit);
            return session;
        }

        [Test]
        public void LimitZero_NeverExpires()
        {
            RaceSession session = Session(0f);
            for (int i = 0; i < 1000; i++)
                Assert.AreEqual(RaceTimeStep.None, session.AdvanceRaceTime(RacePhase.Racing, 1f));
            Assert.IsFalse(session.HasTimeLimit);
            Assert.IsFalse(session.IsOutOfTime);
            Assert.AreEqual(1000f, session.RaceTime, 0.001f);
        }

        [Test]
        public void NegativeLimit_TreatedAsOff()
        {
            Assert.IsFalse(Session(-5f).HasTimeLimit);
        }

        [Test]
        public void Expiry_ReportedExactlyOnce()
        {
            RaceSession session = Session(2f);
            int expired = 0;
            for (int i = 0; i < 100; i++)
                if (session.AdvanceRaceTime(RacePhase.Racing, 0.1f) == RaceTimeStep.Expired) expired++;
            Assert.AreEqual(1, expired);
            Assert.IsTrue(session.IsOutOfTime);
            Assert.AreEqual(0, session.SecondsLeft);
        }

        [Test]
        public void SecondChanged_OncePerWholeSecond()
        {
            RaceSession session = Session(5f);
            Assert.AreEqual(5, session.SecondsLeft);
            int changes = 0;
            for (int i = 0; i < 16; i++) // 4 s in exact 0.25 s steps
                if (session.AdvanceRaceTime(RacePhase.Racing, 0.25f) == RaceTimeStep.SecondChanged) changes++;
            Assert.AreEqual(4, changes);
            Assert.AreEqual(1, session.SecondsLeft);
        }

        [TestCase(RacePhase.Idle)]
        [TestCase(RacePhase.Intro)]
        [TestCase(RacePhase.Finished)]
        [TestCase(RacePhase.Failed)]
        public void NonRacingPhases_DoNotCount(RacePhase phase)
        {
            RaceSession session = Session(3f);
            Assert.AreEqual(RaceTimeStep.None, session.AdvanceRaceTime(phase, 10f));
            Assert.AreEqual(0f, session.RaceTime);
            Assert.AreEqual(3, session.SecondsLeft);
        }

        [Test]
        public void Reset_ClearsTime_KeepsLimit()
        {
            RaceSession session = Session(3f);
            session.AdvanceRaceTime(RacePhase.Racing, 5f);
            session.Reset();
            Assert.AreEqual(0f, session.RaceTime);
            Assert.AreEqual(3f, session.TimeLimit);
            Assert.AreEqual(RaceTimeStep.Expired, session.AdvanceRaceTime(RacePhase.Racing, 3f));
        }
    }
}
