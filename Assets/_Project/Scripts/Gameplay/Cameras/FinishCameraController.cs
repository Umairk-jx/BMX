using BMX.Gameplay.Bikes;
using Unity.Cinemachine;
using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>
    /// CM_Finish: orbits the player after the finish (the brain blends in from the ride camera).
    /// The orbit basis is the rider's heading at the finish, so track curves don't swing it. Idle until <see cref="Play"/>.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class FinishCameraController : MonoBehaviour
    {
        private const float MinHeadingSqr = 0.0001f;

        [SerializeField, Tooltip("Disabled until the finish; enabling it makes the brain blend to it.")]
        private CinemachineCamera _camera;
        [SerializeField, Tooltip("Reset on Stop so the restart cuts back to the ride camera instead of blending across the track.")]
        private CinemachineBrain _brain;
        [SerializeField] private FinishCameraProfile _profile;

        private Transform _cameraTransform;
        private Transform _target;
        private Vector3 _behind;
        private float _angle;

        private void Awake()
        {
            _cameraTransform = _camera.transform;
            _camera.enabled = false;
            enabled = false;
        }

        private void LateUpdate()
        {
            _angle += _profile.OrbitSpeed * Time.deltaTime;
            Place();
        }

        public void Play(Bike target)
        {
            _target = target.transform;
            Vector3 heading = Vector3.ProjectOnPlane(_target.forward, Vector3.up);
            _behind = heading.sqrMagnitude > MinHeadingSqr ? -heading.normalized : Vector3.back;
            _angle = _profile.StartAngle;
            _camera.Lens.FieldOfView = _profile.FieldOfView;

            Place();
            _camera.enabled = true;
            enabled = true;
        }

        public void Stop()
        {
            if (!enabled) return;

            enabled = false;
            _camera.enabled = false;
            _brain.ResetState();
        }

        private void Place()
        {
            Vector3 root = _target.position;
            Vector3 offset = Quaternion.AngleAxis(_angle, Vector3.up) * _behind * _profile.Radius;
            Vector3 position = root + offset + Vector3.up * _profile.Height;
            Vector3 focus = root + Vector3.up * _profile.LookAtHeight;
            _cameraTransform.SetPositionAndRotation(position, Quaternion.LookRotation(focus - position, Vector3.up));
        }
    }
}
