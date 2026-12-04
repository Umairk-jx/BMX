using UnityEngine;

namespace BMX.UI.Splash
{
    /// <summary>D27 Splash (Boot): art, logo and the minimum time on screen. Data only.</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Splash Settings", fileName = "SplashSettings")]
    public sealed class SplashSettings : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Seconds the splash stays at least (unscaled), even when services are ready sooner.")]
        private float _minSeconds = 2f;
        [SerializeField, Tooltip("Full-screen art.")]
        private Sprite _art;
        [SerializeField, Tooltip("Game logo over the art.")]
        private Sprite _logo;

        public float MinSeconds => _minSeconds;
        public Sprite Art => _art;
        public Sprite Logo => _logo;
    }
}
