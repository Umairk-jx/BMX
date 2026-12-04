using System;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Pause
{
    /// <summary>Passive G5 pause popup content (the root's PopupView handles show / hide and the fade).</summary>
    public sealed class PauseView : MonoBehaviour, IPauseView
    {
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _homeButton;

        public event Action ResumeRequested;
        public event Action RestartRequested;
        public event Action HomeRequested;

        private void Awake()
        {
            _resumeButton.onClick.AddListener(OnResumeClicked);
            _restartButton.onClick.AddListener(OnRestartClicked);
            _homeButton.onClick.AddListener(OnHomeClicked);
        }

        private void OnDestroy()
        {
            _resumeButton.onClick.RemoveListener(OnResumeClicked);
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _homeButton.onClick.RemoveListener(OnHomeClicked);
        }

        public void SetHomeVisible(bool visible) => _homeButton.gameObject.SetActive(visible);

        private void OnResumeClicked() => ResumeRequested?.Invoke();

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private void OnHomeClicked() => HomeRequested?.Invoke();
    }
}
