using BMX.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Splash
{
    /// <summary>
    /// D27 Splash canvas in Boot.unity (not under GameRoot, so it unloads with Boot when the Menu loads). Thin view: sprites
    /// from <see cref="SplashSettings"/>, background colour from <see cref="UITheme"/>.
    /// </summary>
    public sealed class SplashView : MonoBehaviour, ISplashView
    {
        [SerializeField, Tooltip("Optional. Full-screen backdrop behind the art; tinted with the theme background.")]
        private Image _background;
        [SerializeField] private Image _art;
        [SerializeField] private Image _logo;
        [SerializeField, Tooltip("Optional.")]
        private UITheme _theme;

        public void Show(Sprite art, Sprite logo)
        {
            if (_background != null && _theme != null) _background.color = _theme.Background;
            SetSprite(_art, art);
            SetSprite(_logo, logo);
            gameObject.SetActive(true);
        }

        private static void SetSprite(Image image, Sprite sprite)
        {
            if (image == null || sprite == null) return;

            image.sprite = sprite;
            image.preserveAspect = true;
        }
    }
}
