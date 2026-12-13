namespace IndustrialControls.Avalonia.Controls;

/// <summary>One inspection selection in acquisition microseconds, independent of pixel positions.</summary>
public readonly record struct StateTimelineCursor(string ChannelId, long TimestampMicroseconds);

/// <summary>Clipped state interval and ordered raw events occurring exactly at the cursor.</summary>
public sealed record StateTimelineInspection(StateTimelineInterval Interval, IReadOnlyList<StateTimelineEvent> Events);

internal static class StateTimelineNavigation
{
    private const decimal MaximumDuration = (decimal)long.MaxValue - long.MinValue;

    internal static StateTimelineWindow Fit(decimal start, decimal duration)
    {
        duration = Math.Clamp(decimal.Round(duration, 0, MidpointRounding.AwayFromZero), 1m, MaximumDuration);
        start = Math.Clamp(decimal.Round(start, 0, MidpointRounding.AwayFromZero), (decimal)long.MinValue, (decimal)long.MaxValue - duration);
        return new((long)start, (long)(start + duration));
    }

    internal static StateTimelineWindow Pan(StateTimelineWindow window, decimal offset) =>
        Fit(window.StartMicroseconds + Math.Clamp(offset, -MaximumDuration, MaximumDuration), window.DurationMicroseconds);

    // Factor > 1 zooms out. Anchor is the fraction measured from the left.
    internal static StateTimelineWindow Zoom(StateTimelineWindow window, double factor, double anchor)
    {
        if (!double.IsFinite(factor) || factor <= 0) throw new ArgumentOutOfRangeException(nameof(factor));
        if (!double.IsFinite(anchor) || anchor < 0 || anchor > 1) throw new ArgumentOutOfRangeException(nameof(anchor));
        var old = window.DurationMicroseconds;
        // Bound before decimal conversion and multiplication (full signed-long span).
        var duration = factor >= (double)(MaximumDuration / old) ? MaximumDuration :
            Math.Clamp(decimal.Round(old * (decimal)factor, 0, MidpointRounding.AwayFromZero), 1m, MaximumDuration);
        return Fit(window.StartMicroseconds + (old - duration) * (decimal)anchor, duration);
    }

    internal static long TimeAt(StateTimelineWindow window, double fraction)
    {
        if (!double.IsFinite(fraction)) throw new ArgumentOutOfRangeException(nameof(fraction));
        var offset = decimal.Floor(window.DurationMicroseconds * (decimal)Math.Clamp(fraction, 0, 1));
        return (long)(window.StartMicroseconds + Math.Min(offset, window.DurationMicroseconds - 1));
    }

    internal static int LowerBound(IReadOnlyList<StateTimelineEvent> events, long timestamp, bool strict = false)
    {
        var lo = 0;
        var hi = events.Count;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            var time = events[mid].TimestampMicroseconds;
            if (time < timestamp || (strict && time == timestamp)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    private static IReadOnlyList<StateTimelineEvent> Copy(IReadOnlyList<StateTimelineEvent> events, int first, int end)
    {
        var result = new StateTimelineEvent[end - first];
        for (var i = 0; i < result.Length; i++) result[i] = events[first + i];
        return Array.AsReadOnly(result);
    }

    internal static StateTimelineInspection? Inspect(StateTimelineChannelSnapshot channel, StateTimelineWindow window, long timestamp)
    {
        if (timestamp < window.StartMicroseconds || timestamp >= window.EndMicroseconds) return null;
        var events = channel.Events;
        var first = LowerBound(events, timestamp);
        var after = LowerBound(events, timestamp, true);
        var start = window.StartMicroseconds;
        var end = window.EndMicroseconds;
        string? state = null;
        var quality = SignalQuality.Unavailable;
        var horizon = channel.ObservedThroughMicroseconds;
        if (timestamp >= horizon) start = Math.Max(start, horizon);
        else
        {
            end = Math.Min(end, horizon);
            if (after < events.Count) end = Math.Min(end, events[after].TimestampMicroseconds);
            if (after > 0)
            {
                var previous = events[after - 1];
                start = Math.Max(start, previous.TimestampMicroseconds);
                quality = previous.Quality;
                if (quality is SignalQuality.Good or SignalQuality.Uncertain) state = previous.StateId;
            }
        }
        return new(new(start, end, state, quality), Copy(events, first, after));
    }

    // Exact half-open integer bounds for the same columns used by the event rail.
    internal static IReadOnlyList<StateTimelineEvent> EventsInColumn(StateTimelineChannelSnapshot channel, StateTimelineWindow window, int column, int columns)
    {
        if (columns <= 0 || column < 0 || column >= columns) throw new ArgumentOutOfRangeException(nameof(column));
        var start = (long)(window.StartMicroseconds + decimal.Ceiling(window.DurationMicroseconds * column / columns));
        var end = (long)(window.StartMicroseconds + decimal.Ceiling(window.DurationMicroseconds * (column + 1m) / columns));
        return Copy(channel.Events, LowerBound(channel.Events, start), LowerBound(channel.Events, end));
    }
}
