using TMPro;
using UnityEngine;

namespace BMX.UI.Theme
{
    /// <summary>D27: shared look for all screens and popups (colours, fonts, button sprites, popup timing). Data only.</summary>
    [CreateAssetMenu(menuName = "BMX/UI/UI Theme", fileName = "UITheme")]
    public sealed class UITheme : ScriptableObject
    {
        [Header("Colours")]
        [SerializeField] private Color _primary = new Color(1f, 0.6f, 0.1f);
        [SerializeField] private Color _secondary = new Color(0.15f, 0.55f, 0.95f);
        [SerializeField] private Color _background = new Color(0.08f, 0.09f, 0.12f, 0.92f);
        [SerializeField] private Color _text = Color.white;
        [SerializeField, Tooltip("Rewards, Clean, success.")]
        private Color _positive = new Color(0.3f, 0.85f, 0.35f);
        [SerializeField, Tooltip("Fail, lost life, errors.")]
        private Color _negative = new Color(0.95f, 0.25f, 0.25f);

        [Header("Fonts")]
        [SerializeField] private TMP_FontAsset _titleFont;
        [SerializeField] private TMP_FontAsset _bodyFont;

        [Header("Button sprites")]
        [SerializeField] private Sprite _primaryButton;
        [SerializeField] private Sprite _secondaryButton;
        [SerializeField] private Sprite _closeButton;

        [Header("Popups")]
        [SerializeField, Min(0f), Tooltip("Fade in / out time (s, unscaled).")]
        private float _popupFadeTime = 0.15f;

        public Color Primary => _primary;
        public Color Secondary => _secondary;
        public Color Background => _background;
        public Color Text => _text;
        public Color Positive => _positive;
        public Color Negative => _negative;
        public TMP_FontAsset TitleFont => _titleFont;
        public TMP_FontAsset BodyFont => _bodyFont;
        public Sprite PrimaryButton => _primaryButton;
        public Sprite SecondaryButton => _secondaryButton;
        public Sprite CloseButton => _closeButton;
        public float PopupFadeTime => _popupFadeTime;
    }
}
