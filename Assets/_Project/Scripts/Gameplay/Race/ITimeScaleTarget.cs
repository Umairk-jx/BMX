namespace BMX.Gameplay.Race
{
    /// <summary>D21 seam: where slow motion writes game time, camera time mode and audio pitch (Unity globals at runtime, a fake in tests).</summary>
    public interface ITimeScaleTarget
    {
        /// <summary>Current fixed step (s); read once as the base before any slow motion.</summary>
        float FixedDeltaTime { get; }

        void SetTime(float timeScale, float fixedDeltaTime);

        /// <summary>True: the camera runs on real time. False: restore the camera's original setting.</summary>
        void SetCameraIgnoresTimeScale(bool ignore);

        /// <summary>1 = normal pitch.</summary>
        void SetAudioPitch(float pitch);
    }
}
