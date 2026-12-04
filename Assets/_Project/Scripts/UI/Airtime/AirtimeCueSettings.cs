using UnityEngine;

namespace BMX.UI.Airtime
{
    /// <summary>Look of the airtime / risk cue shown next to the rider while airborne.</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Airtime Cue Settings", fileName = "AirtimeCueSettings")]
    public sealed class AirtimeCueSettings : ScriptableObject
    {
        [SerializeField, Tooltip("TMP SetText format; {0} = remaining airtime (s).")]
        private string _format = "{0:1}s";
        [SerializeField, Tooltip("World offset from the rider's root (m) projected to the screen.")]
        private Vector3 _worldOffset = new Vector3(0f, 2.4f, 0f);
        [SerializeField, Tooltip("Screen offset (canvas units) added after projection, e.g. to sit beside the rider.")]
        private Vector2 _screenOffset = new Vector2(170f, 0f);
        [SerializeField] private Color _safeColor = new Color(0.35f, 1f, 0.45f);
        [SerializeField] private Color _riskColor = new Color(1f, 0.25f, 0.2f);

        public string Format => _format;
        public Vector3 WorldOffset => _worldOffset;
        public Vector2 ScreenOffset => _screenOffset;
        public Color SafeColor => _safeColor;
        public Color RiskColor => _riskColor;
    }
}
