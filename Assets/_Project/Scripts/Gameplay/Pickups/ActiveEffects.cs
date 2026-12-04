using System;

namespace BMX.Gameplay.Pickups
{
    /// <summary>
    /// Timed effects on a bike (§4.6): one slot per <see cref="ActiveEffectId"/> with remaining time, duration and a value
    /// (e.g. ×2). Picking the same effect again refreshes it. Fixed arrays: no allocations after construction.
    /// </summary>
    public sealed class ActiveEffects
    {
        public const int Count = 2;

        private readonly float[] _remaining = new float[Count];
        private readonly float[] _duration = new float[Count];
        private readonly float[] _value = new float[Count];

        public event Action<ActiveEffectId> Started;
        public event Action<ActiveEffectId> Ended;

        public bool IsActive(ActiveEffectId id) => _remaining[(int)id] > 0f;
        public float Remaining(ActiveEffectId id) => _remaining[(int)id];
        public float Duration(ActiveEffectId id) => _duration[(int)id];
        public float Value(ActiveEffectId id) => _value[(int)id];

        /// <summary>Remaining / duration, 0..1 (0 when inactive).</summary>
        public float Normalized(ActiveEffectId id)
        {
            int index = (int)id;
            return _duration[index] > 0f ? _remaining[index] / _duration[index] : 0f;
        }

        /// <summary>Starts or refreshes an effect. Ignored when <paramref name="duration"/> ≤ 0.</summary>
        public void Activate(ActiveEffectId id, float duration, float value = 1f)
        {
            if (duration <= 0f) return;

            int index = (int)id;
            bool wasActive = _remaining[index] > 0f;
            _remaining[index] = duration;
            _duration[index] = duration;
            _value[index] = value;
            if (!wasActive) Started?.Invoke(id);
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_remaining[i] <= 0f) continue;

                _remaining[i] -= deltaTime;
                if (_remaining[i] <= 0f) Expire(i);
            }
        }

        /// <summary>Ends every active effect (respawn / restart).</summary>
        public void Clear()
        {
            for (int i = 0; i < Count; i++)
                if (_remaining[i] > 0f) Expire(i);
        }

        private void Expire(int index)
        {
            _remaining[index] = 0f;
            _duration[index] = 0f;
            _value[index] = 0f;
            Ended?.Invoke((ActiveEffectId)index);
        }
    }
}
