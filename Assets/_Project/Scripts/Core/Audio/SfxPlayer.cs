using BMX.Core.Pooling;
using UnityEngine;
using UnityEngine.Audio;

namespace BMX.Core.Audio
{
    /// <summary>
    /// One-shot SFX from a prewarmed pool of 2D AudioSources (voices). One Update returns finished voices;
    /// it idles when nothing plays. Zero GC after Awake.
    /// </summary>
    public sealed class SfxPlayer : MonoBehaviour, ISfxPlayer
    {
        private const float MinPitch = 0.05f;

        [SerializeField, Min(1), Tooltip("Max one-shots playing at once.")]
        private int _voices = 8;
        [SerializeField, Tooltip("G9: the mixer's SFX group (Settings → SFX toggle mutes it). Empty = straight to the listener.")]
        private AudioMixerGroup _output;

        private ComponentPool<AudioSource> _pool;
        private AudioSource[] _playing;
        private float[] _endTimes;
        private int _count;

        private void Awake()
        {
            var template = new GameObject("SfxVoice");
            template.SetActive(false);
            template.transform.SetParent(transform, false);
            AudioSource source = template.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = _output;

            _pool = new ComponentPool<AudioSource>(source, transform, _voices, _voices);
            _pool.Prewarm(_voices);
            _playing = new AudioSource[_voices];
            _endTimes = new float[_voices];
            enabled = false;
        }

        private void OnDestroy() => _pool?.Dispose();

        public void Play(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || _count == _playing.Length) return;

            pitch = Mathf.Max(MinPitch, pitch);
            AudioSource source = _pool.Get(transform.position, Quaternion.identity);
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();

            _playing[_count] = source;
            _endTimes[_count] = Time.unscaledTime + clip.length / pitch;
            _count++;
            enabled = true;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            for (int i = _count - 1; i >= 0; i--)
            {
                if (now < _endTimes[i]) continue;

                _pool.Release(_playing[i]);
                _count--;
                _playing[i] = _playing[_count];
                _endTimes[i] = _endTimes[_count];
                _playing[_count] = null;
            }

            if (_count == 0) enabled = false;
        }
    }
}
