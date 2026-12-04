namespace BMX.Core.Audio
{
    /// <summary>G9: switches the Music and SFX buses on or off (Settings toggles).</summary>
    public interface IAudioVolumes
    {
        void SetMusicOn(bool on);
        void SetSfxOn(bool on);
    }
}
