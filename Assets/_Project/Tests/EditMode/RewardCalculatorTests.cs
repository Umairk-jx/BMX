using BMX.Gameplay.Race;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class RewardCalculatorTests
    {
        private static readonly int[] Table = { 100, 60, 40, 20 };

        [TestCase(1, 100)]
        [TestCase(2, 60)]
        [TestCase(4, 20)]
        [TestCase(5, 0)]
        [TestCase(0, 0)]
        public void FinishReward_ByPosition(int position, int expected) =>
            Assert.AreEqual(expected, RewardCalculator.FinishReward(Table, position));

        [Test]
        public void FinishReward_NoTableOrNegativeEntry_IsZero()
        {
            Assert.AreEqual(0, RewardCalculator.FinishReward(null, 1));
            Assert.AreEqual(0, RewardCalculator.FinishReward(new[] { -5 }, 1));
        }

        [Test]
        public void Calculate_SplitsRunCoins_AndAddsBonuses()
        {
            RaceRewards rewards = RewardCalculator.Calculate(2, Table, 10, cleanStunts: 3, knockouts: 2, knockoutCoins: 20, runCoins: 55);

            Assert.AreEqual(60, rewards.FinishReward);
            Assert.AreEqual(3, rewards.CleanStunts);
            Assert.AreEqual(30, rewards.StuntBonus);
            Assert.AreEqual(2, rewards.Knockouts);
            Assert.AreEqual(20, rewards.KnockoutCoins);
            Assert.AreEqual(35, rewards.CollectedCoins);
            Assert.AreEqual(145, rewards.Total);
        }

        [Test]
        public void Calculate_KnockoutCoinsNeverExceedRunCoins_NoNegatives()
        {
            RaceRewards rewards = RewardCalculator.Calculate(9, Table, -4, cleanStunts: -1, knockouts: 1, knockoutCoins: 50, runCoins: 10);

            Assert.AreEqual(0, rewards.FinishReward);
            Assert.AreEqual(0, rewards.StuntBonus);
            Assert.AreEqual(10, rewards.KnockoutCoins);
            Assert.AreEqual(0, rewards.CollectedCoins);
            Assert.AreEqual(10, rewards.Total);
        }

        [Test]
        public void Session_BanksRunCoinsPlusBonus_OnlyOnce()
        {
            var session = new RaceSession();
            session.AddRunCoins(5);
            session.AddKnockout(20);
            Assert.AreEqual(20, session.KnockoutCoins);

            RaceRewards rewards = RewardCalculator.Calculate(1, Table, 10, session.Stunts, session.Knockouts, session.KnockoutCoins, session.RunCoins);
            Assert.AreEqual(rewards.Total, session.Bank(rewards.FinishReward + rewards.StuntBonus));
            Assert.AreEqual(125, session.BankedCoins);
            Assert.AreEqual(0, session.Bank(100));
        }

        [Test]
        public void Session_Forfeit_BanksNothing_AndResetClearsKnockoutCoins()
        {
            var session = new RaceSession();
            session.AddKnockout(20);
            session.Forfeit();
            Assert.AreEqual(0, session.Bank(100));
            Assert.AreEqual(0, session.BankedCoins);

            session.Reset();
            Assert.AreEqual(0, session.KnockoutCoins);
        }
    }
}
