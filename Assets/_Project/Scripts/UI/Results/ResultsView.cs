using System;
using BMX.Gameplay.Race;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Results
{
    /// <summary>
    /// Passive Level Complete panel (G3 wireframe): place title, coin stack, Placement / Stunts / Knocks tiles, reward breakdown,
    /// 2x Coins, No thanks (after a delay), Home, Store (disabled until designed); optional Restart / Next / time for older layouts.
    /// On Show: confetti burst, coin stack bounce + shine sweep, all on unscaled time (D10). Enabled only while something animates.
    /// </summary>
    public sealed class ResultsView : MonoBehaviour, IResultsView
    {
        private static readonly string[] PodiumTitles = { "1ST PLACE!", "2ND PLACE", "3RD PLACE" };
        private const float Idle = -1f;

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
        [SerializeField, Tooltip("Optional (older layouts).")]
        private Button _restartButton;
        [SerializeField, Tooltip("Optional (app flow). Hidden when standalone or on the last level.")]
        private Button _nextButton;
        [SerializeField, Tooltip("Home (app flow). Hidden when standalone.")]
        private Button _menuButton;

        [Header("G3 Level Complete")]
        [SerializeField] private Button _doubleCoinsButton;
        [SerializeField, Tooltip("Appears after No Thanks Delay (unscaled s).")]
        private Button _noThanksButton;
        [SerializeField, Min(0f)] private float _noThanksDelay = 3f;
        [SerializeField, Tooltip("Disabled until the store is designed.")]
        private Button _storeButton;
        [SerializeField] private ConfettiBurst _confetti;
        [SerializeField, Tooltip("Scaled by the bounce.")]
        private RectTransform _coinStack;
        [SerializeField, Tooltip("Sweeps across the coin stack (inside a mask).")]
        private RectTransform _coinShine;
        [SerializeField, Min(0.05f)] private float _bounceDuration = 0.6f;
        [SerializeField, Min(1f)] private float _bounceScale = 1.3f;
        [SerializeField, Min(0.05f)] private float _shineDuration = 0.7f;
        [SerializeField, Min(0f), Tooltip("Shine starts this long after the bounce starts.")]
        private float _shineDelay = 0.35f;

        private float _elapsed = Idle;
        private float _noThanksLeft = Idle;
        private float _shineTravel;

        public event Action RestartRequested;
        public event Action NextRequested;
        public event Action MenuRequested;
        public event Action DoubleCoinsRequested;
        public event Action NoThanksRequested;

        private void Awake()
        {
            if (_restartButton != null) _restartButton.onClick.AddListener(OnRestartClicked);
            if (_nextButton != null) _nextButton.onClick.AddListener(OnNextClicked);
            if (_menuButton != null) _menuButton.onClick.AddListener(OnMenuClicked);
            if (_doubleCoinsButton != null) _doubleCoinsButton.onClick.AddListener(OnDoubleCoinsClicked);
            if (_noThanksButton != null) _noThanksButton.onClick.AddListener(OnNoThanksClicked);
            if (_storeButton != null) _storeButton.interactable = false;
            if (_coinShine != null && _coinShine.parent is RectTransform shineArea)
                _shineTravel = (shineArea.rect.width + _coinShine.rect.width) * 0.5f;
            enabled = false;
        }

        private void OnDestroy()
        {
            if (_restartButton != null) _restartButton.onClick.RemoveListener(OnRestartClicked);
            if (_nextButton != null) _nextButton.onClick.RemoveListener(OnNextClicked);
            if (_menuButton != null) _menuButton.onClick.RemoveListener(OnMenuClicked);
            if (_doubleCoinsButton != null) _doubleCoinsButton.onClick.RemoveListener(OnDoubleCoinsClicked);
            if (_noThanksButton != null) _noThanksButton.onClick.RemoveListener(OnNoThanksClicked);
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            bool animating = false;
            if (_elapsed >= 0f)
            {
                _elapsed += deltaTime;
                animating = TickBounce(_elapsed) | TickShine(_elapsed - _shineDelay);
                if (!animating) _elapsed = Idle;
            }

            bool waiting = TickNoThanks(deltaTime);
            if (!animating && !waiting) enabled = false;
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

            _position.SetText("{0}/{1}", position, racerCount);
            if (_time != null) _time.SetText("TIME  {0:2}s", raceTime);
            _coins.SetText("+{0}", coins);
            _stunts.SetText("{0}", stunts);
            _knockouts.SetText("{0}", knockouts);
            _panel.SetActive(true);

            if (_noThanksButton != null)
            {
                _noThanksButton.gameObject.SetActive(false);
                _noThanksLeft = _noThanksDelay;
            }

            if (_confetti != null) _confetti.Play();
            _elapsed = 0f;
            enabled = true;
        }

        public void SetDoubleCoins(bool visible, bool interactable)
        {
            if (_doubleCoinsButton == null) return;

            _doubleCoinsButton.gameObject.SetActive(visible);
            _doubleCoinsButton.interactable = interactable;
        }

        /// <summary>Replays bounce + shine; the No thanks countdown is not restarted.</summary>
        public void SetCoinsTotal(int coins)
        {
            _coins.SetText("+{0}", coins);
            _elapsed = 0f;
            enabled = true;
        }

        public void ShowRewards(RaceRewards rewards)
        {
            if (_finishReward != null) _finishReward.SetText("FINISH  +{0}", rewards.FinishReward);
            if (_stuntBonus != null) _stuntBonus.SetText("CLEAN STUNTS x{0}  +{1}", rewards.CleanStunts, rewards.StuntBonus);
            if (_knockoutCoins != null) _knockoutCoins.SetText("KNOCKOUTS x{0}  +{1}", rewards.Knockouts, rewards.KnockoutCoins);
            if (_collectedCoins != null) _collectedCoins.SetText("COLLECTED  +{0}", rewards.CollectedCoins);
        }

        public void Hide()
        {
            _elapsed = Idle;
            _noThanksLeft = Idle;
            enabled = false;
            if (_coinStack != null) _coinStack.localScale = Vector3.one;
            if (_confetti != null) _confetti.Stop();
            _panel.SetActive(false);
        }

        /// <summary>Overshoot pop of the coin stack: up to the bounce scale, a small dip, settle at 1.</summary>
        private bool TickBounce(float elapsed)
        {
            if (_coinStack == null) return false;

            float t = elapsed / _bounceDuration;
            if (t >= 1f)
            {
                _coinStack.localScale = Vector3.one;
                return false;
            }

            float scale = 1f + (_bounceScale - 1f) * Mathf.Sin(t * Mathf.PI * 2f) * (1f - t);
            _coinStack.localScale = new Vector3(scale, scale, 1f);
            return true;
        }

        /// <summary>Shine bar slides from left of the stack to right of it once.</summary>
        private bool TickShine(float elapsed)
        {
            if (_coinShine == null) return false;
            if (elapsed < 0f) return true;

            float t = elapsed / _shineDuration;
            bool running = t < 1f;
            float x = running ? Mathf.Lerp(-_shineTravel, _shineTravel, t) : -_shineTravel;
            _coinShine.anchoredPosition = new Vector2(x, _coinShine.anchoredPosition.y);
            return running;
        }

        private bool TickNoThanks(float deltaTime)
        {
            if (_noThanksLeft < 0f) return false;

            _noThanksLeft -= deltaTime;
            if (_noThanksLeft > 0f) return true;

            _noThanksLeft = Idle;
            _noThanksButton.gameObject.SetActive(true);
            return false;
        }

        private void OnDoubleCoinsClicked() => DoubleCoinsRequested?.Invoke();

        private void OnNoThanksClicked() => NoThanksRequested?.Invoke();

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private void OnNextClicked() => NextRequested?.Invoke();

        private void OnMenuClicked() => MenuRequested?.Invoke();
    }
}
