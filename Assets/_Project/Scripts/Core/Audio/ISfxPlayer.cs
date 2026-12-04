using UnityEngine;

namespace BMX.Core.Audio
{
    public interface ISfxPlayer
    {
        /// <summary>Plays a 2D one-shot. Ignored when the clip is null or every voice is busy.</summary>
        void Play(AudioClip clip, float volume, float pitch);
    }
}
