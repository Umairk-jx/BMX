using BMX.Gameplay.Cameras;
using UnityEngine;

namespace BMX.Gameplay.Stunts
{
    /// <summary>Data for one stunt (Barspin, Flip). Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BMX/Stunts/Stunt Definition", fileName = "StuntDefinition")]
    public sealed class StuntDefinition : ScriptableObject, IStunt
    {
        [SerializeField] private StuntId _id = StuntId.Barspin;
        [SerializeField, Min(0.05f), Tooltip("Trick time (s). Landing before it ends = Failed.")]
        private float _duration = 0.6f;
        [SerializeField, Min(0f), Tooltip("Recovery after the trick (s). Landing inside it = Rough.")]
        private float _recovery = 0.25f;
        [SerializeField, Min(0)] private int _score = 100;
        [SerializeField, Min(0), Tooltip("Run coins for a Clean landing.")]
        private int _coins = 5;
        [SerializeField, Tooltip("Animator trigger for the trick (code-driven visuals until Animator stunts land).")]
        private string _animTrigger = "Barspin";

        [Header("Camera (D14)")]
        [SerializeField, Tooltip("None = stay on CM_Ride, Impulse = shake on start + landing, StuntCamera = switch to CM_Stunt.")]
        private StuntCameraMode _cameraMode = StuntCameraMode.None;
        [SerializeField, Tooltip("Optional override of the CameraProfile stunt defaults. Empty = use CameraProfile.")]
        private StuntCameraSettings _cameraSettings;

        [Header("Slow motion (D21)")]
        [SerializeField, Tooltip("Optional. Empty = no slow motion for this stunt.")]
        private SlowMotionProfile _slowMotion;

        public StuntId Id => _id;
        /// <summary>Null = no slow motion.</summary>
        public SlowMotionProfile SlowMotion => _slowMotion;
        public StuntCameraMode CameraMode => _cameraMode;
        /// <summary>Null when the CameraProfile defaults apply.</summary>
        public StuntCameraSettings CameraSettings => _cameraSettings;
        public float Duration => _duration;
        public float Recovery => _recovery;
        public int Score => _score;
        public int Coins => _coins;
        public string AnimTrigger => _animTrigger;
    }
}
