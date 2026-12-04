using BMX.Core.Scenes;
using BMX.UI.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Loading
{
    /// <summary>
    /// D27 Loading cover under GameRoot (survives scene loads): boy + BMX art, spinning tire, "Loading… n%" from the
    /// scene loader progress. Hidden until the loader shows it; the component (and its tire spin) only runs while visible.
    /// </summary>
    public sealed class LoadingScreenView : MonoBehaviour, ILoadingScreen
    {
        private const string LabelFormat = "Loading… {0:0}%";

        [SerializeField, Tooltip("Covers the whole screen; its Canvas should sort above every scene canvas.")]
        private CanvasGroup _group;
        [SerializeField, Tooltip("Optional. Image Type = Filled.")]
        private Image _progressFill;
        [SerializeField, Tooltip("Optional. Spins around Z while visible (unscaled time).")]
        private RectTransform _tire;
        [SerializeField, Tooltip("Degrees per second; negative = clockwise.")]
        private float _tireSpeed = -360f;
        [SerializeField, Tooltip("Optional. Shows 'Loading… n%'.")]
        private TMP_Text _label;
        [SerializeField, Tooltip("Optional. Full-screen backdrop behind the boy + BMX art; tinted with the theme background.")]
        private Image _background;
        [SerializeField, Tooltip("Optional. Label colour + font, bar colour, backdrop colour.")]
        private UITheme _theme;

        private int _shownPercent = -1;

        private void Awake()
        {
            ApplyTheme();
            Hide();
        }

        private void Update() => _tire.Rotate(0f, 0f, _tireSpeed * Time.unscaledDeltaTime);

        public void Show()
        {
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            enabled = _tire != null;
            SetProgress(0f);
        }

        /// <summary>Called every frame while loading; the label is rewritten only when the whole percent changes (no GC).</summary>
        public void SetProgress(float progress)
        {
            progress = Mathf.Clamp01(progress);
            if (_progressFill != null) _progressFill.fillAmount = progress;
            if (_label == null) return;

            int percent = Mathf.RoundToInt(progress * 100f);
            if (percent == _shownPercent) return;

            _shownPercent = percent;
            _label.SetText(LabelFormat, percent);
        }

        public void Hide()
        {
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            enabled = false;
        }

        private void ApplyTheme()
        {
            if (_theme == null) return;

            if (_background != null) _background.color = _theme.Background;
            if (_progressFill != null) _progressFill.color = _theme.Primary;
            if (_label == null) return;

            _label.color = _theme.Text;
            if (_theme.BodyFont != null) _label.font = _theme.BodyFont;
        }
    }
}
