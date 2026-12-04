using System;

namespace BMX.Core.Timing
{
    public interface ITimeSource
    {
        float Time { get; }
        float DeltaTime { get; }
        float UnscaledTime { get; }
        /// <summary>Wall clock (UTC) for anything that must survive an app restart (D25 lives refill).</summary>
        DateTime UtcNow { get; }
    }
}
