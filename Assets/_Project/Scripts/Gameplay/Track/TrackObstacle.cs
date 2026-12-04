namespace BMX.Gameplay.Track
{
    /// <summary>An obstacle as the AI sees it: track distance, sideways centre, half width (m) and severity.</summary>
    public readonly struct TrackObstacle
    {
        public readonly float Distance;
        public readonly float Lateral;
        public readonly float HalfWidth;
        public readonly ImpactSeverity Severity;

        public TrackObstacle(float distance, float lateral, float halfWidth, ImpactSeverity severity)
        {
            Distance = distance;
            Lateral = lateral;
            HalfWidth = halfWidth;
            Severity = severity;
        }

        /// <summary>True when a rider at <paramref name="lateral"/> (with <paramref name="clearance"/>) would touch it.</summary>
        public bool Blocks(float lateral, float clearance) =>
            System.Math.Abs(lateral - Lateral) < HalfWidth + clearance;
    }
}
