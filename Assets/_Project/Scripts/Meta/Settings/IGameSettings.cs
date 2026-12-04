using System;

namespace BMX.Meta.Settings
{
    /// <summary>G9 player settings: each change is saved at once and applied to audio / haptics.</summary>
    public interface IGameSettings
    {
        bool Music { get; set; }
        bool Sfx { get; set; }
        bool Haptics { get; set; }

        /// <summary>Raised after any setting changes.</summary>
        event Action Changed;
    }
}
