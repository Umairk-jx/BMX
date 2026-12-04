using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Levels
{
    /// <summary>
    /// Step 47 (D18): swaps the shared materials of every <see cref="ThemeMaterialTag"/> under a Prefab-mode environment instance
    /// to the theme's slot material. Assigns <see cref="Renderer.sharedMaterials"/> / <see cref="Terrain.materialTemplate"/> only,
    /// so no per-renderer material instances are made and batching is kept. Empty theme slots keep the prefab's material.
    /// Runs once per level load (one array copy per tagged renderer); nothing to restore, the instance is destroyed on unload.
    /// </summary>
    public static class ThemeApplier
    {
        private static readonly List<ThemeMaterialTag> Tags = new List<ThemeMaterialTag>(64);

        /// <returns>Number of renderers / terrains changed.</returns>
        public static int Apply(GameObject environment, ThemeDefinition theme)
        {
            if (environment == null || theme == null) return 0;

            environment.GetComponentsInChildren(true, Tags);
            int changed = 0;
            for (int i = 0; i < Tags.Count; i++)
            {
                ThemeMaterialTag tag = Tags[i];
                Material material = theme.GetMaterial(tag.Slot);
                if (material == null) continue;

                if (tag.TryGetComponent(out Renderer renderer))
                {
                    if (Swap(renderer, material, tag.MaterialIndex)) changed++;
                }
                else if (tag.TryGetComponent(out Terrain terrain))
                {
                    terrain.materialTemplate = material;
                    changed++;
                }
                else
                {
                    Debug.LogWarning($"{nameof(ThemeApplier)}: '{tag.name}' has a {nameof(ThemeMaterialTag)} but no Renderer or Terrain.", tag);
                }
            }

            Tags.Clear();
            return changed;
        }

        private static bool Swap(Renderer renderer, Material material, int index)
        {
            Material[] materials = renderer.sharedMaterials;
            if (index >= materials.Length)
            {
                Debug.LogWarning($"{nameof(ThemeApplier)}: '{renderer.name}' has no material {index} ({materials.Length} materials).", renderer);
                return false;
            }

            if (index < 0)
            {
                for (int i = 0; i < materials.Length; i++) materials[i] = material;
            }
            else
            {
                materials[index] = material;
            }

            renderer.sharedMaterials = materials;
            return true;
        }
    }
}
