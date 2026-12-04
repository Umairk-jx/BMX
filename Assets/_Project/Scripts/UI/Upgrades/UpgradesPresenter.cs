using System;
using BMX.Meta.Economy;
using BMX.Meta.Upgrades;
using BMX.UI.Popups;

namespace BMX.UI.Upgrades
{
    /// <summary>
    /// G6 Upgrades screen ("Gear Up", D27), opened on the scene's <see cref="PopupStack"/> (device back = Back). <see cref="OpenOn"/>
    /// selects a branch and opens the screen; tabs switch branch; Upgrade buys the next level through <see cref="IUpgradeService"/>
    /// (disabled when unaffordable or maxed). Coins and levels follow <see cref="IWallet.Changed"/> / <see cref="IUpgradeService.Changed"/>.
    /// The stat bar shows the branch's upgrade amount (sum of bought step deltas, 0..1) and the next level's gain from PreviewStats.
    /// </summary>
    public sealed class UpgradesPresenter : IDisposable
    {
        private static readonly UpgradeBranch[] Branches = { UpgradeBranch.Tires, UpgradeBranch.Body, UpgradeBranch.Nitro };

        private readonly IUpgradesView _view;
        private readonly IUpgradeService _upgrades;
        private readonly IWallet _wallet;
        private readonly PopupStack _popups;
        private readonly IPopup _popup;
        private bool _open;

        public UpgradesPresenter(IUpgradesView view, IUpgradeService upgrades, IWallet wallet, PopupStack popups, IPopup popup)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _popups = popups ?? throw new ArgumentNullException(nameof(popups));
            _popup = popup ?? throw new ArgumentNullException(nameof(popup));

            _view.BackRequested += OnBackRequested;
            _view.UpgradeRequested += OnUpgradeRequested;
            _view.BranchSelected += Select;
            _wallet.Changed += Refresh;
            _upgrades.Changed += OnUpgraded;
            _popups.Closed += OnPopupClosed;
            Refresh();
        }

        public UpgradeBranch Selected { get; private set; }
        public bool IsOpen => _open;

        /// <summary>Selects <paramref name="branch"/> and opens the screen (already open: just switches branch).</summary>
        public void OpenOn(UpgradeBranch branch)
        {
            Selected = branch;
            if (!_open)
            {
                _open = true;
                _popups.Open(_popup);
            }

            Refresh();
        }

        public void Dispose()
        {
            _view.BackRequested -= OnBackRequested;
            _view.UpgradeRequested -= OnUpgradeRequested;
            _view.BranchSelected -= Select;
            _wallet.Changed -= Refresh;
            _upgrades.Changed -= OnUpgraded;
            _popups.Closed -= OnPopupClosed;
            _view.SetPreview(false, Selected);
        }

        private void Select(UpgradeBranch branch)
        {
            Selected = branch;
            Refresh();
        }

        private void Refresh()
        {
            _view.SetCoins(_wallet.Coins);
            for (int i = 0; i < Branches.Length; i++)
                _view.SetTab(Branches[i], Branches[i] == Selected, _upgrades.Has(Branches[i]));

            UpgradeBranchDefinition definition = _upgrades.GetDefinition(Selected);
            UpgradePreview preview = _upgrades.PreviewStats(Selected);
            _view.SetBranch(definition != null ? definition.DisplayName : Selected.ToString(), preview.Level, preview.MaxLevel,
                Clamp01(preview.Current), Clamp01(preview.Next));

            bool maxed = _upgrades.IsMaxed(Selected);
            _view.SetUpgradeButton(maxed ? 0 : _upgrades.GetNextCost(Selected), maxed, _upgrades.CanBuy(Selected));
            _view.SetPreview(_open, Selected);
        }

        private void OnUpgradeRequested()
        {
            if (_open) _upgrades.TryBuy(Selected);
        }

        private void OnUpgraded(UpgradeBranch branch) => Refresh();

        private void OnBackRequested() => _popups.Close(_popup);

        private void OnPopupClosed(IPopup popup)
        {
            if (popup != _popup) return;

            _open = false;
            _view.SetPreview(false, Selected);
        }

        private static float Clamp01(float value) => value < 0f ? 0f : value > 1f ? 1f : value;
    }
}
