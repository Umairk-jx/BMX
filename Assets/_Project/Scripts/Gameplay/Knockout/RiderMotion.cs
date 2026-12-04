namespace BMX.Gameplay.Knockout
{
    /// <summary>Snapshot of a rider for contact resolution.</summary>
    public readonly struct RiderMotion
    {
        public RiderMotion(float lateral, float lateralVelocity, float speed)
        {
            Lateral = lateral;
            LateralVelocity = lateralVelocity;
            Speed = speed;
        }

        public float Lateral { get; }
        public float LateralVelocity { get; }
        public float Speed { get; }
    }
}
