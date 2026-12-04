using System;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>G9 player settings inside <see cref="SaveData"/> (v3): Music, SFX and Haptics, all on by default.</summary>
    [Serializable]
    public sealed class SettingsData
    {
        [SerializeField] private bool _music = true;
        [SerializeField] private bool _sfx = true;
        [SerializeField] private bool _haptics = true;

        public bool Music
        {
            get => _music;
            set => _music = value;
        }

        public bool Sfx
        {
            get => _sfx;
            set => _sfx = value;
        }

        public bool Haptics
        {
            get => _haptics;
            set => _haptics = value;
        }
    }
}
