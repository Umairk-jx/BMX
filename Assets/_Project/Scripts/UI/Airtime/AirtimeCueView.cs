using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Airtime
{
    /// <summary>
    /// Small cue beside the rider: remaining airtime text + trick progress bar, recoloured when the trick cannot finish.
    /// Follows the target's screen point in LateUpdate; enabled only while shown. Zero GC.
    /// </summary>
    public sealed class AirtimeCueView : MonoBehaviour, IAirtimeCueView
    {
        [SerializeField] private AirtimeCueSettings _settings;
        [SerializeField, Tooltip("Cue root (pivot centred), moved to the rider's screen point.")]
        private RectTransform _cue;
        [SerializeField, Tooltip("Full-screen rect the cue lives in (pivot centred).")]
        private RectTransform _layer;
        [SerializeField] private TMP_Text _label;
        [SerializeField, Tooltip("Progress fill; anchorMax.x is driven 0..1.")]
        private RectTransform _fill;
        [SerializeField] private Graphic _fillGraphic;
        [SerializeField, Tooltip("Camera that renders the world (projects the rider to the screen).")]
        private Camera _worldCamera;

        private Transform _target;
        private bool _hasColor;
        private bool _atRisk;

        /// <summary>The rider the cue follows. Set once by the binder.</summary>
        public void SetTarget(Transform target) => _target = target;

        public void Show()
        {
            _cue.gameObject.SetActive(true);
            enabled = true;
            Follow();
        }

        public void Hide()
        {
            _cue.gameObject.SetActive(false);
            enabled = false;
        }

        public void Set(float remaining, float stuntProgress, bool atRisk)
        {
            _label.SetText(_settings.Format, remaining);

            Vector2 anchorMax = _fill.anchorMax;
            anchorMax.x = Mathf.Clamp01(stuntProgress);
            _fill.anchorMax = anchorMax;

            if (_hasColor && atRisk == _atRisk) return;

            _hasColor = true;
            _atRisk = atRisk;
            Color color = atRisk ? _settings.RiskColor : _settings.SafeColor;
            _label.color = color;
            _fillGraphic.color = color;
        }

        private void LateUpdate() => Follow();

        private void Follow()
        {
            if (_target == null) return;

            Vector3 screen = _worldCamera.WorldToScreenPoint(_target.position + _settings.WorldOffset);
            if (screen.z <= 0f ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(_layer, screen, null, out Vector2 local))
                return;

            _cue.anchoredPosition = local + _settings.ScreenOffset;
        }
    }
}
