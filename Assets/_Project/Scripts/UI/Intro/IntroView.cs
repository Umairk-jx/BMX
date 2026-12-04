using System;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Intro
{
    /// <summary>
    /// Passive intro panel: controls card + Start button over a full-screen tap catcher. Both raise <see cref="StartRequested"/>.
    /// FadeOut stops input at once and fades the group; the component is enabled only while fading.
    /// </summary>
    public sealed class IntroView : MonoBehaviour, IIntroView
    {
        [SerializeField] private IntroSettings _settings;
        [SerializeField, Tooltip("Whole intro panel (alpha + raycast blocking).")]
        private CanvasGroup _group;
        [SerializeField] private Button _startButton;
        [SerializeField, Tooltip("Transparent full-screen button behind the panel: tap anywhere to start.")]
        private Button _tapCatcher;

        private float _elapsed;

        public event Action StartRequested;

        private void Awake()
        {
            _startButton.onClick.AddListener(OnStartClicked);
            _tapCatcher.onClick.AddListener(OnStartClicked);
            SetHidden();
        }

        private void OnDestroy()
        {
            _startButton.onClick.RemoveListener(OnStartClicked);
            _tapCatcher.onClick.RemoveListener(OnStartClicked);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float t = _elapsed / _settings.FadeOutDuration;
            if (t >= 1f)
            {
                SetHidden();
                return;
            }

            _group.alpha = 1f - _settings.FadeCurve.Evaluate(t);
        }

        public void Show()
        {
            enabled = false;
            _group.alpha = 1f;
            _group.interactable = true;
            _group.blocksRaycasts = true;
        }

        public void FadeOut()
        {
            if (!_group.blocksRaycasts) return;

            _group.interactable = false;
            _group.blocksRaycasts = false;
            _elapsed = 0f;
            enabled = true;
        }

        private void SetHidden()
        {
            _group.alpha = 0f;
            _group.interactable = false;
            _group.blocksRaycasts = false;
            enabled = false;
        }

        private void OnStartClicked()
        {
            if (_group.interactable) StartRequested?.Invoke();
        }
    }
}
