namespace BMX.UI.Popups
{
    /// <summary>A popup the <see cref="PopupStack"/> shows and hides. Views stay passive: the stack decides what is visible.</summary>
    public interface IPopup
    {
        void Show();
        void Hide();
    }
}
