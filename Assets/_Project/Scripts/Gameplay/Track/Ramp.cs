using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Marked ramp. Place the pivot at the foot of the ramp face, forward along the track.
    /// The trigger collider should sit across the foot so bikes enter it as they reach the face.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class Ramp : MonoBehaviour, IBikeContact
    {
        private const int GizmoSamples = 24;

        [SerializeField, Min(0f), Tooltip("Length (m) of the ramp face, foot to lip. Match the mesh.")]
        private float _faceLength = 4f;
        [SerializeField, Min(0f), Tooltip("Height (m) of the lip above the track. Match the mesh.")]
        private float _lipHeight = 1.2f;
        [SerializeField, Tooltip("Only stunt-enabled ramps accept stunt input in the air.")]
        private bool _stuntEnabled = true;
        [SerializeField] private RampFlightPath _flight = new RampFlightPath();

        public RampJump Plan(float approachSpeed) => _flight.Plan(approachSpeed, _faceLength, _lipHeight, _stuntEnabled);

        public void OnBikeContact(Bike bike) => bike.TryLaunch(Plan(bike.Speed));

        private void Reset() => EnsureTrigger();

        private void OnValidate() => EnsureTrigger();

        private void EnsureTrigger()
        {
            if (TryGetComponent(out BoxCollider box)) box.isTrigger = true;
        }

        private void OnDrawGizmosSelected()
        {
            DrawJump(Plan(0f), Color.yellow);
            DrawJump(Plan(float.MaxValue), Color.red);
        }

        private void DrawJump(RampJump jump, Color color)
        {
            Gizmos.color = color;
            Vector3 previous = transform.position;
            for (int i = 1; i <= GizmoSamples; i++)
            {
                float distance = jump.TotalLength * i / GizmoSamples;
                Vector3 point = transform.position + transform.forward * distance + transform.up * jump.HeightAt(distance);
                Gizmos.DrawLine(previous, point);
                previous = point;
            }
        }
    }
}
