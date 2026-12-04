using System;

namespace BMX.Meta.Economy
{
    /// <summary>§4.11: the player's persistent coins. Race rewards add (D8: on finish only); upgrades and the store spend.</summary>
    public interface IWallet
    {
        int Coins { get; }

        /// <summary>Raised after every change of <see cref="Coins"/>.</summary>
        event Action Changed;

        /// <summary>Adds <paramref name="amount"/> (0 = ignored, negative throws).</summary>
        void Add(int amount);

        /// <summary>Spends <paramref name="amount"/> when affordable; false (and no change) otherwise. Negative throws.</summary>
        bool TrySpend(int amount);
    }
}
