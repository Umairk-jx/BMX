using BMX.UI.Theme;
using UnityEngine;

namespace BMX.UI.Popups
{
    /// <summary>
    /// Popup root for the <see cref="PopupStack"/>: fades a CanvasGroup in and out over <see cref="UITheme.PopupFadeTime"/>
    /// (unscaled time, so it works during pause and slow motion) and blocks input only while shown.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class PopupView : MonoBehaviour, IPopup
    {
        [SerializeField, Tooltip("Fade time source. Empty = show and hide instantly.")]
        private UITheme _theme;

        private CanvasGroup _group;
        private float _target;

        private float FadeTime => _theme != null ? _theme.PopupFadeTime : 0f;

        /// <summary>Leave the popup inactive in the scene; Show activates it. Looked up lazily because Awake runs only on activation.</summary>
        private CanvasGroup Group => _group != null ? _group : _group = GetComponent<CanvasGroup>();

        public void Show()
        {
            if (!gameObject.activeSelf) Group.alpha = 0f;
            gameObject.SetActive(true);
            _target = 1f;
            SetInteractive(true);
            if (FadeTime <= 0f) Group.alpha = 1f;
        }

        public void Hide()
        {
            _target = 0f;
            SetInteractive(false);
            if (FadeTime <= 0f || !gameObject.activeInHierarchy) Deactivate();
        }

        private void Update()
        {
            float step = FadeTime > 0f ? Time.unscaledDeltaTime / FadeTime : 1f;
            Group.alpha = Mathf.MoveTowards(Group.alpha, _target, step);
            if (_target <= 0f && Group.alpha <= 0f) Deactivate();
        }

        private void Deactivate()
        {
            Group.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void SetInteractive(bool value)
        {
            Group.interactable = value;
            Group.blocksRaycasts = value;
        }
    }
}
