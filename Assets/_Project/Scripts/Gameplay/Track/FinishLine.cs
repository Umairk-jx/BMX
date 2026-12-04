using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Finish marker: a racer finishes when its track distance reaches <see cref="Distance"/>.</summary>
    public sealed class FinishLine : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Distance along the track (m). Leave room after it to coast out.")]
        private float _distance = 390f;

        public float Distance => _distance;
    }
}
