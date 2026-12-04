using BMX.Core.Save;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class RaceSessionTests
    {
        [Test]
        public void AddRunCoins_Positive_AccumulatesAndRaisesChanged()
        {
            var session = new RaceSession();
            int calls = 0;
            session.Changed += () => calls++;
            session.AddRunCoins(3);
            session.AddRunCoins(2);
            Assert.AreEqual(5, session.RunCoins);
            Assert.AreEqual(2, calls);
        }

        [Test]
        public void AddRunCoins_ZeroOrNegative_Ignored()
        {
            var session = new RaceSession();
            session.AddRunCoins(0);
            session.AddRunCoins(-4);
            Assert.AreEqual(0, session.RunCoins);
        }

        [Test]
        public void RunCoins_NotBankedBeforeFinish()
        {
            var session = new RaceSession();
            int banked = -1;
            session.CoinsBanked += amount => banked = amount;
            session.AddRunCoins(6);
            Assert.AreEqual(0, session.BankedCoins);
            Assert.AreEqual(-1, banked);
        }

        [Test]
        public void Bank_BanksRunCoinsOnceAndCloses()
        {
            var session = new RaceSession();
            int events = 0;
            session.CoinsBanked += _ => events++;
            session.AddRunCoins(6);
            Assert.AreEqual(6, session.Bank());
            Assert.AreEqual(0, session.Bank());
            Assert.AreEqual(6, session.BankedCoins);
            Assert.AreEqual(1, events);
            Assert.IsFalse(session.IsOpen);
        }

        [Test]
        public void AddRunCoins_AfterBank_Ignored()
        {
            var session = new RaceSession();
            session.AddRunCoins(2);
            session.Bank();
            session.AddRunCoins(5);
            Assert.AreEqual(2, session.RunCoins);
        }

        [Test]
        public void Forfeit_BanksNothingAndBlocksBank()
        {
            var session = new RaceSession();
            int events = 0;
            session.CoinsBanked += _ => events++;
            session.AddRunCoins(4);
            session.Forfeit();
            Assert.AreEqual(0, session.Bank());
            Assert.AreEqual(0, session.BankedCoins);
            Assert.AreEqual(0, events);
        }

        [Test]
        public void AddKnockout_CountsAndAddsRunCoins()
        {
            var session = new RaceSession();
            session.AddKnockout(10);
            session.AddKnockout(10);
            Assert.AreEqual(2, session.Knockouts);
            Assert.AreEqual(20, session.RunCoins);
            Assert.AreEqual(0, session.BankedCoins);
        }

        [Test]
        public void AddKnockout_AfterForfeit_Ignored()
        {
            var session = new RaceSession();
            session.Forfeit();
            session.AddKnockout(10);
            Assert.AreEqual(0, session.Knockouts);
            Assert.AreEqual(0, session.RunCoins);
        }

        [Test]
        public void Reset_ReopensWithZeroCoins()
        {
            var session = new RaceSession();
            session.AddRunCoins(7);
            session.Bank();
            session.Reset();
            Assert.AreEqual(0, session.RunCoins);
            Assert.AreEqual(0, session.BankedCoins);
            Assert.IsTrue(session.IsOpen);
            session.AddRunCoins(1);
            Assert.AreEqual(1, session.RunCoins);
        }

        [Test]
        public void AddStunt_CountsScoresCoinsAndRaisesChanged()
        {
            var session = new RaceSession();
            int changes = 0;
            session.Changed += () => changes++;

            Assert.AreEqual(100, session.AddStunt(100, 5));
            Assert.AreEqual(200, session.AddStunt(200, 10));

            Assert.AreEqual(2, session.Stunts);
            Assert.AreEqual(300, session.StuntScore);
            Assert.AreEqual(15, session.RunCoins);
            Assert.AreEqual(2, changes);
        }

        [Test]
        public void AddStunt_AfterBank_IgnoredAndResetClears()
        {
            var session = new RaceSession();
            session.AddStunt(100, 5);
            session.Bank();
            Assert.AreEqual(0, session.AddStunt(100, 5));
            Assert.AreEqual(1, session.Stunts);
            Assert.AreEqual(100, session.StuntScore);
            Assert.AreEqual(5, session.RunCoins);

            session.Reset();
            Assert.AreEqual(0, session.Stunts);
            Assert.AreEqual(0, session.StuntScore);
        }

        [Test]
        public void ScoreMultiplier_DoublesScoreNotCoins()
        {
            var session = new RaceSession();
            session.SetScoreMultiplier(2);

            Assert.AreEqual(200, session.AddStunt(100, 5));
            Assert.AreEqual(200, session.StuntScore);
            Assert.AreEqual(5, session.RunCoins);
        }

        [Test]
        public void ScoreMultiplier_ClampedToOneAndResetWithRun()
        {
            var session = new RaceSession();
            session.SetScoreMultiplier(0);
            Assert.AreEqual(1, session.ScoreMultiplier);

            session.SetScoreMultiplier(2);
            session.Reset();
            Assert.AreEqual(1, session.ScoreMultiplier);
        }

        [Test]
        public void Bank_AddsBankedCoinsToWallet_Once()
        {
            var wallet = new Wallet(new SaveData { Coins = 10 }, new InMemorySaveService());
            var session = new RaceSession { Wallet = wallet };
            session.AddRunCoins(6);
            Assert.AreEqual(10, wallet.Coins);

            session.Bank(4);
            session.Bank(4);
            Assert.AreEqual(20, wallet.Coins);
        }

        [Test]
        public void Forfeit_LeavesWalletUntouched()
        {
            var wallet = new Wallet(new SaveData { Coins = 10 }, new InMemorySaveService());
            var session = new RaceSession { Wallet = wallet };
            session.AddRunCoins(6);
            session.Forfeit();
            session.Bank();
            Assert.AreEqual(10, wallet.Coins);
        }
    }
}
