namespace BMX.Gameplay.Bikes
{
    public readonly struct BikeStats
    {
        public readonly float CruiseSpeed;
        public readonly float Acceleration;
        public readonly float CoastDeceleration;
        public readonly float MaxLateralSpeed;
        public readonly float SteerResponse;
        public readonly float FullSteerSpeed;
        public readonly float BumpStability;
        public readonly float LandingTolerance;
        public readonly float NitroDuration;
        /// <summary>Tires upgrade 0..1: scales steering response and lateral grip (D16).</summary>
        public readonly float TireGrip;

        public BikeStats(
            float cruiseSpeed,
            float acceleration,
            float coastDeceleration,
            float maxLateralSpeed,
            float steerResponse,
            float fullSteerSpeed,
            float bumpStability,
            float landingTolerance,
            float nitroDuration,
            float tireGrip)
        {
            CruiseSpeed = cruiseSpeed;
            Acceleration = acceleration;
            CoastDeceleration = coastDeceleration;
            MaxLateralSpeed = maxLateralSpeed;
            SteerResponse = steerResponse;
            FullSteerSpeed = fullSteerSpeed;
            BumpStability = bumpStability;
            LandingTolerance = landingTolerance;
            NitroDuration = nitroDuration;
            TireGrip = tireGrip;
        }
    }
}
