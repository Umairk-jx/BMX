namespace BMX.Gameplay.Bikes
{
    /// <summary>D26: what a fully upgraded branch (upgrade fraction 1) adds on top of a bike's base stats (per BikeDefinition).</summary>
    public readonly struct BikeUpgradeGains
    {
        /// <summary>Tires: m/s added to cruise speed.</summary>
        public readonly float CruiseSpeed;
        /// <summary>Body: seconds added to landing tolerance.</summary>
        public readonly float LandingTolerance;
        /// <summary>Nitro: seconds added to boost duration.</summary>
        public readonly float NitroDuration;

        public BikeUpgradeGains(float cruiseSpeed, float landingTolerance, float nitroDuration)
        {
            CruiseSpeed = cruiseSpeed;
            LandingTolerance = landingTolerance;
            NitroDuration = nitroDuration;
        }
    }
}
