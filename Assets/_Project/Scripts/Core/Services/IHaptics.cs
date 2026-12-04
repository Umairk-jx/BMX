namespace BMX.Core.Services
{
    /// <summary>D23: short vibrations for UI and race feedback; nothing happens while <see cref="Enabled"/> is off.</summary>
    public interface IHaptics
    {
        bool Enabled { get; set; }
        void Light();
        void Medium();
    }
}
