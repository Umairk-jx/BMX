namespace BMX.Gameplay.Track
{
    /// <summary>D19 track validation warnings.</summary>
    public enum TrackIssueKind
    {
        InnerEdgeFold = 0,
        Slope = 1,
        Crest = 2,
        Dip = 3,
        Bank = 4,
        LandingCorner = 5,
        LandingObstacle = 6,
        LandingEnd = 7,
        MissingFinish = 8,
        MissingStart = 9
    }
}
