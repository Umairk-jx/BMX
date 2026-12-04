namespace BMX.Gameplay.Track
{
    /// <summary>One validation warning over a track span [Start, End] (m). Value = the worst measurement in the span.</summary>
    public readonly struct TrackIssue
    {
        public TrackIssue(TrackIssueKind kind, float start, float end, float value)
        {
            Kind = kind;
            Start = start;
            End = end;
            Value = value;
        }

        public TrackIssueKind Kind { get; }
        public float Start { get; }
        public float End { get; }
        public float Value { get; }

        public string Describe()
        {
            switch (Kind)
            {
                case TrackIssueKind.InnerEdgeFold: return $"{Start:0}-{End:0} m: inner edge folds (turn radius {Value:0.0} m < half-width).";
                case TrackIssueKind.Slope: return $"{Start:0}-{End:0} m: slope {Value:0.0}° over the limit.";
                case TrackIssueKind.Crest: return $"{Start:0}-{End:0} m: crest radius {Value:0.0} m too tight (bikes lift off).";
                case TrackIssueKind.Dip: return $"{Start:0}-{End:0} m: dip radius {Value:0.0} m too tight.";
                case TrackIssueKind.Bank: return $"{Start:0}-{End:0} m: bank {Value:0.0}° over the limit.";
                case TrackIssueKind.LandingCorner: return $"Ramp at {Start:0} m: corner in the landing corridor ({Value:0.00}°/m).";
                case TrackIssueKind.LandingObstacle: return $"Ramp at {Start:0} m: obstacle at {Value:0} m inside the landing corridor.";
                case TrackIssueKind.LandingEnd: return $"Ramp at {Start:0} m: landing corridor runs {Value:0.0} m past the track end.";
                case TrackIssueKind.MissingFinish: return Value > 0f ? $"Finish at {Value:0} m is past the track end." : "No FinishLine on the track.";
                case TrackIssueKind.MissingStart: return Value > 0f ? $"Start grid at {Value:0} m is not before the finish." : "No start grid (no LevelDefinition uses this level).";
                default: return Kind.ToString();
            }
        }
    }
}
