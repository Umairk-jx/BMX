namespace BMX.UI.Hud
{
    public interface IHudView
    {
        void SetCoins(int coins);
        void SetNitro(float normalized, bool boosting);
        /// <summary>Short scale pop on the coin counter (a coin icon landed).</summary>
        void PopCoins();
        /// <summary>Race position "position/total"; <paramref name="pop"/> plays the change pop.</summary>
        void SetPosition(int position, int total, bool pop);
        /// <summary>Hidden during the intro (D12), shown from RaceStarted.</summary>
        void SetVisible(bool visible);
    }
}
