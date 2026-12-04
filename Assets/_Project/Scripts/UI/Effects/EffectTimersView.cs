using BMX.Gameplay.Pickups;
using UnityEngine;

namespace BMX.UI.Effects
{
    /// <summary>One icon per <see cref="ActiveEffectId"/> (array index = id) with a fill whose anchorMax.x is the remaining time.</summary>
    public sealed class EffectTimersView : MonoBehaviour, IEffectTimersView
    {
        [SerializeField, Tooltip("Icon roots, indexed by ActiveEffectId.")]
        private GameObject[] _icons = new GameObject[ActiveEffects.Count];
        [SerializeField, Tooltip("Remaining-time fills (anchorMax.x driven 0..1), indexed by ActiveEffectId.")]
        private RectTransform[] _fills = new RectTransform[ActiveEffects.Count];

        public void SetActive(ActiveEffectId id, bool active)
        {
            GameObject icon = _icons[(int)id];
            if (icon != null && icon.activeSelf != active) icon.SetActive(active);
        }

        public void SetFill(ActiveEffectId id, float normalized)
        {
            RectTransform fill = _fills[(int)id];
            if (fill == null) return;

            Vector2 anchorMax = fill.anchorMax;
            anchorMax.x = Mathf.Clamp01(normalized);
            fill.anchorMax = anchorMax;
        }

        private void OnValidate()
        {
            if (_icons.Length != ActiveEffects.Count) System.Array.Resize(ref _icons, ActiveEffects.Count);
            if (_fills.Length != ActiveEffects.Count) System.Array.Resize(ref _fills, ActiveEffects.Count);
        }
    }
}
