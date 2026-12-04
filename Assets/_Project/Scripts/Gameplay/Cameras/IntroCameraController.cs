using BMX.Gameplay.Bikes;
using Unity.Cinemachine;
using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>
    /// D12 CM_Intro: orbits 360° around the held player during the intro. <see cref="Stop"/> blends to CM_Ride using
    /// <see cref="IntroCameraProfile.BlendToRide"/>, restoring the brain's default blend on the next frame (after the brain picked it up).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class IntroCameraController : MonoBehaviour
    {
        private const float MinHeadingSqr = 0.0001f;

        [SerializeField, Tooltip("Disabled outside the intro; enabling it makes it the live camera.")]
        private CinemachineCamera _camera;
        [SerializeField] private CinemachineBrain _brain;
        [SerializeField] private IntroCameraProfile _profile;

        private Transform _cameraTransform;
        private Transform _target;
        private Vector3 _behind;
        private float _angle;
        private bool _orbiting;
        private bool _restoreBlend;
        private int _stopFrame;
        private CinemachineBlendDefinition _defaultBlend;

        private void Awake()
        {
            _cameraTransform = _camera.transform;
            _camera.enabled = false;
            enabled = false;
        }

        private void LateUpdate()
        {
            // Runs before the brain (order -50): keep the intro blend until the brain has used it in the stop frame.
            if (_restoreBlend && Time.frameCount > _stopFrame)
            {
                _brain.DefaultBlend = _defaultBlend;
                _restoreBlend = false;
            }

            if (_orbiting)
            {
                _angle = Mathf.Repeat(_angle + _profile.OrbitSpeed * Time.deltaTime, 360f);
                Place();
            }
            else if (!_restoreBlend)
            {
                enabled = false;
            }
        }

        public void Play(Bike target)
        {
            _target = target.transform;
            Vector3 heading = Vector3.ProjectOnPlane(_target.forward, Vector3.up);
            _behind = heading.sqrMagnitude > MinHeadingSqr ? -heading.normalized : Vector3.back;
            _angle = _profile.StartAngle;
            _camera.Lens.FieldOfView = _profile.FieldOfView;

            Place();
            _camera.PreviousStateIsValid = false;
            _camera.enabled = true;
            _orbiting = true;
            enabled = true;
        }

        public void Stop()
        {
            if (!_orbiting) return;

            _orbiting = false;
            if (!_restoreBlend) _defaultBlend = _brain.DefaultBlend;
            _brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, _profile.BlendToRide);
            _restoreBlend = true;
            _stopFrame = Time.frameCount;
            _camera.enabled = false;
        }

        private void Place()
        {
            Vector3 root = _target.position;
            Vector3 position = root + Quaternion.AngleAxis(_angle, Vector3.up) * _behind * _profile.Radius + Vector3.up * _profile.Height;
            Vector3 focus = root + _profile.LookAtOffset;
            _cameraTransform.SetPositionAndRotation(position, Quaternion.LookRotation(focus - position, Vector3.up));
        }
    }
}
