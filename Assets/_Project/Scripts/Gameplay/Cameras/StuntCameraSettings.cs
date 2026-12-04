using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>Per-stunt override of the CameraProfile stunt-camera defaults (D14). Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BMX/Camera/Stunt Camera Settings", fileName = "StuntCameraSettings")]
    public sealed class StuntCameraSettings : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Switch to CM_Stunt only when the jump apex is at least this high above the track (m).")]
        private float _heightThreshold = 2.5f;
        [SerializeField, Min(0f), Tooltip("Blend time (s) into CM_Stunt.")]
        private float _blendIn = 0.3f;
        [SerializeField, Min(0f), Tooltip("Return to CM_Ride this many seconds before touchdown.")]
        private float _returnLeadTime = 0.35f;
        [SerializeField, Tooltip("CM_Stunt offset from the rider in rider-local space (m).")]
        private Vector3 _followOffset = new Vector3(4.5f, 1.5f, 1.5f);
        [SerializeField, Range(30f, 90f)] private float _fov = 60f;
        [SerializeField, Min(0f), Tooltip("Impulse force for StuntCameraMode.Impulse (start + landing).")]
        private float _impulseStrength = 0.5f;

        public float HeightThreshold => _heightThreshold;
        public float BlendIn => _blendIn;
        public float ReturnLeadTime => _returnLeadTime;
        public Vector3 FollowOffset => _followOffset;
        public float Fov => _fov;
        public float ImpulseStrength => _impulseStrength;
    }
}
