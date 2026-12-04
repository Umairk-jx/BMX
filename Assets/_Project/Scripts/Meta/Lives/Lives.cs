using System;
using BMX.Core.Save;
using BMX.Core.Timing;

namespace BMX.Meta.Lives
{
    /// <summary>
    /// D25: lives stored in <see cref="SaveData.Lives"/> with the refill period start in <see cref="SaveData.LastRefillUtc"/>
    /// (UTC ticks from <see cref="ITimeSource.UtcNow"/>), so lives earned while the app was closed arrive on the next load.
    /// No per-frame work: GameRoot calls <see cref="Tick"/> about once per second. Every change is saved at once.
    /// A clock set backwards restarts the current period instead of refilling.
    /// </summary>
    public sealed class Lives : ILives
    {
        private readonly SaveData _data;
        private readonly ISaveService _save;
        private readonly ITimeSource _time;
        private readonly long _refillTicks;

        public Lives(int max, float refillSeconds, SaveData data, ISaveService save, ITimeSource time)
        {
            if (max < 1) throw new ArgumentOutOfRangeException(nameof(max), max, "At least one life.");
            if (refillSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(refillSeconds), refillSeconds, "Refill time must be positive.");

            Max = max;
            _refillTicks = Math.Max(1L, (long)(refillSeconds * TimeSpan.TicksPerSecond));
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _time = time ?? throw new ArgumentNullException(nameof(time));
            Refresh();
        }

        public int Max { get; }
        public int Current => _data.Lives < 0 ? Max : Math.Min(_data.Lives, Max);
        public bool IsFull => Current >= Max;

        public float SecondsToNextLife
        {
            get
            {
                if (IsFull) return 0f;

                long left = _data.LastRefillUtc + _refillTicks - _time.UtcNow.Ticks;
                return left > 0 ? (float)((double)left / TimeSpan.TicksPerSecond) : 0f;
            }
        }

        public event Action Changed;

        public bool Consume()
        {
            Refresh();
            int current = Current;
            if (current <= 0) return false;

            if (current >= Max) _data.LastRefillUtc = _time.UtcNow.Ticks;
            _data.Lives = current - 1;
            Commit();
            return true;
        }

        /// <summary>Applies refills that are due; while refilling, raises <see cref="Changed"/> so the timer label updates.</summary>
        public void Tick()
        {
            if (!Refresh() && !IsFull) Changed?.Invoke();
        }

        /// <summary>True when something changed (already saved and raised).</summary>
        private bool Refresh()
        {
            int stored = _data.Lives;
            if (stored < 0 || stored == Max) return false;
            if (stored > Max)
            {
                _data.Lives = Max;
                Commit();
                return true;
            }

            long now = _time.UtcNow.Ticks;
            long elapsed = now - _data.LastRefillUtc;
            if (elapsed < 0)
            {
                _data.LastRefillUtc = now;
                Commit();
                return true;
            }

            long gained = elapsed / _refillTicks;
            if (gained == 0) return false;

            int lives = (int)Math.Min(Max, stored + gained);
            _data.Lives = lives;
            _data.LastRefillUtc = lives >= Max ? now : _data.LastRefillUtc + gained * _refillTicks;
            Commit();
            return true;
        }

        private void Commit()
        {
            _save.Save(_data);
            Changed?.Invoke();
        }
    }
}
