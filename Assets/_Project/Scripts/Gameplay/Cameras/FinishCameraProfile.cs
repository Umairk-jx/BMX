using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>Orbit around the player after the finish line (CM_Finish).</summary>
    [CreateAssetMenu(menuName = "BMX/Cameras/Finish Camera Profile", fileName = "FinishCameraProfile")]
    public sealed class FinishCameraProfile : ScriptableObject
    {
        [SerializeField, Min(0.5f), Tooltip("Horizontal distance from the rider (m).")]
        private float _radius = 6f;
        [SerializeField, Tooltip("Camera height above the rider's root (m).")]
        private float _height = 2.2f;
        [SerializeField, Tooltip("Look-at point height above the rider's root (m).")]
        private float _lookAtHeight = 1f;
        [SerializeField, Tooltip("Orbit speed (deg/s). Negative = clockwise.")]
        private float _orbitSpeed = 20f;
        [SerializeField, Tooltip("Start angle around the rider (deg). 0 = behind, 180 = in front.")]
        private float _startAngle = 140f;
        [SerializeField, Range(10f, 100f)] private float _fieldOfView = 50f;

        public float Radius => _radius;
        public float Height => _height;
        public float LookAtHeight => _lookAtHeight;
        public float OrbitSpeed => _orbitSpeed;
        public float StartAngle => _startAngle;
        public float FieldOfView => _fieldOfView;
    }
}
