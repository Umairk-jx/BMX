namespace BMX.Gameplay.Nitro
{
    /// <summary>D15: a boost pad fires nitro when the tank has enough charge. Same rule for player and AI.</summary>
    public sealed class BoostPadNitroTrigger : INitroTrigger
    {
        public bool TryFireOnPad(NitroTank tank) => tank.TryActivate();
    }
}
