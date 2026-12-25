namespace QuickBite.Application.Common;

public static class ClockExtensions
{
    /// <summary>
    /// The current UTC time, cut to microseconds because that is all PostgreSQL stores.
    /// Without this, a create response would show a slightly different time than later reads.
    /// </summary>
    public static DateTimeOffset GetUtcNowForStorage(this TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
    }
}
