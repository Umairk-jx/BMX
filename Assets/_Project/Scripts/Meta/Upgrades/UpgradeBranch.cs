namespace BMX.Meta.Upgrades
{
    /// <summary>D26: the three upgrade branches (GDD). Values are stable; the save uses <see cref="UpgradeBranchIds"/>.</summary>
    public enum UpgradeBranch
    {
        /// <summary>Cruise speed + grip / steering stability.</summary>
        Tires = 0,
        /// <summary>Bump stability + landing-angle tolerance.</summary>
        Body = 1,
        /// <summary>Nitro boost duration.</summary>
        Nitro = 2
    }
}
