using BMX.Gameplay.Pickups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Hud
{
    /// <summary>
    /// Passive HUD view. Skips redundant writes so unchanged values never dirty the canvas.
    /// The component is enabled only while a pop (coins or position) plays, so it has no Update cost otherwise.
    /// </summary>
    public sealed class HudView : MonoBehaviour, IHudView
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

        private void Awake()
        {
            _coinsTransform = _coinsText.transform;
            _positionTransform = _positionText.transform;
            enabled = false;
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

        public void SetVisible(bool visible) => _group.alpha = visible ? 1f : 0f;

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
