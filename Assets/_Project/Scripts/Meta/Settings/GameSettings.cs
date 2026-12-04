using System;
using BMX.Core.Audio;
using BMX.Core.Save;
using BMX.Core.Services;

namespace BMX.Meta.Settings
{
    /// <summary>
    /// G9: Music / SFX / Haptics stored in <see cref="SaveData.Settings"/>, applied to <see cref="IAudioVolumes"/> and
    /// <see cref="IHaptics.Enabled"/>. Call <see cref="Apply"/> once at startup (from Start: mixers ignore Awake).
    /// </summary>
    public sealed class GameSettings : IGameSettings
    {
        private readonly SaveData _data;
        private readonly ISaveService _save;
        private readonly IAudioVolumes _audio;
        private readonly IHaptics _haptics;

        /// <param name="audio">Optional (no mixer = only saved).</param>
        /// <param name="haptics">Optional.</param>
        public GameSettings(SaveData data, ISaveService save, IAudioVolumes audio, IHaptics haptics)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _audio = audio;
            _haptics = haptics;
        }

        public event Action Changed;

        public bool Music
        {
            get => _data.Settings.Music;
            set
            {
                if (_data.Settings.Music == value) return;
                _data.Settings.Music = value;
                Commit();
            }
        }

        public bool Sfx
        {
            get => _data.Settings.Sfx;
            set
            {
                if (_data.Settings.Sfx == value) return;
                _data.Settings.Sfx = value;
                Commit();
            }
        }

        public bool Haptics
        {
            get => _data.Settings.Haptics;
            set
            {
                if (_data.Settings.Haptics == value) return;
                _data.Settings.Haptics = value;
                Commit();
            }
        }

        /// <summary>Pushes the saved values to audio and haptics.</summary>
        public void Apply()
        {
            _audio?.SetMusicOn(Music);
            _audio?.SetSfxOn(Sfx);
            if (_haptics != null) _haptics.Enabled = Haptics;
        }

        private void Commit()
        {
            Apply();
            _save.Save(_data);
            Changed?.Invoke();
        }
    }
}
