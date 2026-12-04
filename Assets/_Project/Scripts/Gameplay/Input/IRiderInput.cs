namespace BMX.Gameplay.Input
{
    public interface IRiderInput
    {
        bool Throttle { get; }
        float Steer { get; }
        StuntRequest ConsumeStunt();
    }
}
