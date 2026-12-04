using UnityEngine;
using UnityEngine.Audio;

namespace BMX.Core.Audio
{
    /// <summary>
    /// G9 <see cref="IAudioVolumes"/> on an AudioMixer: sets the exposed <see cref="MusicVolumeParameter"/> /
    /// <see cref="SfxVolumeParameter"/> to 0 dB (on) or -80 dB (off). Call from Start or later: Unity ignores SetFloat during Awake.
    /// </summary>
    public sealed class MixerAudioVolumes : IAudioVolumes
    {
        public const string MusicVolumeParameter = "MusicVolume";
        public const string SfxVolumeParameter = "SfxVolume";

        private const float OnDecibels = 0f;
        private const float OffDecibels = -80f;

        private readonly AudioMixer _mixer;

        public MixerAudioVolumes(AudioMixer mixer)
        {
            _mixer = mixer;
        }

        public void SetMusicOn(bool on) => Set(MusicVolumeParameter, on);

        public void SetSfxOn(bool on) => Set(SfxVolumeParameter, on);

        private void Set(string parameter, bool on)
        {
            if (_mixer == null) return;
            if (!_mixer.SetFloat(parameter, on ? OnDecibels : OffDecibels))
                Debug.LogWarning($"{nameof(MixerAudioVolumes)}: '{_mixer.name}' has no exposed parameter '{parameter}' (BMX → Setup → Audio Mixer).", _mixer);
        }
    }
}
