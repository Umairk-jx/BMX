using BMX.Core.Services;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using UnityEngine;
#endif

namespace BMX.App.Services
{
    /// <summary>
    /// D23 haptics without a plugin. Android: the system vibrator for 15 ms (Light) / 35 ms (Medium), looked up once.
    /// iOS: <c>Handheld.Vibrate</c> for Medium only (no light pulse without a plugin). Editor and other platforms: nothing.
    /// </summary>
    public sealed class MobileHaptics : IHaptics
    {
        private const long LightMilliseconds = 15;
        private const long MediumMilliseconds = 35;

#if UNITY_ANDROID && !UNITY_EDITOR
        private readonly AndroidJavaObject _vibrator;

        public MobileHaptics()
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        }
#endif

        public bool Enabled { get; set; } = true;

        public void Light() => Pulse(LightMilliseconds);

        public void Medium() => Pulse(MediumMilliseconds);

        private void Pulse(long milliseconds)
        {
            if (!Enabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
            _vibrator?.Call("vibrate", milliseconds);
#elif UNITY_IOS && !UNITY_EDITOR
            if (milliseconds >= MediumMilliseconds) Handheld.Vibrate();
#endif
        }
    }
}
