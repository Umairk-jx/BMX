using System;
using BMX.Core.Pooling;
using BMX.Gameplay.Pickups;
using UnityEngine;

namespace BMX.UI.Hud
{
    /// <summary>
    /// Flies pooled coin icons (plain RectTransforms, no per-icon scripts) from a world point to the HUD coin counter.
    /// One Update drives every flight; it idles when nothing is flying. Zero GC after Awake.
    /// </summary>
    public sealed class CoinFlyer : MonoBehaviour, ICoinFlyer
    {
        private struct Flight
        {
            public RectTransform Icon;
            public Vector2 From;
            public float Elapsed;
            public int Amount;
        }

        [SerializeField] private PickupFeedbackSettings _settings;
        [SerializeField, Tooltip("Coin icon prefab (UI Image). Anchors and pivot centred.")]
        private RectTransform _iconPrefab;
        [SerializeField, Tooltip("Full-screen rect the icons fly in (pivot centred).")]
        private RectTransform _layer;
        [SerializeField, Tooltip("HUD coin counter the icons fly to (its pivot).")]
        private RectTransform _target;
        [SerializeField, Tooltip("Camera that renders the world (projects pickup positions to the screen).")]
        private Camera _worldCamera;

        private ComponentPool<RectTransform> _pool;
        private Flight[] _flights;
        private int _count;

        public event Action<int> Arrived;

        private void Awake()
        {
            int size = _settings.IconPoolSize;
            _pool = new ComponentPool<RectTransform>(_iconPrefab, _layer, size, size);
            _pool.Prewarm(size);
            _flights = new Flight[size];
        }

        private void OnDestroy() => _pool?.Dispose();

        public void Launch(Vector3 worldPosition, int amount)
        {
            if (_count == _flights.Length || !TryProject(worldPosition, out Vector2 from))
            {
                Arrived?.Invoke(amount);
                return;
            }

            RectTransform icon = _pool.Get(Vector3.zero, Quaternion.identity);
            icon.anchoredPosition = from;
            icon.localScale = Vector3.one * _settings.IconStartScale;
            _flights[_count++] = new Flight { Icon = icon, From = from, Amount = amount };
        }

        public void CancelAll()
        {
            for (int i = 0; i < _count; i++)
            {
                _pool.Release(_flights[i].Icon);
                _flights[i] = default;
            }

            _count = 0;
        }

        private void Update()
        {
            if (_count == 0) return;

            float deltaTime = Time.unscaledDeltaTime;
            float duration = _settings.FlyDuration;
            Vector2 to = _layer.InverseTransformPoint(_target.position);

            for (int i = _count - 1; i >= 0; i--)
            {
                ref Flight flight = ref _flights[i];
                flight.Elapsed += deltaTime;
                float t = Mathf.Clamp01(flight.Elapsed / duration);
                if (t >= 1f)
                {
                    Land(i);
                    continue;
                }

                float eased = _settings.FlyCurve.Evaluate(t);
                Vector2 position = Vector2.LerpUnclamped(flight.From, to, eased);
                position.x += _settings.FlyArc * 4f * t * (1f - t);
                flight.Icon.anchoredPosition = position;
                flight.Icon.localScale = Vector3.one * Mathf.Lerp(_settings.IconStartScale, _settings.IconEndScale, eased);
            }
        }

        private void Land(int index)
        {
            int amount = _flights[index].Amount;
            _pool.Release(_flights[index].Icon);
            _flights[index] = _flights[--_count];
            _flights[_count] = default;
            Arrived?.Invoke(amount);
        }

        private bool TryProject(Vector3 worldPosition, out Vector2 local)
        {
            Vector3 screen = _worldCamera.WorldToScreenPoint(worldPosition);
            if (screen.z <= 0f)
            {
                local = default;
                return false;
            }

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(_layer, screen, null, out local);
        }
    }
}
