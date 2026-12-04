using BMX.Core.Pooling;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Results
{
    /// <summary>
    /// G3: pooled UI confetti. <see cref="Play"/> takes pieces from a prewarmed pool, throws them up from the layer's centre with gravity
    /// and spin on unscaled time (D10, no tween library), then returns them. Enabled only while a burst plays; zero GC per frame.
    /// </summary>
    public sealed class ConfettiBurst : MonoBehaviour
    {
        [SerializeField, Tooltip("Inactive template piece (an Image) under the layer.")]
        private RectTransform _piecePrefab;
        [SerializeField, Tooltip("Full-screen rect the pieces fly in.")]
        private RectTransform _layer;
        [SerializeField, Min(1)] private int _count = 40;
        [SerializeField, Min(0.1f)] private float _duration = 1.8f;
        [SerializeField] private Vector2 _speedRange = new Vector2(900f, 1700f);
        [SerializeField, Range(0f, 90f), Tooltip("Half-angle of the launch cone around straight up (degrees).")]
        private float _spread = 55f;
        [SerializeField] private float _gravity = -2600f;
        [SerializeField, Tooltip("Max spin (degrees / s).")]
        private float _spin = 720f;
        [SerializeField] private Color[] _colors = { Color.white };

        private ComponentPool<RectTransform> _pool;
        private RectTransform[] _pieces;
        private Vector2[] _velocities;
        private float[] _spins;
        private int _active;
        private float _elapsed;

        private void Awake()
        {
            _pool = new ComponentPool<RectTransform>(_piecePrefab, _layer, _count, _count);
            _pool.Prewarm(_count);
            _pieces = new RectTransform[_count];
            _velocities = new Vector2[_count];
            _spins = new float[_count];
            enabled = false;
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            _elapsed += deltaTime;
            if (_elapsed >= _duration)
            {
                Stop();
                return;
            }

            for (int i = 0; i < _active; i++)
            {
                Vector2 velocity = _velocities[i];
                velocity.y += _gravity * deltaTime;
                _velocities[i] = velocity;

                RectTransform piece = _pieces[i];
                piece.anchoredPosition += velocity * deltaTime;
                piece.Rotate(0f, 0f, _spins[i] * deltaTime);
            }
        }

        private void OnDisable() => ReleaseAll();

        private void OnDestroy() => _pool?.Dispose();

        public void Play()
        {
            ReleaseAll();
            Vector3 origin = _layer.position;
            for (int i = 0; i < _count; i++)
            {
                RectTransform piece = _pool.Get(origin, Quaternion.identity);
                piece.anchoredPosition = Vector2.zero;
                if (_colors.Length > 0 && piece.TryGetComponent(out Graphic graphic)) graphic.color = _colors[Random.Range(0, _colors.Length)];

                float angle = Random.Range(-_spread, _spread) * Mathf.Deg2Rad;
                float speed = Random.Range(_speedRange.x, _speedRange.y);
                _velocities[i] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * speed;
                _spins[i] = Random.Range(-_spin, _spin);
                _pieces[i] = piece;
            }

            _active = _count;
            _elapsed = 0f;
            enabled = true;
        }

        public void Stop()
        {
            ReleaseAll();
            enabled = false;
        }

        private void ReleaseAll()
        {
            for (int i = 0; i < _active; i++)
            {
                _pool.Release(_pieces[i]);
                _pieces[i] = null;
            }

            _active = 0;
        }
    }
}
