using UnityEngine;
using UnityEngine.Rendering;

namespace BMX.Gameplay.Levels
{
    /// <summary>The RenderSettings a <see cref="ThemeDefinition"/> overrides, captured before and restored on level leave.</summary>
    public readonly struct RenderSettingsSnapshot
    {
        private readonly Material _skybox;
        private readonly AmbientMode _ambientMode;
        private readonly Color _ambientLight;
        private readonly Color _ambientSky;
        private readonly Color _ambientEquator;
        private readonly Color _ambientGround;
        private readonly float _ambientIntensity;
        private readonly bool _fog;
        private readonly FogMode _fogMode;
        private readonly Color _fogColor;
        private readonly float _fogDensity;
        private readonly float _fogStart;
        private readonly float _fogEnd;

        private RenderSettingsSnapshot(bool capture)
        {
            _skybox = RenderSettings.skybox;
            _ambientMode = RenderSettings.ambientMode;
            _ambientLight = RenderSettings.ambientLight;
            _ambientSky = RenderSettings.ambientSkyColor;
            _ambientEquator = RenderSettings.ambientEquatorColor;
            _ambientGround = RenderSettings.ambientGroundColor;
            _ambientIntensity = RenderSettings.ambientIntensity;
            _fog = RenderSettings.fog;
            _fogMode = RenderSettings.fogMode;
            _fogColor = RenderSettings.fogColor;
            _fogDensity = RenderSettings.fogDensity;
            _fogStart = RenderSettings.fogStartDistance;
            _fogEnd = RenderSettings.fogEndDistance;
        }

        public static RenderSettingsSnapshot Capture() => new RenderSettingsSnapshot(true);

        public static void Apply(ThemeDefinition theme)
        {
            RenderSettings.skybox = theme.Skybox;
            RenderSettings.ambientMode = theme.AmbientMode;
            RenderSettings.ambientLight = theme.AmbientColor;
            RenderSettings.ambientSkyColor = theme.AmbientSkyColor;
            RenderSettings.ambientEquatorColor = theme.AmbientEquatorColor;
            RenderSettings.ambientGroundColor = theme.AmbientGroundColor;
            RenderSettings.ambientIntensity = theme.AmbientIntensity;
            RenderSettings.fog = theme.Fog;
            RenderSettings.fogMode = theme.FogMode;
            RenderSettings.fogColor = theme.FogColor;
            RenderSettings.fogDensity = theme.FogDensity;
            RenderSettings.fogStartDistance = theme.FogStart;
            RenderSettings.fogEndDistance = theme.FogEnd;
            DynamicGI.UpdateEnvironment();
        }

        public void Restore()
        {
            RenderSettings.skybox = _skybox;
            RenderSettings.ambientMode = _ambientMode;
            RenderSettings.ambientLight = _ambientLight;
            RenderSettings.ambientSkyColor = _ambientSky;
            RenderSettings.ambientEquatorColor = _ambientEquator;
            RenderSettings.ambientGroundColor = _ambientGround;
            RenderSettings.ambientIntensity = _ambientIntensity;
            RenderSettings.fog = _fog;
            RenderSettings.fogMode = _fogMode;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogDensity = _fogDensity;
            RenderSettings.fogStartDistance = _fogStart;
            RenderSettings.fogEndDistance = _fogEnd;
            DynamicGI.UpdateEnvironment();
        }
    }
}
