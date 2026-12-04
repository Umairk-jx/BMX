namespace BMX.UI.Airtime
{
    public interface IAirtimeCueView
    {
        void Show();
        void Hide();
        /// <summary>Remaining airtime (s), trick progress 0..1, red when the trick cannot finish before touchdown.</summary>
        void Set(float remaining, float stuntProgress, bool atRisk);
    }
}
