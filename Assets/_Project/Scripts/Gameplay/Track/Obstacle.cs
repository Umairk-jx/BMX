using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Solid hazard. Minor = wobble + speed loss (reduced by Body upgrade). Major = crash.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class Obstacle : MonoBehaviour, IBikeContact
    {
        [SerializeField] private ImpactSeverity _severity = ImpactSeverity.Minor;
        [SerializeField, Range(0f, 1f), Tooltip("Minor only: fraction of current speed lost on impact.")]
        private float _speedLoss = 0.4f;
        [SerializeField, Min(0f), Tooltip("Minor only: wobble duration (s).")]
        private float _wobbleDuration = 0.8f;

        public ImpactSeverity Severity => _severity;

        /// <summary>Half the sideways size (m): a BoxCollider's local X (the track's right when anchored), else the world bounds.
        /// Read once when the race builds its obstacle index.</summary>
        public float HalfWidth => TrackMarkerIndex.HalfWidthOf(this);

        public void OnBikeContact(Bike bike) => bike.HitObstacle(_severity, _speedLoss, _wobbleDuration);

        private void Reset() => EnsureTrigger();

        private void OnValidate() => EnsureTrigger();

        private void EnsureTrigger()
        {
            if (TryGetComponent(out Collider trigger)) trigger.isTrigger = true;
        }
    }
}
