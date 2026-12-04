using BMX.Core.Save;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class RaceServicesTests
    {
        [Test]
        public void Standalone_UsesInMemorySave_FreshData_AndNoNavigator()
        {
            RaceServices services = RaceServices.Standalone(null);

            Assert.IsTrue(services.IsStandalone);
            Assert.IsNull(services.Navigator);
            Assert.IsInstanceOf<InMemorySaveService>(services.Save);
            Assert.AreEqual(0, services.Data.Coins);
            Assert.IsInstanceOf<Wallet>(services.Wallet);

            services.Wallet.Add(5);
            Assert.AreEqual(5, services.Data.Coins);
            Assert.AreEqual(5, services.Save.Load().Coins);
        }

        [Test]
        public void InMemorySave_RoundTrips_AndLoadReturnsACopy()
        {
            var save = new InMemorySaveService();
            Assert.IsFalse(save.Exists);

            var data = new SaveData { Coins = 30 };
            data.UnlockLevel("ride_test");
            save.Save(data);
            data.Coins = 99;

            SaveData loaded = save.Load();
            Assert.AreEqual(30, loaded.Coins);
            Assert.IsTrue(loaded.IsLevelUnlocked("ride_test"));

            save.Delete();
            Assert.IsFalse(save.Exists);
            Assert.AreEqual(0, save.Load().Coins);
        }
    }
}
