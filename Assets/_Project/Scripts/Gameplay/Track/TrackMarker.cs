namespace BMX.Gameplay.Track
{
    /// <summary>A ramp or boost pad as the AI sees it: track distance, sideways centre and half width (m).</summary>
    public readonly struct TrackMarker
    {
        public readonly float Distance;
        public readonly float Lateral;
        public readonly float HalfWidth;

        public TrackMarker(float distance, float lateral, float halfWidth)
        {
            Distance = distance;
            Lateral = lateral;
            HalfWidth = halfWidth;
        }

        /// <summary>True when a line at <paramref name="lateral"/> passes within <paramref name="reach"/> (m) of its edge.</summary>
        public bool InReach(float lateral, float reach) => System.Math.Abs(lateral - Lateral) <= HalfWidth + reach;
    }
}
