namespace BMX.Gameplay.Bikes
{
    /// <summary>Front suspension values with the Body upgrade already applied (see <see cref="BikeHandlingSettings"/>).
    /// Compression is normalised: 0 = fully extended, 1 = bottomed out. Impulses are in compression/s.</summary>
    public readonly struct SuspensionTuning
    {
        public readonly float Stiffness;
        public readonly float Damping;
        public readonly float RestCompression;
        public readonly float AirCompression;
        public readonly float Travel;
        public readonly float CleanLandingImpulse;
        public readonly float RoughLandingImpulse;
        public readonly float FailedLandingImpulse;
        public readonly float BumpImpulse;
        public readonly float ObstacleImpulse;
        public readonly float RippleStrength;
        public readonly float RippleWavelength;
        public readonly float RippleFullSpeed;
        public readonly float AccelLiftGain;
        public readonly float DecelDipThreshold;
        public readonly float DecelDipGain;
        public readonly float AccelFilterRate;
        public readonly float GroundBlendRate;

        public SuspensionTuning(
            float stiffness,
            float damping,
            float restCompression,
            float airCompression,
            float travel,
            float cleanLandingImpulse,
            float roughLandingImpulse,
            float failedLandingImpulse,
            float bumpImpulse,
            float obstacleImpulse,
            float rippleStrength,
            float rippleWavelength,
            float rippleFullSpeed,
            float accelLiftGain,
            float decelDipThreshold,
            float decelDipGain,
            float accelFilterRate,
            float groundBlendRate)
        {
            Stiffness = stiffness;
            Damping = damping;
            RestCompression = restCompression;
            AirCompression = airCompression;
            Travel = travel;
            CleanLandingImpulse = cleanLandingImpulse;
            RoughLandingImpulse = roughLandingImpulse;
            FailedLandingImpulse = failedLandingImpulse;
            BumpImpulse = bumpImpulse;
            ObstacleImpulse = obstacleImpulse;
            RippleStrength = rippleStrength;
            RippleWavelength = rippleWavelength;
            RippleFullSpeed = rippleFullSpeed;
            AccelLiftGain = accelLiftGain;
            DecelDipThreshold = decelDipThreshold;
            DecelDipGain = decelDipGain;
            AccelFilterRate = accelFilterRate;
            GroundBlendRate = groundBlendRate;
        }
    }
}
