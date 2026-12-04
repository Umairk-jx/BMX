using System;
using BMX.Gameplay.Pickups;
using BMX.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Hud
{
    /// <summary>
    /// Passive HUD view. Skips redundant writes so unchanged values never dirty the canvas.
    /// The component is enabled only while a pop (coins or position) plays, so it has no Update cost otherwise.
    /// </summary>
    public sealed class HudView : MonoBehaviour, IHudView, IHudRaceView
    {
        private const float FillEpsilon = 0.002f;
        private const float Idle = -1f;

        [SerializeField] private TMP_Text _coinsText;
        [SerializeField, Tooltip("Race position \"position/total\" (D13).")]
        private TMP_Text _positionText;
        [SerializeField, Tooltip("Fill rect anchored left; its anchorMax.x is set to the nitro charge (0–1).")]
        private RectTransform _nitroFill;
        [SerializeField] private Graphic _nitroFillGraphic;
        [SerializeField] private Color _nitroReadyColor = new Color(0.2f, 0.6f, 1f);
        [SerializeField] private Color _nitroBoostColor = new Color(1f, 0.55f, 0.1f);
        [SerializeField, Tooltip("Pop scale and duration for the coin counter and the position label.")]
        private PickupFeedbackSettings _feedback;
        [SerializeField, Tooltip("Whole-HUD fade group (hidden during the intro).")]
        private CanvasGroup _group;

        [Header("G2 race status")]
        [SerializeField, Tooltip("Fill rect anchored left; its anchorMax.x is set to the level progress (0–1).")]
        private RectTransform _progressFill;
        [SerializeField, Tooltip("Rider marker on the progress bar; its anchor x follows the progress.")]
        private RectTransform _progressMarker;
        [SerializeField] private GameObject _timerRoot;
        [SerializeField] private TMP_Text _timerText;
        [SerializeField, Min(0), Tooltip("At or below these seconds the timer uses the theme's Negative colour.")]
        private int _timerWarningSeconds = 10;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private GameObject _hintPanel;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private UITheme _theme;

        private Transform _coinsTransform;
        private Transform _positionTransform;
        private int _coins = int.MinValue;
        private int _position = int.MinValue;
        private int _total = int.MinValue;
        private float _fill = -1f;
        private bool _boosting;
        private bool _boostApplied;
        private float _coinPopElapsed = Idle;
        private float _positionPopElapsed = Idle;
        private float _progress = -1f;
        private int _seconds = int.MinValue;
        private int _timerVisible = -1;
        private int _pauseEnabled = -1;

        public event Action PauseClicked;

        private void Awake()
        {
            _coinsTransform = _coinsText.transform;
            _positionTransform = _positionText.transform;
            if (_pauseButton != null) _pauseButton.onClick.AddListener(OnPauseClicked);
            enabled = false;
        }

        private void OnDestroy()
        {
            if (_pauseButton != null) _pauseButton.onClick.RemoveListener(OnPauseClicked);
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            bool coinActive = TickPop(_coinsTransform, ref _coinPopElapsed, deltaTime);
            bool positionActive = TickPop(_positionTransform, ref _positionPopElapsed, deltaTime);
            if (!coinActive && !positionActive) enabled = false;
        }

        public void SetCoins(int coins)
        {
            if (coins == _coins) return;

            _coins = coins;
            _coinsText.SetText("{0}", coins);
        }

        public void SetPosition(int position, int total, bool pop)
        {
            if (position == _position && total == _total) return;

            _position = position;
            _total = total;
            _positionText.SetText("{0}/{1}", position, total);
            if (!pop) return;

            _positionPopElapsed = 0f;
            enabled = true;
        }

        public void SetNitro(float normalized, bool boosting)
        {
            normalized = Mathf.Clamp01(normalized);
            if (Mathf.Abs(normalized - _fill) > FillEpsilon || (normalized >= 1f && _fill < 1f))
            {
                _fill = normalized;
                _nitroFill.anchorMax = new Vector2(normalized, 1f);
            }

            if (_boostApplied && boosting == _boosting) return;

            _boostApplied = true;
            _boosting = boosting;
            _nitroFillGraphic.color = boosting ? _nitroBoostColor : _nitroReadyColor;
        }

        /// <summary>Also stops the hidden HUD from taking taps (Pause button).</summary>
        public void SetVisible(bool visible)
        {
            _group.alpha = visible ? 1f : 0f;
            _group.blocksRaycasts = visible;
            _group.interactable = visible;
        }

        public void SetProgress(float normalized)
        {
            if (_progressFill == null) return;

            normalized = Mathf.Clamp01(normalized);
            if (Mathf.Abs(normalized - _progress) <= FillEpsilon && !(normalized >= 1f && _progress < 1f)) return;

            _progress = normalized;
            _progressFill.anchorMax = new Vector2(normalized, 1f);
            if (_progressMarker == null) return;

            _progressMarker.anchorMin = new Vector2(normalized, _progressMarker.anchorMin.y);
            _progressMarker.anchorMax = new Vector2(normalized, _progressMarker.anchorMax.y);
        }

        public void SetTimerVisible(bool visible)
        {
            int state = visible ? 1 : 0;
            if (_timerRoot == null || state == _timerVisible) return;

            _timerVisible = state;
            _timerRoot.SetActive(visible);
        }

        public void SetTimer(int secondsLeft)
        {
            if (_timerText == null || secondsLeft == _seconds) return;

            _seconds = secondsLeft;
            int clamped = secondsLeft > 0 ? secondsLeft : 0;
            _timerText.SetText("{0}:{1:00}", clamped / 60, clamped % 60);
            if (_theme != null) _timerText.color = clamped <= _timerWarningSeconds ? _theme.Negative : _theme.Text;
        }

        public void SetPauseEnabled(bool enabled)
        {
            int state = enabled ? 1 : 0;
            if (_pauseButton == null || state == _pauseEnabled) return;

            _pauseEnabled = state;
            _pauseButton.interactable = enabled;
        }

        public void ShowHint(string text)
        {
            if (_hintPanel == null) return;

            if (_hintText != null) _hintText.SetText(text);
            _hintPanel.SetActive(true);
        }

        public void HideHint()
        {
            if (_hintPanel != null && _hintPanel.activeSelf) _hintPanel.SetActive(false);
        }

        private void OnPauseClicked() => PauseClicked?.Invoke();

        public void PopCoins()
        {
            _coinPopElapsed = 0f;
            enabled = true;
        }

        /// <summary>Sine scale pop; returns false once idle.</summary>
        private bool TickPop(Transform target, ref float elapsed, float deltaTime)
        {
            if (elapsed < 0f) return false;

            elapsed += deltaTime;
            float t = elapsed / _feedback.PopDuration;
            if (t >= 1f)
            {
                target.localScale = Vector3.one;
                elapsed = Idle;
                return false;
            }

            float scale = 1f + (_feedback.PopScale - 1f) * Mathf.Sin(t * Mathf.PI);
            target.localScale = new Vector3(scale, scale, 1f);
            return true;
        }
    }
}
