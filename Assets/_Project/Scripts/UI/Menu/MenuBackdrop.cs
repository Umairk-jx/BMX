using BMX.Gameplay.Bikes;
using BMX.Meta.Upgrades;
using UnityEngine;

namespace BMX.UI.Menu
{
    /// <summary>
    /// D27 live 3D background of the Main Screen: spawns the menu bike model (visual only, e.g. BikeModel_Greybox with the greybox
    /// rider) once at <see cref="_anchor"/> and gives it a slow idle bob and turntable spin. Rendered by its own scene camera
    /// (no Cinemachine) under the overlay UI. G6: <see cref="TryGetPartPoint"/> gives the world point of an upgrade branch's part
    /// (Tires = front wheel, Body = frame, Nitro = rear) for the Upgrades preview highlight.
    /// </summary>
    public sealed class MenuBackdrop : MonoBehaviour
    {
        [SerializeField, Tooltip("Visual-only bike + rider model (no Bike / Rigidbody).")]
        private GameObject _bikeModel;
        [SerializeField, Tooltip("Spawn point. Empty = this transform.")]
        private Transform _anchor;
        [SerializeField, Tooltip("Turntable speed (degrees per second, 0 = still).")]
        private float _spinSpeed = 12f;
        [SerializeField, Min(0f), Tooltip("Idle bob height (m).")]
        private float _bobHeight = 0.03f;
        [SerializeField, Min(0.01f), Tooltip("Idle bob cycle (s).")]
        private float _bobPeriod = 2.5f;
        [Header("Upgrade part points (G6, model space, m)")]
        [SerializeField, Tooltip("Frame centre (Body).")]
        private Vector3 _bodyPoint = new Vector3(0f, 0.6f, 0f);
        [SerializeField, Tooltip("Rear of the bike (Nitro).")]
        private Vector3 _nitroPoint = new Vector3(0f, 0.55f, -0.45f);
        [SerializeField, Tooltip("Front wheel when the model has no BikeVisualRig wheel pivots (Tires).")]
        private Vector3 _tiresPoint = new Vector3(0f, 0.35f, 0.48f);

        private Transform _model;
        private Transform _frontWheel;
        private Vector3 _basePosition;

        private void Awake()
        {
            if (_bikeModel == null)
            {
                Debug.LogWarning($"{nameof(MenuBackdrop)}: no bike model assigned; the Main Screen background stays empty.", this);
                enabled = false;
                return;
            }

            Transform anchor = _anchor != null ? _anchor : transform;
            _model = Instantiate(_bikeModel, anchor.position, anchor.rotation, anchor).transform;
            _basePosition = _model.localPosition;
            _frontWheel = FindFrontWheel(_model.GetComponentInChildren<BikeVisualRig>());
        }

        private void Update()
        {
            float phase = Time.unscaledTime * (2f * Mathf.PI / _bobPeriod);
            _model.localPosition = _basePosition + new Vector3(0f, Mathf.Sin(phase) * _bobHeight, 0f);
            if (_spinSpeed != 0f) _model.Rotate(0f, _spinSpeed * Time.unscaledDeltaTime, 0f, Space.World);
        }

        /// <summary>World point of <paramref name="branch"/>'s part on the spawned model; false when no model was spawned.</summary>
        public bool TryGetPartPoint(UpgradeBranch branch, out Vector3 point)
        {
            point = default;
            if (_model == null) return false;

            switch (branch)
            {
                case UpgradeBranch.Tires:
                    point = _frontWheel != null ? _frontWheel.position : _model.TransformPoint(_tiresPoint);
                    return true;
                case UpgradeBranch.Body:
                    point = _model.TransformPoint(_bodyPoint);
                    return true;
                case UpgradeBranch.Nitro:
                    point = _model.TransformPoint(_nitroPoint);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>The wheel pivot furthest forward (+Z) in model space; null without a rig or wheels.</summary>
        private Transform FindFrontWheel(BikeVisualRig rig)
        {
            if (rig == null || rig.WheelSpinPivots == null) return null;

            Transform front = null;
            float bestZ = float.MinValue;
            Transform[] wheels = rig.WheelSpinPivots;
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] == null) continue;

                float z = _model.InverseTransformPoint(wheels[i].position).z;
                if (z <= bestZ) continue;

                bestZ = z;
                front = wheels[i];
            }

            return front;
        }
    }
}
