namespace BMX.Gameplay.Cameras
{
    /// <summary>
    /// Per-jump camera decision (D14). Takeoff uses the plain-jump mode; a stunt replaces mode, threshold and return lead.
    /// <see cref="StuntCameraMode.StuntCamera"/>: active while the apex reaches the threshold, before landing − return lead,
    /// and the view is clear; once it returns it stays on CM_Ride for the rest of the jump. The view is probed only when eligible.
    /// </summary>
    public sealed class StuntCameraDirector
    {
        private readonly StuntCameraMode _plainJumpMode;
        private readonly float _defaultThreshold;
        private readonly float _defaultReturnLead;

        private float _apex;
        private float _threshold;
        private float _returnLead;
        private bool _returned;

        public StuntCameraDirector(StuntCameraMode plainJumpMode, float defaultThreshold, float defaultReturnLead)
        {
            _plainJumpMode = plainJumpMode;
            _defaultThreshold = defaultThreshold;
            _defaultReturnLead = defaultReturnLead;
        }

        public bool InJump { get; private set; }
        public bool HasStunt { get; private set; }
        public StuntCameraMode Mode { get; private set; }
        public bool IsStuntCameraActive { get; private set; }

        /// <summary>Takeoff with the plain-jump mode. Returns true when an impulse should fire.</summary>
        public bool BeginJump(float apexHeight)
        {
            InJump = true;
            HasStunt = false;
            _apex = apexHeight;
            _threshold = _defaultThreshold;
            _returnLead = _defaultReturnLead;
            _returned = false;
            Mode = _plainJumpMode;
            return Mode == StuntCameraMode.Impulse;
        }

        /// <summary>A stunt started on this jump: its mode, threshold and return lead apply. Returns true when an impulse should fire.</summary>
        public bool StartStunt(StuntCameraMode mode, float threshold, float returnLead)
        {
            if (!InJump) return false;

            HasStunt = true;
            Mode = mode;
            _threshold = threshold;
            _returnLead = returnLead;
            return mode == StuntCameraMode.Impulse;
        }

        /// <summary>Per frame while airborne. Returns whether CM_Stunt should be live.</summary>
        public bool Tick(float remainingAirtime, IStuntViewProbe probe)
        {
            bool wanted = InJump && Mode == StuntCameraMode.StuntCamera
                && StuntCameraRule.IsEligible(_apex, _threshold, remainingAirtime, _returnLead, _returned)
                && !probe.IsViewBlocked();
            if (IsStuntCameraActive && !wanted) _returned = true;
            IsStuntCameraActive = wanted;
            return wanted;
        }

        /// <summary>Touchdown: ends the jump. Returns true when a landing impulse should fire.</summary>
        public bool Land()
        {
            bool impulse = InJump && Mode == StuntCameraMode.Impulse;
            Reset();
            return impulse;
        }

        /// <summary>Drops the jump without feedback (respawn / restart).</summary>
        public void Reset()
        {
            InJump = false;
            HasStunt = false;
            IsStuntCameraActive = false;
            _returned = false;
            Mode = StuntCameraMode.None;
        }
    }
}
