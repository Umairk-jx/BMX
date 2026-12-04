namespace BMX.Gameplay.Knockout
{
    public enum KnockoutOutcome
    {
        /// <summary>Ignored (same AI still on cooldown).</summary>
        None,
        /// <summary>Weak or AI-initiated contact: player wobbles and loses speed, AI slows.</summary>
        Bump,
        /// <summary>Strong player-initiated side hit: AI knocked down, player earns coins.</summary>
        Knockout
    }
}
