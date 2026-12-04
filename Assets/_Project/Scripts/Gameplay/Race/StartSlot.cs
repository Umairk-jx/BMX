namespace BMX.Gameplay.Race
{
    /// <summary>Start grid position on the track.</summary>
    public readonly struct StartSlot
    {
        public StartSlot(float distance, float lateral)
        {
            Distance = distance;
            Lateral = lateral;
        }

        public float Distance { get; }
        public float Lateral { get; }
    }
}
