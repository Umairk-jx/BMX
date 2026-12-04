using BMX.Gameplay.Cameras;

namespace BMX.Gameplay.Stunts
{
    /// <summary>A stunt the rider can perform once per jump (Strategy, §4.4).</summary>
    public interface IStunt
    {
        StuntId Id { get; }
        /// <summary>Seconds the trick itself takes; touching down before this = Failed.</summary>
        float Duration { get; }
        /// <summary>Seconds after the trick before a clean landing is possible; touching down inside it = Rough.</summary>
        float Recovery { get; }
        int Score { get; }
        int Coins { get; }
        /// <summary>Camera reaction for this stunt (D14).</summary>
        StuntCameraMode CameraMode { get; }
        /// <summary>Optional override of the CameraProfile stunt defaults; null = use the profile.</summary>
        StuntCameraSettings CameraSettings { get; }
    }
}
