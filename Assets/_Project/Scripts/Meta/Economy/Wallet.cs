using System;
using BMX.Core.Save;

namespace BMX.Meta.Economy
{
    /// <summary>
    /// §4.11: coins stored in <see cref="SaveData.Coins"/>; every change is saved at once through <see cref="ISaveService"/>
    /// (a purchase or banked reward is never lost to a crash). The standalone race passes an in-memory save.
    /// </summary>
    public sealed class Wallet : IWallet
    {
        private readonly SaveData _data;
        private readonly ISaveService _save;

        public Wallet(SaveData data, ISaveService save)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _save = save ?? throw new ArgumentNullException(nameof(save));
        }

        public int Coins => _data.Coins;

        public event Action Changed;

        public void Add(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Use TrySpend to remove coins.");
            if (amount == 0) return;

            _data.Coins = _data.Coins > int.MaxValue - amount ? int.MaxValue : _data.Coins + amount;
            Commit();
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Use Add to give coins.");
            if (amount > _data.Coins) return false;
            if (amount == 0) return true;

            _data.Coins -= amount;
            Commit();
            return true;
        }

        private void Commit()
        {
            _save.Save(_data);
            Changed?.Invoke();
        }
    }
}
