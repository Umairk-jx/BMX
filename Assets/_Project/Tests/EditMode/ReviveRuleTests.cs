using BMX.Gameplay.Race;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class ReviveRuleTests
    {
        [Test]
        public void Failed_FirstRevive_Allowed()
        {
            var rule = new ReviveRule();
            Assert.IsTrue(rule.CanRevive(RacePhase.Failed));
            Assert.IsTrue(rule.TryUse(RacePhase.Failed));
        }

        [Test]
        public void SecondRevive_SameRace_Refused()
        {
            var rule = new ReviveRule();
            rule.TryUse(RacePhase.Failed);
            Assert.IsFalse(rule.CanRevive(RacePhase.Failed));
            Assert.IsFalse(rule.TryUse(RacePhase.Failed));
        }

        [TestCase(RacePhase.Idle)]
        [TestCase(RacePhase.Intro)]
        [TestCase(RacePhase.Racing)]
        [TestCase(RacePhase.Finished)]
        public void NotFailed_Refused_AndReviveNotConsumed(RacePhase phase)
        {
            var rule = new ReviveRule();
            Assert.IsFalse(rule.TryUse(phase));
            Assert.IsTrue(rule.CanRevive(RacePhase.Failed));
        }

        [Test]
        public void Reset_NewRace_ReviveAvailableAgain()
        {
            var rule = new ReviveRule();
            rule.TryUse(RacePhase.Failed);
            rule.Reset();
            Assert.IsTrue(rule.TryUse(RacePhase.Failed));
        }

        [Test]
        public void RespawnDistance_BehindFailPoint_ClampedAtStart()
        {
            Assert.AreEqual(96f, ReviveRule.RespawnDistance(100f, 4f), 0.0001f);
            Assert.AreEqual(0f, ReviveRule.RespawnDistance(2f, 4f));
            Assert.AreEqual(50f, ReviveRule.RespawnDistance(50f, -3f));
        }

        [TestCase(RaceFailReason.Crashed, 0f)]
        [TestCase(RaceFailReason.OffTrack, 0f)]
        [TestCase(RaceFailReason.OutOfTime, 15f)]
        public void TimeBonus_OnlyForOutOfTime(RaceFailReason reason, float expected)
        {
            Assert.AreEqual(expected, ReviveRule.TimeBonus(reason, 15f));
        }

        [Test]
        public void Session_ReviveAfterOutOfTime_ReopensRunAndAddsTime()
        {
            var session = new RaceSession();
            session.SetTimeLimit(10f);
            session.AddRunCoins(7);
            Assert.AreEqual(RaceTimeStep.Expired, session.AdvanceRaceTime(RacePhase.Racing, 10f));
            session.Forfeit();

            session.AddTime(ReviveRule.TimeBonus(RaceFailReason.OutOfTime, 15f));
            session.Reopen();

            Assert.IsTrue(session.IsOpen);
            Assert.AreEqual(7, session.RunCoins);
            Assert.AreEqual(15, session.SecondsLeft);
            Assert.AreEqual(RaceTimeStep.Expired, session.AdvanceRaceTime(RacePhase.Racing, 15f));
        }

        [Test]
        public void Session_Reopen_IgnoredOnceBanked()
        {
            var session = new RaceSession();
            session.Bank();
            session.Reopen();
            Assert.IsFalse(session.IsOpen);
        }

        [Test]
        public void Session_AddTime_IgnoredWhenLimitOff()
        {
            var session = new RaceSession();
            session.AddTime(15f);
            Assert.IsFalse(session.HasTimeLimit);
        }
    }
}
