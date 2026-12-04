using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>D12 CM_Intro: 360° orbit around the player on the grid, then a blend to CM_Ride on RaceStarted.</summary>
    [CreateAssetMenu(menuName = "BMX/Cameras/Intro Camera Profile", fileName = "IntroCameraProfile")]
    public sealed class IntroCameraProfile : ScriptableObject
    {
        [SerializeField, Min(0.5f), Tooltip("Horizontal distance from the rider (m).")]
        private float _radius = 4.5f;
        [SerializeField, Tooltip("Camera height above the rider's root (m).")]
        private float _height = 1.6f;
        [SerializeField, Tooltip("Look-at point above the rider's root (m).")]
        private Vector3 _lookAtOffset = new Vector3(0f, 0.9f, 0f);
        [SerializeField, Tooltip("Orbit speed (deg/s). Negative = clockwise.")]
        private float _orbitSpeed = 30f;
        [SerializeField, Tooltip("Start angle around the rider (deg). 0 = behind, 180 = in front.")]
        private float _startAngle = 180f;
        [SerializeField, Range(10f, 100f)] private float _fieldOfView = 45f;
        [SerializeField, Min(0f), Tooltip("Blend time from CM_Intro to CM_Ride on RaceStarted (s).")]
        private float _blendToRide = 1f;

        public float Radius => _radius;
        public float Height => _height;
        public Vector3 LookAtOffset => _lookAtOffset;
        public float OrbitSpeed => _orbitSpeed;
        public float StartAngle => _startAngle;
        public float FieldOfView => _fieldOfView;
        public float BlendToRide => _blendToRide;
    }
}
