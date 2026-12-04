using System;
using BMX.Gameplay.Race;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Results
{
    /// <summary>
    /// Passive Level Fail panel (G4 wireframe). Step 1: header + icon by reason (Off track shows Crashed), coins lost, stats, Revive,
    /// No thanks. Step 2: broken heart (pulse, then the halves split and fall; unscaled, D10) with the lives left. Step 3: Retry / Home.
    /// Store stays disabled until designed. Older layouts without the G4 fields keep working (Restart only).
    /// </summary>
    public sealed class FailView : MonoBehaviour, IFailView
    {
        private const float Idle = -1f;

        [SerializeField, Tooltip("Panel root toggled on Show/Hide.")]
        private GameObject _panel;
        [SerializeField, Tooltip("Header text by reason.")]
        private TMP_Text _reason;
        [SerializeField] private TMP_Text _coinsLost;
        [SerializeField] private TMP_Text _stunts;
        [SerializeField] private TMP_Text _knockouts;
        [SerializeField, Tooltip("Retry (restarts the level). Hidden until the end choices in G4 layouts.")]
        private Button _restartButton;

        [Header("G4 Level Fail")]
        [SerializeField] private GameObject _crashedIcon;
        [SerializeField] private GameObject _outOfTimeIcon;
        [SerializeField] private Button _reviveButton;
        [SerializeField] private Button _noThanksButton;
        [SerializeField] private Button _homeButton;
        [SerializeField, Tooltip("Disabled until the store is designed.")]
        private Button _storeButton;

        [Header("Broken heart")]
        [SerializeField] private RectTransform _heart;
        [SerializeField] private RectTransform _heartLeft;
        [SerializeField] private RectTransform _heartRight;
        [SerializeField] private TMP_Text _livesLeft;
        [SerializeField, Min(0.05f)] private float _pulseDuration = 0.35f;
        [SerializeField, Min(1f)] private float _pulseScale = 1.3f;
        [SerializeField, Min(0.05f)] private float _breakDuration = 0.6f;
        [SerializeField, Tooltip("Sideways / downward travel of each half (px).")]
        private Vector2 _breakTravel = new Vector2(45f, -110f);
        [SerializeField, Range(0f, 90f)] private float _breakAngle = 28f;

        private Vector2 _leftBase;
        private Vector2 _rightBase;
        private float _elapsed = Idle;
        private bool _g4;

        public event Action RestartRequested;
        public event Action ReviveRequested;
        public event Action NoThanksRequested;
        public event Action HomeRequested;
        public event Action LifeLostShown;

        private void Awake()
        {
            _g4 = _noThanksButton != null;
            if (_restartButton != null) _restartButton.onClick.AddListener(OnRestartClicked);
            if (_reviveButton != null) _reviveButton.onClick.AddListener(OnReviveClicked);
            if (_noThanksButton != null) _noThanksButton.onClick.AddListener(OnNoThanksClicked);
            if (_homeButton != null) _homeButton.onClick.AddListener(OnHomeClicked);
            if (_storeButton != null) _storeButton.interactable = false;
            if (_heartLeft != null) _leftBase = _heartLeft.anchoredPosition;
            if (_heartRight != null) _rightBase = _heartRight.anchoredPosition;
            enabled = false;
        }

        private void OnDestroy()
        {
            if (_restartButton != null) _restartButton.onClick.RemoveListener(OnRestartClicked);
            if (_reviveButton != null) _reviveButton.onClick.RemoveListener(OnReviveClicked);
            if (_noThanksButton != null) _noThanksButton.onClick.RemoveListener(OnNoThanksClicked);
            if (_homeButton != null) _homeButton.onClick.RemoveListener(OnHomeClicked);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < _pulseDuration)
            {
                float scale = 1f + (_pulseScale - 1f) * Mathf.Sin(_elapsed / _pulseDuration * Mathf.PI);
                _heart.localScale = new Vector3(scale, scale, 1f);
                return;
            }

            _heart.localScale = Vector3.one;
            float t = Mathf.Clamp01((_elapsed - _pulseDuration) / _breakDuration);
            SetHalves(t);
            if (t < 1f) return;

            _elapsed = Idle;
            enabled = false;
            LifeLostShown?.Invoke();
        }

        public void Show(RaceFailReason reason, int coinsLost, int stunts, int knockouts)
        {
            bool outOfTime = reason == RaceFailReason.OutOfTime;
            _reason.SetText(outOfTime ? "OUT OF TIME!" : "CRASHED!");
            if (_crashedIcon != null) _crashedIcon.SetActive(!outOfTime);
            if (_outOfTimeIcon != null) _outOfTimeIcon.SetActive(outOfTime);
            if (_coinsLost != null) _coinsLost.SetText("COINS LOST  {0}", coinsLost);
            if (_stunts != null) _stunts.SetText("{0}", stunts);
            if (_knockouts != null) _knockouts.SetText("{0}", knockouts);

            StopHeart();
            if (_heart != null) _heart.gameObject.SetActive(false);
            SetActive(_noThanksButton, true);
            SetActive(_homeButton, false);
            SetActive(_restartButton, !_g4);
            _panel.SetActive(true);
        }

        public void SetRevive(bool visible, bool interactable)
        {
            if (_reviveButton == null) return;

            _reviveButton.gameObject.SetActive(visible);
            _reviveButton.interactable = interactable;
        }

        public void ShowLifeLost(int livesLeft)
        {
            SetActive(_reviveButton, false);
            SetActive(_noThanksButton, false);
            if (_heart == null || _heartLeft == null || _heartRight == null)
            {
                LifeLostShown?.Invoke();
                return;
            }

            if (_livesLeft != null) _livesLeft.SetText("LIVES  {0}", livesLeft);
            _heart.gameObject.SetActive(true);
            SetHalves(0f);
            _elapsed = 0f;
            enabled = true;
        }

        public void ShowEndChoices(bool retry, bool home)
        {
            SetActive(_reviveButton, false);
            SetActive(_noThanksButton, false);
            SetActive(_restartButton, retry);
            SetActive(_homeButton, home);
        }

        public void Hide()
        {
            StopHeart();
            _panel.SetActive(false);
        }

        private void StopHeart()
        {
            _elapsed = Idle;
            enabled = false;
            if (_heart != null) _heart.localScale = Vector3.one;
            if (_heartLeft != null && _heartRight != null) SetHalves(0f);
        }

        /// <summary>0 = whole heart, 1 = halves split, tilted and dropped (ease-in fall).</summary>
        private void SetHalves(float t)
        {
            float fall = t * t;
            _heartLeft.anchoredPosition = _leftBase + new Vector2(-_breakTravel.x * t, _breakTravel.y * fall);
            _heartRight.anchoredPosition = _rightBase + new Vector2(_breakTravel.x * t, _breakTravel.y * fall);
            _heartLeft.localRotation = Quaternion.Euler(0f, 0f, _breakAngle * t);
            _heartRight.localRotation = Quaternion.Euler(0f, 0f, -_breakAngle * t);
        }

        private static void SetActive(Component component, bool active)
        {
            if (component != null) component.gameObject.SetActive(active);
        }

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private void OnReviveClicked() => ReviveRequested?.Invoke();

        private void OnNoThanksClicked() => NoThanksRequested?.Invoke();

        private void OnHomeClicked() => HomeRequested?.Invoke();
    }
}
