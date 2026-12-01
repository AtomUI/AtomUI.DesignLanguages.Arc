namespace ArcDesktopExamples;

/// <summary>Monotonic elapsed-time countdown with an idempotent completion signal.</summary>
public sealed class ArcCountdownClock(TimeProvider timeProvider)
{
    private long _startedAt;
    private TimeSpan _duration;
    private bool _hasStarted;
    private bool _completionReported;

    /// <summary>Returns the remaining whole seconds, rounded up until the deadline.</summary>
    public int SecondsRemaining
    {
        get
        {
            if (!_hasStarted)
            {
                return 0;
            }
            var elapsed = timeProvider.GetElapsedTime(_startedAt);
            return (int)Math.Max(0, Math.Ceiling((_duration - elapsed).TotalSeconds));
        }
    }

    /// <summary>Starts a fresh countdown at the clock's current monotonic timestamp.</summary>
    public void Start(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero || duration.TotalSeconds > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(duration));
        }
        _duration = duration;
        _startedAt = timeProvider.GetTimestamp();
        _hasStarted = true;
        _completionReported = false;
    }

    /// <summary>Reports the current run's completion once.</summary>
    public bool TryComplete()
    {
        if (!_hasStarted || _completionReported || SecondsRemaining > 0)
        {
            return false;
        }
        _completionReported = true;
        return true;
    }
}
