using System;
using BMX.Gameplay.Race;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Results
{
    /// <summary>Passive fail panel: reason, run coins lost, stunts, knockouts and a Restart button.</summary>
    public sealed class FailView : MonoBehaviour, IFailView
    {
        [SerializeField, Tooltip("Panel root toggled on Show/Hide.")]
        private GameObject _panel;
        [SerializeField] private TMP_Text _reason;
        [SerializeField] private TMP_Text _coinsLost;
        [SerializeField] private TMP_Text _stunts;
        [SerializeField] private TMP_Text _knockouts;
        [SerializeField] private Button _restartButton;

        public event Action RestartRequested;

        private void Awake() => _restartButton.onClick.AddListener(OnRestartClicked);

        private void OnDestroy() => _restartButton.onClick.RemoveListener(OnRestartClicked);

        public void Show(RaceFailReason reason, int coinsLost, int stunts, int knockouts)
        {
            _reason.SetText(ReasonText(reason));
            _coinsLost.SetText("COINS LOST  {0}", coinsLost);
            _stunts.SetText("STUNTS  {0}", stunts);
            _knockouts.SetText("KNOCKOUTS  {0}", knockouts);
            _panel.SetActive(true);
        }

        public void Hide() => _panel.SetActive(false);

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private static string ReasonText(RaceFailReason reason) => reason switch
        {
            RaceFailReason.Crashed => "CRASHED!",
            RaceFailReason.OffTrack => "OFF COURSE!",
            RaceFailReason.OutOfTime => "OUT OF TIME!",
            _ => "RACE FAILED"
        };
    }
}
