using UnityEngine;

namespace BMX.UI.Layout
{
    /// <summary>
    /// D22: stretches its RectTransform to Screen.safeArea (notches, rounded corners). Event-driven: applies on enable and when
    /// the canvas resizes (rotation / resolution), and only writes anchors when the safe area or screen size changed. No Update.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeArea : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _appliedArea;
        private Vector2Int _appliedScreen;

        private void Awake() => _rect = (RectTransform)transform;

        private void OnEnable() => Apply(true);

        private void OnRectTransformDimensionsChange()
        {
            if (_rect != null) Apply(false);
        }

        private void Apply(bool force)
        {
            Rect area = Screen.safeArea;
            var screen = new Vector2Int(Screen.width, Screen.height);
            if (!force && area == _appliedArea && screen == _appliedScreen) return;

            _appliedArea = area;
            _appliedScreen = screen;
            SafeAreaMath.ToAnchors(area, screen, out Vector2 anchorMin, out Vector2 anchorMax);
            _rect.anchorMin = anchorMin;
            _rect.anchorMax = anchorMax;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
