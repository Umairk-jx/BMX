using System;
using BMX.Gameplay.Race;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Results
{
    /// <summary>Passive results panel: place title, position, time, total coins, stunts, knockouts, optional reward breakdown, Restart and optional Next / Menu buttons.</summary>
    public sealed class ResultsView : MonoBehaviour, IResultsView
    {
        private static readonly string[] PodiumTitles = { "1ST PLACE!", "2ND PLACE", "3RD PLACE" };

        [SerializeField, Tooltip("Panel root toggled on Show/Hide.")]
        private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _position;
        [SerializeField] private TMP_Text _time;
        [SerializeField] private TMP_Text _coins;
        [SerializeField] private TMP_Text _stunts;
        [SerializeField] private TMP_Text _knockouts;
        [Header("Reward breakdown (optional)")]
        [SerializeField] private TMP_Text _finishReward;
        [SerializeField] private TMP_Text _stuntBonus;
        [SerializeField] private TMP_Text _knockoutCoins;
        [SerializeField] private TMP_Text _collectedCoins;
        [SerializeField] private Button _restartButton;
        [SerializeField, Tooltip("Optional (app flow). Hidden when standalone or on the last level.")]
        private Button _nextButton;
        [SerializeField, Tooltip("Optional (app flow). Hidden when standalone.")]
        private Button _menuButton;

        public event Action RestartRequested;
        public event Action NextRequested;
        public event Action MenuRequested;

        private void Awake()
        {
            _restartButton.onClick.AddListener(OnRestartClicked);
            if (_nextButton != null) _nextButton.onClick.AddListener(OnNextClicked);
            if (_menuButton != null) _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnDestroy()
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            if (_nextButton != null) _nextButton.onClick.RemoveListener(OnNextClicked);
            if (_menuButton != null) _menuButton.onClick.RemoveListener(OnMenuClicked);
        }

        public void SetNavigation(bool menu, bool next)
        {
            if (_menuButton != null) _menuButton.gameObject.SetActive(menu);
            if (_nextButton != null) _nextButton.gameObject.SetActive(next);
        }

        public void Show(int position, int racerCount, float raceTime, int coins, int stunts, int knockouts)
        {
            if (position >= 1 && position <= PodiumTitles.Length) _title.SetText(PodiumTitles[position - 1]);
            else _title.SetText("{0}TH PLACE", position);

            _position.SetText("POSITION  {0}/{1}", position, racerCount);
            _time.SetText("TIME  {0:2}s", raceTime);
            _coins.SetText("COINS  +{0}", coins);
            _stunts.SetText("STUNTS  {0}", stunts);
            _knockouts.SetText("KNOCKOUTS  {0}", knockouts);
            _panel.SetActive(true);
        }

        public void ShowRewards(RaceRewards rewards)
        {
            if (_finishReward != null) _finishReward.SetText("FINISH  +{0}", rewards.FinishReward);
            if (_stuntBonus != null) _stuntBonus.SetText("CLEAN STUNTS x{0}  +{1}", rewards.CleanStunts, rewards.StuntBonus);
            if (_knockoutCoins != null) _knockoutCoins.SetText("KNOCKOUTS x{0}  +{1}", rewards.Knockouts, rewards.KnockoutCoins);
            if (_collectedCoins != null) _collectedCoins.SetText("COLLECTED  +{0}", rewards.CollectedCoins);
        }

        public void Hide() => _panel.SetActive(false);

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private void OnNextClicked() => NextRequested?.Invoke();

        private void OnMenuClicked() => MenuRequested?.Invoke();
    }
}
