using System;
using TMPro;
using UnityEngine;

namespace BMX.UI.Results
{
    /// <summary>
    /// "FINISH!" title punches in, the position line follows, the banner fades out and raises <see cref="Completed"/>
    /// after <see cref="FinishBannerSettings.ResultsDelay"/>. Enabled only while playing. Zero GC.
    /// </summary>
    public sealed class FinishBannerView : MonoBehaviour, IFinishBannerView
    {
        private const string Th = "{0}TH <size=55%>/ {1}</size>";
        private const string St = "{0}ST <size=55%>/ {1}</size>";
        private const string Nd = "{0}ND <size=55%>/ {1}</size>";
        private const string Rd = "{0}RD <size=55%>/ {1}</size>";
        private const float FadeInSpeed = 3f;

        [SerializeField] private FinishBannerSettings _settings;
        [SerializeField, Tooltip("Banner root fade.")]
        private CanvasGroup _group;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _position;

        private Transform _titleTransform;
        private Transform _positionTransform;
        private float _elapsed;

        public event Action Completed;

        private void Awake()
        {
            _titleTransform = _title.transform;
            _positionTransform = _position.transform;
            Hide();
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float total = _settings.ResultsDelay;
            if (_elapsed >= total)
            {
                Hide();
                Completed?.Invoke();
                return;
            }

            Apply(total);
        }

        public void Show(int position, int racerCount)
        {
            _position.SetText(OrdinalFormat(position), position, racerCount);
            _elapsed = 0f;
            Apply(_settings.ResultsDelay);
            enabled = true;
        }

        public void Hide()
        {
            _group.alpha = 0f;
            enabled = false;
        }

        private void Apply(float total)
        {
            float inDuration = _settings.InDuration;
            float titleT = Mathf.Clamp01(_elapsed / inDuration);
            float positionT = Mathf.Clamp01((_elapsed - _settings.PositionDelay) / inDuration);

            SetPunch(_titleTransform, titleT);
            SetPunch(_positionTransform, positionT);
            _position.alpha = Mathf.Clamp01(positionT * FadeInSpeed);
            _group.alpha = Mathf.Min(Mathf.Clamp01(titleT * FadeInSpeed), Mathf.Clamp01((total - _elapsed) / _settings.OutDuration));
        }

        private void SetPunch(Transform target, float t)
        {
            float scale = Mathf.LerpUnclamped(_settings.PunchScale, 1f, _settings.PunchCurve.Evaluate(t));
            target.localScale = new Vector3(scale, scale, 1f);
        }

        private static string OrdinalFormat(int position)
        {
            int lastTwo = position % 100;
            if (lastTwo >= 11 && lastTwo <= 13) return Th;

            switch (position % 10)
            {
                case 1: return St;
                case 2: return Nd;
                case 3: return Rd;
                default: return Th;
            }
        }
    }
}
