using System;

namespace BMX.Core.Timing
{
    public sealed class UnityTimeSource : ITimeSource
    {
        public float Time => UnityEngine.Time.time;
        public float DeltaTime => UnityEngine.Time.deltaTime;
        public float UnscaledTime => UnityEngine.Time.unscaledTime;
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
