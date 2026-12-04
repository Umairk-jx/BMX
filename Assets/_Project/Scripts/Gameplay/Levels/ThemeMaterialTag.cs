using UnityEngine;

namespace BMX.Gameplay.Levels
{
    /// <summary>
    /// Step 47: marks a Renderer (or Unity Terrain) in a Prefab-mode environment for <see cref="ThemeApplier"/>, which swaps its
    /// shared material to the theme's material for <see cref="Slot"/>. Designer data only; no runtime logic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ThemeMaterialTag : MonoBehaviour
    {
        [SerializeField] private ThemeMaterialSlot _slot = ThemeMaterialSlot.Props;
        [SerializeField, Min(-1), Tooltip("Renderer material index to swap; -1 = every material. Ignored on Terrains.")]
        private int _materialIndex = -1;

        public ThemeMaterialSlot Slot => _slot;
        public int MaterialIndex => _materialIndex;

        internal void Configure(ThemeMaterialSlot slot, int materialIndex)
        {
            _slot = slot;
            _materialIndex = materialIndex;
        }
    }
}
