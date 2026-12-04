using System;
using BMX.Core.Save;
using BMX.Meta.Economy;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class WalletTests
    {
        private SaveData _data;
        private InMemorySaveService _save;
        private Wallet _wallet;
        private int _changed;

        [SetUp]
        public void SetUp()
        {
            _data = new SaveData { Coins = 50 };
            _save = new InMemorySaveService();
            _wallet = new Wallet(_data, _save);
            _changed = 0;
            _wallet.Changed += () => _changed++;
        }

        [Test]
        public void Coins_ReadsSaveData() => Assert.AreEqual(50, _wallet.Coins);

        [Test]
        public void Add_IncreasesSavesAndRaisesChanged()
        {
            _wallet.Add(25);

            Assert.AreEqual(75, _wallet.Coins);
            Assert.AreEqual(75, _data.Coins);
            Assert.AreEqual(75, _save.Load().Coins);
            Assert.AreEqual(1, _changed);
        }

        [Test]
        public void Add_Zero_Ignored()
        {
            _wallet.Add(0);

            Assert.AreEqual(50, _wallet.Coins);
            Assert.IsFalse(_save.Exists);
            Assert.AreEqual(0, _changed);
        }

        [Test]
        public void Add_ClampsAtIntMax()
        {
            _wallet.Add(int.MaxValue);
            Assert.AreEqual(int.MaxValue, _wallet.Coins);
        }

        [Test]
        public void TrySpend_Affordable_DeductsSavesAndRaisesChanged()
        {
            Assert.IsTrue(_wallet.TrySpend(50));

            Assert.AreEqual(0, _wallet.Coins);
            Assert.AreEqual(0, _save.Load().Coins);
            Assert.AreEqual(1, _changed);
        }

        [Test]
        public void TrySpend_TooExpensive_FalseAndNoChange()
        {
            Assert.IsFalse(_wallet.TrySpend(51));

            Assert.AreEqual(50, _wallet.Coins);
            Assert.IsFalse(_save.Exists);
            Assert.AreEqual(0, _changed);
        }

        [Test]
        public void TrySpend_Zero_TrueWithoutChange()
        {
            Assert.IsTrue(_wallet.TrySpend(0));
            Assert.AreEqual(0, _changed);
        }

        [Test]
        public void Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _wallet.Add(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _wallet.TrySpend(-1));
        }

        [Test]
        public void Constructor_NullArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new Wallet(null, _save));
            Assert.Throws<ArgumentNullException>(() => new Wallet(_data, null));
        }
    }
}
