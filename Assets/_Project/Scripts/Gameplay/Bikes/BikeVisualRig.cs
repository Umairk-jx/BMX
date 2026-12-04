using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>D17: describes a swappable bike model for <see cref="BikeVisuals"/>. Put it on the root of a model prefab whose
    /// origin is on the ground, midway between the wheel contacts, facing +Z. Data only; no runtime state.</summary>
    public sealed class BikeVisualRig : MonoBehaviour
    {
        [SerializeField, Tooltip("Child rolled/pitched/yawed for lean, wobble, suspension pitch, crash and Flip. Holds the whole model.")]
        private Transform _leanPivot;
        [SerializeField, Tooltip("Front fork + handlebar, yawed by steer, counter-steer and Barspin. Optional.")]
        private Transform _steerPivot;
        [SerializeField, Tooltip("Sprung part only (lower fork + front wheel), child of the steer pivot, moved along the fork axis. Optional.")]
        private Transform _suspensionPivot;
        [SerializeField, Tooltip("Wheel spin pivots, rolled around local X by forward speed.")]
        private Transform[] _wheelSpinPivots = new Transform[0];
        [SerializeField, Tooltip("Renderers recoloured by BikeVisuals.SetTint (e.g. the rider) to tell racers apart.")]
        private Renderer[] _riderRenderers = new Renderer[0];
        [SerializeField, Min(0.05f), Tooltip("Wheel radius (m), used to match spin to speed.")]
        private float _wheelRadius = 0.35f;
        [SerializeField, Min(0.1f), Tooltip("Rear axle to front axle (m). The frame pitches around the rear contact at -wheelbase/2.")]
        private float _wheelbase = 0.97f;
        [SerializeField, Tooltip("Fork axis in the suspension pivot's parent space, pointing up the fork. ≈ 15° head angle.")]
        private Vector3 _forkAxis = new Vector3(0f, 0.96f, -0.27f);

        public Transform LeanPivot => _leanPivot;
        public Transform SteerPivot => _steerPivot;
        public Transform SuspensionPivot => _suspensionPivot;
        public Transform[] WheelSpinPivots => _wheelSpinPivots;
        public Renderer[] RiderRenderers => _riderRenderers;
        public float WheelRadius => _wheelRadius;
        public float Wheelbase => _wheelbase;
        public Vector3 ForkAxis => _forkAxis.sqrMagnitude > 0f ? _forkAxis.normalized : Vector3.up;
    }
}
