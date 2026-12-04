using BMX.Meta.Upgrades;
using BMX.UI.Menu;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Upgrades
{
    /// <summary>
    /// G6 bike preview: a scene camera aimed at the <see cref="MenuBackdrop"/> bike renders into a render texture shown by a RawImage;
    /// a highlight ring follows the selected part (projected each frame while visible, no GC). The camera renders only while visible.
    /// </summary>
    public sealed class UpgradesBikePreview : MonoBehaviour
    {
        [SerializeField, Tooltip("Scene camera aimed at the menu bike (disabled until the screen opens).")]
        private Camera _camera;
        [SerializeField] private MenuBackdrop _backdrop;
        [SerializeField] private RawImage _image;
        [SerializeField, Tooltip("Ring placed over the selected part (child of the RawImage). Optional.")]
        private RectTransform _highlight;
        [SerializeField, Min(64)] private int _textureSize = 1024;

        private RenderTexture _texture;
        private UpgradeBranch _part;
        private bool _visible;

        public void SetPart(UpgradeBranch part) => _part = part;

        public void SetVisible(bool visible)
        {
            if (_camera == null || _image == null) return;
            if (visible && _texture == null) CreateTexture();

            _visible = visible;
            _camera.enabled = visible;
            enabled = visible;
            if (_highlight != null && !visible) _highlight.gameObject.SetActive(false);
        }

        private void Awake()
        {
            if (_camera != null) _camera.enabled = false;
            enabled = false;
        }

        private void LateUpdate()
        {
            if (!_visible || _highlight == null) return;

            Vector2 anchor = default;
            bool found = _backdrop != null && _backdrop.TryGetPartPoint(_part, out Vector3 point) && Project(point, out anchor);
            if (_highlight.gameObject.activeSelf != found) _highlight.gameObject.SetActive(found);
            if (!found) return;

            _highlight.anchorMin = anchor;
            _highlight.anchorMax = anchor;
            _highlight.anchoredPosition = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (_texture == null) return;

            if (_camera != null) _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
        }

        private bool Project(Vector3 world, out Vector2 viewport)
        {
            Vector3 v = _camera.WorldToViewportPoint(world);
            viewport = new Vector2(v.x, v.y);
            return v.z > 0f && v.x >= 0f && v.x <= 1f && v.y >= 0f && v.y <= 1f;
        }

        private void CreateTexture()
        {
            _texture = new RenderTexture(_textureSize, _textureSize, 24) { name = "UpgradesPreview" };
            _camera.targetTexture = _texture;
            _image.texture = _texture;
        }
    }
}
