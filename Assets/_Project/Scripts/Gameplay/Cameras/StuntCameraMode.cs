namespace BMX.Gameplay.Cameras
{
    /// <summary>How the camera reacts to a stunt (D14).</summary>
    public enum StuntCameraMode
    {
        /// <summary>Stay on CM_Ride.</summary>
        None = 0,
        /// <summary>Small impulse shake on stunt start and landing.</summary>
        Impulse = 1,
        /// <summary>Switch to CM_Stunt on high enough jumps.</summary>
        StuntCamera = 2
    }
}
