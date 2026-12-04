using System;
using System.Collections.Generic;

namespace BMX.Gameplay.Stunts
{
    /// <summary>One stunt per jump (§4.4): accepts only the first request after <see cref="BeginJump"/>, tracks elapsed time, evaluates the landing.</summary>
    public sealed class StuntController
    {
        private readonly IReadOnlyList<IStunt> _stunts;
        private bool _canStart;

        public StuntController(IReadOnlyList<IStunt> stunts)
        {
            _stunts = stunts ?? throw new ArgumentNullException(nameof(stunts));
        }

        /// <summary>Stunt performed during the current jump, or null.</summary>
        public IStunt Current { get; private set; }
        /// <summary>Seconds since the current stunt started.</summary>
        public float Elapsed { get; private set; }
        public bool IsActive => Current != null;

        /// <summary>A stunt was accepted for the current jump.</summary>
        public event Action<IStunt> Started;
        /// <summary>Trick progress 0..1 (1 = trick done, recovering).</summary>
        public float Progress
        {
            get
            {
                if (Current == null) return 0f;
                if (Current.Duration <= 0f) return 1f;
                float progress = Elapsed / Current.Duration;
                return progress < 1f ? progress : 1f;
            }
        }

        /// <summary>Takeoff: clears any previous stunt and allows one request.</summary>
        public void BeginJump()
        {
            Current = null;
            Elapsed = 0f;
            _canStart = true;
        }

        public bool TryStart(StuntId id)
        {
            if (!_canStart || id == StuntId.None) return false;

            IStunt stunt = Find(id);
            if (stunt == null) return false;

            Current = stunt;
            Elapsed = 0f;
            _canStart = false;
            Started?.Invoke(stunt);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (Current != null) Elapsed += deltaTime;
        }

        /// <summary>Touchdown: evaluates the landing and resets. <paramref name="stunt"/> is the stunt performed, or null.</summary>
        public LandingResult Land(float recoveryTolerance, out IStunt stunt)
        {
            stunt = Current;
            LandingResult result = LandingEvaluator.Evaluate(Current, Elapsed, recoveryTolerance);
            Reset();
            return result;
        }

        /// <summary>Drops any stunt and blocks requests until the next <see cref="BeginJump"/>.</summary>
        public void Reset()
        {
            Current = null;
            Elapsed = 0f;
            _canStart = false;
        }

        private IStunt Find(StuntId id)
        {
            for (int i = 0; i < _stunts.Count; i++)
            {
                IStunt stunt = _stunts[i];
                if (stunt != null && stunt.Id == id) return stunt;
            }

            return null;
        }
    }
}
