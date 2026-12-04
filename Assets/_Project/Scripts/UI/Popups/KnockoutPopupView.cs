using BMX.Core.Pooling;
using TMPro;
using UnityEngine;

namespace BMX.UI.Popups
{
    /// <summary>
    /// Pooled "KNOCKOUT! +coins" labels: spawned at the knocked bike's screen point (clamped on screen), then punch, rise and fade.
    /// One Update drives every popup; it idles when none are visible. Zero GC after Awake.
    /// </summary>
    public sealed class KnockoutPopupView : MonoBehaviour, IKnockoutPopupView, IScorePopupView
    {
        private struct Popup
        {
            public TMP_Text Label;
            public RectTransform Rect;
            public Vector2 From;
            public float Elapsed;
        }

        [SerializeField] private KnockoutFeedbackSettings _settings;
        [SerializeField, Tooltip("Popup label prefab (TMP UGUI). Anchors and pivot centred.")]
        private TMP_Text _popupPrefab;
        [SerializeField, Tooltip("Full-screen rect the popups live in (pivot centred).")]
        private RectTransform _layer;
        [SerializeField, Tooltip("Camera that renders the world (projects bike positions to the screen).")]
        private Camera _worldCamera;

        private ComponentPool<TMP_Text> _pool;
        private Popup[] _popups;
        private int _count;

        private void Awake()
        {
            int size = _settings.PoolSize;
            _pool = new ComponentPool<TMP_Text>(_popupPrefab, _layer, size, size);
            _pool.Prewarm(size);
            _popups = new Popup[size];
            enabled = false;
        }

        private void OnDestroy() => _pool?.Dispose();

        public void Show(Vector3 worldPosition, int coins) => Show(worldPosition, _settings.Format, coins);

        /// <summary>Same pooled popup with any TMP number format (stunt score etc.).</summary>
        public void Show(Vector3 worldPosition, string format, int value)
        {
            if (_count == _popups.Length) ReleaseAt(OldestIndex());

            TMP_Text label = _pool.Get(Vector3.zero, Quaternion.identity);
            label.SetText(format, value);
            ref Popup popup = ref _popups[_count++];
            popup = new Popup { Label = label, Rect = label.rectTransform, From = Project(worldPosition) };
            Apply(ref popup, 0f);
            enabled = true;
        }

        public void HideAll()
        {
            while (_count > 0) ReleaseAt(_count - 1);
            enabled = false;
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            float duration = _settings.Duration;

            for (int i = _count - 1; i >= 0; i--)
            {
                ref Popup popup = ref _popups[i];
                popup.Elapsed += deltaTime;
                float t = popup.Elapsed / duration;
                if (t >= 1f) ReleaseAt(i);
                else Apply(ref popup, t);
            }

            if (_count == 0) enabled = false;
        }

        private void Apply(ref Popup popup, float t)
        {
            popup.Rect.anchoredPosition = popup.From + new Vector2(0f, _settings.Rise * _settings.RiseCurve.Evaluate(t));
            float scale = Mathf.LerpUnclamped(_settings.PunchScale, 1f, _settings.ScaleCurve.Evaluate(t));
            popup.Rect.localScale = new Vector3(scale, scale, 1f);
            popup.Label.alpha = _settings.AlphaCurve.Evaluate(t);
        }

        private void ReleaseAt(int index)
        {
            _pool.Release(_popups[index].Label);
            _count--;
            _popups[index] = _popups[_count];
            _popups[_count] = default;
        }

        private int OldestIndex()
        {
            int oldest = 0;
            for (int i = 1; i < _count; i++)
                if (_popups[i].Elapsed > _popups[oldest].Elapsed) oldest = i;
            return oldest;
        }

        private Vector2 Project(Vector3 worldPosition)
        {
            Vector3 screen = _worldCamera.WorldToScreenPoint(worldPosition + Vector3.up * _settings.WorldHeight);
            if (screen.z <= 0f ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(_layer, screen, null, out Vector2 local))
                return Vector2.zero;

            Rect bounds = _layer.rect;
            float margin = _settings.ScreenMargin;
            local.x = Mathf.Clamp(local.x, bounds.xMin + margin, Mathf.Max(bounds.xMin + margin, bounds.xMax - margin));
            local.y = Mathf.Clamp(local.y, bounds.yMin + margin, Mathf.Max(bounds.yMin + margin, bounds.yMax - margin));
            return local;
        }
    }
}
