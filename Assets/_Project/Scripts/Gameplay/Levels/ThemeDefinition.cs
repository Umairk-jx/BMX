using UnityEngine;
using UnityEngine.Rendering;

namespace BMX.Gameplay.Levels
{
    /// <summary>
    /// D18: look applied with a Prefab-mode environment: skybox, ambient, fog, shared materials per <see cref="ThemeMaterialSlot"/>
    /// (step 47, swapped by <see cref="ThemeApplier"/>) and the theme's weather prefab. Data only.
    /// </summary>
    [CreateAssetMenu(menuName = "BMX/Levels/Theme Definition", fileName = "Theme")]
    public sealed class ThemeDefinition : ScriptableObject
    {
        [Header("Sky")]
        [SerializeField, Tooltip("Skybox material. Empty = no skybox (camera background).")]
        private Material _skybox;

        [Header("Ambient")]
        [SerializeField] private AmbientMode _ambientMode = AmbientMode.Trilight;
        [SerializeField, Tooltip("Flat mode colour.")]
        private Color _ambientColor = new Color(0.5f, 0.5f, 0.5f);
        [SerializeField, Tooltip("Trilight sky colour.")]
        private Color _ambientSkyColor = new Color(0.55f, 0.65f, 0.8f);
        [SerializeField, Tooltip("Trilight equator colour.")]
        private Color _ambientEquatorColor = new Color(0.45f, 0.45f, 0.45f);
        [SerializeField, Tooltip("Trilight ground colour.")]
        private Color _ambientGroundColor = new Color(0.25f, 0.22f, 0.2f);
        [SerializeField, Min(0f), Tooltip("Skybox mode intensity.")]
        private float _ambientIntensity = 1f;

        [Header("Fog")]
        [SerializeField] private bool _fog;
        [SerializeField] private FogMode _fogMode = FogMode.Linear;
        [SerializeField] private Color _fogColor = new Color(0.7f, 0.75f, 0.8f);
        [SerializeField, Min(0f), Tooltip("Exponential modes.")]
        private float _fogDensity = 0.01f;
        [SerializeField, Min(0f), Tooltip("Linear mode start (m).")]
        private float _fogStart = 60f;
        [SerializeField, Min(0f), Tooltip("Linear mode end (m).")]
        private float _fogEnd = 300f;

        [Header("Materials (step 47)")]
        [SerializeField, Tooltip("Shared material for environment renderers / Terrains tagged Terrain. Empty = keep the prefab's.")]
        private Material _terrainMaterial;
        [SerializeField, Tooltip("Shared material for renderers tagged Rocks. Empty = keep the prefab's.")]
        private Material _rocksMaterial;
        [SerializeField, Tooltip("Shared material for renderers tagged Props. Empty = keep the prefab's.")]
        private Material _propsMaterial;

        [Header("Weather (step 47)")]
        [SerializeField, Tooltip("Weather FX prefab for this theme (spawned by the weather system, step 48). Empty = clear weather.")]
        private GameObject _weatherPrefab;

        public GameObject WeatherPrefab => _weatherPrefab;

        /// <summary>Material for <paramref name="slot"/>; null = keep the environment prefab's own.</summary>
        public Material GetMaterial(ThemeMaterialSlot slot)
        {
            switch (slot)
            {
                case ThemeMaterialSlot.Terrain: return _terrainMaterial;
                case ThemeMaterialSlot.Rocks: return _rocksMaterial;
                case ThemeMaterialSlot.Props: return _propsMaterial;
                default: return null;
            }
        }

        public Material Skybox => _skybox;
        public AmbientMode AmbientMode => _ambientMode;
        public Color AmbientColor => _ambientColor;
        public Color AmbientSkyColor => _ambientSkyColor;
        public Color AmbientEquatorColor => _ambientEquatorColor;
        public Color AmbientGroundColor => _ambientGroundColor;
        public float AmbientIntensity => _ambientIntensity;
        public bool Fog => _fog;
        public FogMode FogMode => _fogMode;
        public Color FogColor => _fogColor;
        public float FogDensity => _fogDensity;
        public float FogStart => _fogStart;
        public float FogEnd => _fogEnd;
    }
}
