using System;

namespace BMX.Meta.Lives
{
    /// <summary>§4.11 / D25: lives with a timed refill. Play is disabled at 0; a life is lost on Level Fail → No thanks.</summary>
    public interface ILives
    {
        int Current { get; }
        int Max { get; }
        bool IsFull { get; }

        /// <summary>Seconds until the next life; 0 when full.</summary>
        float SecondsToNextLife { get; }

        /// <summary>Raised when <see cref="Current"/> changes, and once per tick while refilling (timer labels refresh).</summary>
        event Action Changed;

        /// <summary>Spends one life; false (and no change) at 0.</summary>
        bool Consume();
    }
}
