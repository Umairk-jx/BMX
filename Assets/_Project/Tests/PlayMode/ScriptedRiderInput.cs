using BMX.Gameplay.Input;

namespace BMX.Tests
{
    /// <summary>Step 46: rider input driven by the test (throttle held, straight ahead, no stunts by default).</summary>
    internal sealed class ScriptedRiderInput : IRiderInput
    {
        public bool Throttle { get; set; } = true;
        public float Steer { get; set; }

        public StuntRequest ConsumeStunt() => StuntRequest.None;
    }
}
