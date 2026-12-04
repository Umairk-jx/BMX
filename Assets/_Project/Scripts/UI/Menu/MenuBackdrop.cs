using UnityEngine;

namespace BMX.UI.Menu
{
    /// <summary>
    /// D27 live 3D background of the Main Screen: spawns the menu bike model (visual only, e.g. BikeModel_Greybox with the greybox
    /// rider) once at <see cref="_anchor"/> and gives it a slow idle bob and turntable spin. Rendered by its own scene camera
    /// (no Cinemachine) under the overlay UI.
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

        private Transform _model;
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
        }

        private void Update()
        {
            float phase = Time.unscaledTime * (2f * Mathf.PI / _bobPeriod);
            _model.localPosition = _basePosition + new Vector3(0f, Mathf.Sin(phase) * _bobHeight, 0f);
            if (_spinSpeed != 0f) _model.Rotate(0f, _spinSpeed * Time.unscaledDeltaTime, 0f, Space.World);
        }
    }
}
