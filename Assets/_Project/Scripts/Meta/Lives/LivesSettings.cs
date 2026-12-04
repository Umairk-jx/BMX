using UnityEngine;

namespace BMX.Meta.Lives
{
    /// <summary>D25: lives tuning. Data only.</summary>
    [CreateAssetMenu(menuName = "BMX/Meta/Lives Settings", fileName = "LivesSettings")]
    public sealed class LivesSettings : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Lives when full.")]
        private int _max = 3;
        [SerializeField, Min(1f), Tooltip("Seconds to refill one life (900 = 15 min).")]
        private float _refillSeconds = 900f;

        public int Max => _max;
        public float RefillSeconds => _refillSeconds;
    }
}
