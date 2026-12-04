using BMX.Gameplay.Nitro;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class NitroTankTests
    {
        private const float Max = 100f;
        private const float Recharge = 8f;
        private const float Cost = 35f;
        private const float Duration = 2f;

        private static NitroTank CreateTank() => new NitroTank(Max, Recharge, Cost, Duration);

        [Test]
        public void New_StartsFull()
        {
            Assert.AreEqual(Max, CreateTank().Charge, 1e-4f);
        }

        [Test]
        public void TryActivate_EnoughCharge_ConsumesCostAndBoosts()
        {
            NitroTank tank = CreateTank();
            Assert.IsTrue(tank.TryActivate());
            Assert.AreEqual(Max - Cost, tank.Charge, 1e-4f);
            Assert.IsTrue(tank.IsBoosting);
        }

        [Test]
        public void TryActivate_NotEnoughCharge_ReturnsFalse()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Tick(Duration);
            tank.TryActivate();
            tank.Tick(Duration);
            Assert.Less(tank.Charge, Cost);
            Assert.IsFalse(tank.TryActivate());
        }

        [Test]
        public void TryActivate_WhileBoosting_ReturnsFalse()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            Assert.IsFalse(tank.TryActivate());
        }

        [Test]
        public void Tick_PastDuration_BoostEnds()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Tick(Duration + 0.01f);
            Assert.IsFalse(tank.IsBoosting);
        }

        [Test]
        public void Tick_WhileBoosting_DoesNotRecharge()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Tick(1f);
            Assert.AreEqual(Max - Cost, tank.Charge, 1e-4f);
        }

        [Test]
        public void Tick_LongRecharge_NeverExceedsMax()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Tick(Duration);
            for (int i = 0; i < 1000; i++) tank.Tick(0.1f);
            Assert.AreEqual(Max, tank.Charge, 1e-4f);
        }

        [Test]
        public void Add_OverCap_ClampsToMax()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Add(1000f);
            Assert.AreEqual(Max, tank.Charge, 1e-4f);
        }

        [Test]
        public void Add_BelowCap_RaisesChanged()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            int calls = 0;
            tank.Changed += () => calls++;
            tank.Add(10f);
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void PadTrigger_EnoughCharge_FiresAndBoosts()
        {
            NitroTank tank = CreateTank();
            Assert.IsTrue(new BoostPadNitroTrigger().TryFireOnPad(tank));
            Assert.IsTrue(tank.IsBoosting);
            Assert.AreEqual(Max - Cost, tank.Charge, 1e-4f);
        }

        [Test]
        public void PadTrigger_NotEnoughCharge_DoesNotFireOrSpend()
        {
            NitroTank tank = CreateTank();
            var trigger = new BoostPadNitroTrigger();
            trigger.TryFireOnPad(tank);
            tank.Tick(Duration);
            trigger.TryFireOnPad(tank);
            tank.Tick(Duration);
            float charge = tank.Charge;
            Assert.IsFalse(trigger.TryFireOnPad(tank));
            Assert.IsFalse(tank.IsBoosting);
            Assert.AreEqual(charge, tank.Charge, 1e-4f);
        }

        [Test]
        public void PadTrigger_WhileBoosting_DoesNotFire()
        {
            NitroTank tank = CreateTank();
            var trigger = new BoostPadNitroTrigger();
            trigger.TryFireOnPad(tank);
            Assert.IsFalse(trigger.TryFireOnPad(tank));
            Assert.AreEqual(Max - Cost, tank.Charge, 1e-4f);
        }

        [Test]
        public void Tick_BoostEnded_RechargesAgain()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Tick(Duration);
            tank.Tick(1f);
            Assert.AreEqual(Max - Cost + Recharge, tank.Charge, 1e-4f);
        }

        [Test]
        public void Refill_AfterUse_FullAndNotBoosting()
        {
            NitroTank tank = CreateTank();
            tank.TryActivate();
            tank.Refill();
            Assert.AreEqual(Max, tank.Charge, 1e-4f);
            Assert.IsFalse(tank.IsBoosting);
        }
    }
}
