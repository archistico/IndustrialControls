namespace IndustrialControls.Avalonia.Controls;

/// <summary>One externally acquired state transition in relative integer microseconds.</summary>
/// <remarks>StateId identifies a discrete state, not a numeric measurement. Invalid quality
/// may retain a raw identifier in history but never produces a known displayed state.</remarks>
public readonly record struct StateTimelineEvent(long TimestampMicroseconds, string? StateId,
    SignalQuality Quality = SignalQuality.Good);

/// <summary>A nonempty half-open interval [StartMicroseconds, EndMicroseconds).</summary>
public readonly record struct StateTimelineInterval(long StartMicroseconds, long EndMicroseconds,
    string? StateId, SignalQuality Quality)
{
    /// <summary>Exact duration, including windows spanning both signed long endpoints.</summary>
    public decimal DurationMicroseconds => (decimal)EndMicroseconds - StartMicroseconds;
}

/// <summary>Exact duration of one state and quality within a requested window.</summary>
public readonly record struct StateTimelineDuration(string? StateId, SignalQuality Quality,
    decimal DurationMicroseconds);

/// <summary>Immutable ordered snapshot of a discrete channel. The host supplies the
/// observation horizon; the snapshot never extrapolates beyond it.</summary>
public sealed class StateTimelineChannelSnapshot
{
    private readonly StateTimelineEvent[] _events;
    public string ChannelId { get; }
    public long ObservedThroughMicroseconds { get; }
    public IReadOnlyList<StateTimelineEvent> Events { get; }

    /// <summary>Copy and validate ordered events. Equal timestamps preserve input order.
    /// An event exactly at the observation horizon is retained but has no duration yet.</summary>
    public StateTimelineChannelSnapshot(string channelId, IEnumerable<StateTimelineEvent> events,
        long observedThroughMicroseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channelId);
        ArgumentNullException.ThrowIfNull(events);
        ChannelId = channelId;
        ObservedThroughMicroseconds = observedThroughMicroseconds;
        _events = events.ToArray();
        for (var i = 0; i < _events.Length; i++)
        {
            var item = _events[i];
            if (!Enum.IsDefined(item.Quality) ||
                (IsUsable(item.Quality) && string.IsNullOrWhiteSpace(item.StateId)) ||
                item.TimestampMicroseconds > observedThroughMicroseconds ||
                (i > 0 && item.TimestampMicroseconds < _events[i - 1].TimestampMicroseconds))
                throw new ArgumentException($"Invalid state event at index {i}.", nameof(events));
        }
        Events = Array.AsReadOnly(_events);
    }

    /// <summary>Project a window into nonempty intervals in acquisition order.
    /// Unknown coverage is Unavailable; Bad/Unavailable events break known state.
    /// Simultaneous events remain in Events; only the last governs positive duration.</summary>
    public IReadOnlyList<StateTimelineInterval> GetIntervals(long startMicroseconds, long endMicroseconds)
    {
        return EnumerateIntervals(startMicroseconds, endMicroseconds).ToList().AsReadOnly();
    }

    // Shared streaming projection: exact public intervals, duration totals and render planning.
    internal IEnumerable<StateTimelineInterval> EnumerateIntervals(long startMicroseconds, long endMicroseconds)
    {
        if (endMicroseconds <= startMicroseconds)
            throw new ArgumentOutOfRangeException(nameof(endMicroseconds), "Window must have positive duration.");
        var limit = Math.Min(endMicroseconds, ObservedThroughMicroseconds);
        var cursor = startMicroseconds;
        if (cursor < limit)
        {
            var index = UpperBound(cursor) - 1;
            while (cursor < limit)
            {
                var next = index + 1;
                var boundary = next < _events.Length ? Math.Min(limit, _events[next].TimestampMicroseconds) : limit;
                if (boundary > cursor)
                {
                    var quality = index < 0 ? SignalQuality.Unavailable : _events[index].Quality;
                    var state = index >= 0 && IsUsable(quality) ? _events[index].StateId : null;
                    yield return new(cursor, boundary, state, quality);
                    cursor = boundary;
                }
                if (cursor >= limit) break;
                // Consume every event at this timestamp; zero-duration states stay in raw history.
                while (next < _events.Length && _events[next].TimestampMicroseconds <= cursor)
                    next++;
                index = next - 1;
            }
        }
        if (cursor < endMicroseconds)
            yield return new(cursor, endMicroseconds, null, SignalQuality.Unavailable);
    }

    /// <summary>Sum exact clipped durations by state and quality, including uncovered time.</summary>
    public IReadOnlyList<StateTimelineDuration> GetDurations(long startMicroseconds, long endMicroseconds)
    {
        var totals = new Dictionary<(string? StateId, SignalQuality Quality), decimal>();
        foreach (var interval in EnumerateIntervals(startMicroseconds, endMicroseconds))
        {
            var key = (interval.StateId, interval.Quality);
            totals[key] = totals.GetValueOrDefault(key) + interval.DurationMicroseconds;
        }
        return Array.AsReadOnly(totals.Select(p => new StateTimelineDuration(p.Key.StateId,
            p.Key.Quality, p.Value)).ToArray());
    }

    private static bool IsUsable(SignalQuality quality) => quality is SignalQuality.Good or SignalQuality.Uncertain;

    // First event strictly after timestamp; exact long comparisons, no floating point.
    private int UpperBound(long timestamp)
    {
        var lo = 0;
        var hi = _events.Length;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (_events[mid].TimestampMicroseconds <= timestamp) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
