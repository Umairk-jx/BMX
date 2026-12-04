using System;
using BMX.Meta.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BMX.UI.Upgrades
{
    /// <summary>
    /// G6 Upgrades screen ("Gear Up"), passive; built and wired by UpgradesLayoutBuilder (D29). Tabs are ordered Tires, Body, Nitro
    /// (<see cref="UpgradeBranch"/> values). The stat bar is two filled images: gain (next level) behind the current fill.
    /// Texts use SetText (no GC per update).
    /// </summary>
    public sealed class UpgradesView : MonoBehaviour, IUpgradesView
    {
        [SerializeField] private Button _backButton;
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField, Tooltip("One per branch, in UpgradeBranch order: Tires, Body, Nitro.")]
        private Button[] _tabs = new Button[0];
        [SerializeField] private Color _tabSelectedColor = new Color(0.85f, 0.28f, 0.06f);
        [SerializeField] private Color _tabIdleColor = new Color(0.93f, 0.92f, 0.9f);
        [SerializeField] private TMP_Text _branchNameText;
        [SerializeField, Tooltip("\"LV n/max\".")]
        private TMP_Text _levelText;
        [SerializeField, Tooltip("Filled image: current upgrade amount.")]
        private Image _statFill;
        [SerializeField, Tooltip("Filled image behind the current fill: amount after the next purchase.")]
        private Image _statGainFill;
        [SerializeField] private Button _upgradeButton;
        [SerializeField, Tooltip("\"UPGRADE n\" or \"MAXED\".")]
        private TMP_Text _upgradeLabel;
        [SerializeField, Tooltip("Optional render-texture preview of the menu bike.")]
        private UpgradesBikePreview _preview;

        private UnityAction[] _tabActions = new UnityAction[0];

        public event Action BackRequested;
        public event Action UpgradeRequested;
        public event Action<UpgradeBranch> BranchSelected;

        private void Awake()
        {
            _backButton.onClick.AddListener(OnBackClicked);
            _upgradeButton.onClick.AddListener(OnUpgradeClicked);
            _tabActions = new UnityAction[_tabs.Length];
            for (int i = 0; i < _tabs.Length; i++)
            {
                var branch = (UpgradeBranch)i;
                _tabActions[i] = () => BranchSelected?.Invoke(branch);
                if (_tabs[i] != null) _tabs[i].onClick.AddListener(_tabActions[i]);
            }
        }

        private void OnDestroy()
        {
            _backButton.onClick.RemoveListener(OnBackClicked);
            _upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null) _tabs[i].onClick.RemoveListener(_tabActions[i]);
        }

        public void SetCoins(int coins) => _coinsText.SetText("{0}", coins);

        public void SetTab(UpgradeBranch branch, bool selected, bool available)
        {
            int index = (int)branch;
            if (index < 0 || index >= _tabs.Length || _tabs[index] == null) return;

            Button tab = _tabs[index];
            tab.interactable = available;
            if (tab.targetGraphic != null) tab.targetGraphic.color = selected ? _tabSelectedColor : _tabIdleColor;
        }

        public void SetBranch(string displayName, int level, int maxLevel, float current, float next)
        {
            _branchNameText.SetText(displayName);
            _levelText.SetText("LV {0}/{1}", level, maxLevel);
            _statFill.fillAmount = current;
            _statGainFill.fillAmount = next;
        }

        public void SetUpgradeButton(int cost, bool maxed, bool interactable)
        {
            _upgradeButton.interactable = interactable;
            if (maxed) _upgradeLabel.SetText("MAXED");
            else _upgradeLabel.SetText("UPGRADE  {0}", cost);
        }

        public void SetPreview(bool visible, UpgradeBranch part)
        {
            if (_preview == null) return;

            _preview.SetPart(part);
            _preview.SetVisible(visible);
        }

        private void OnBackClicked() => BackRequested?.Invoke();

        private void OnUpgradeClicked() => UpgradeRequested?.Invoke();
    }
}
