using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Atomic, half-open viewport in the common acquisition time origin.</summary>
public readonly record struct StateTimelineWindow(long StartMicroseconds, long EndMicroseconds)
{
    public bool IsValid => EndMicroseconds > StartMicroseconds;
    public decimal DurationMicroseconds => (decimal)EndMicroseconds - StartMicroseconds;
}

/// <summary>Industrial90 state band palette. Meaning is assigned by the host, never inferred from an identifier.</summary>
public enum StateTimelineTone { Neutral, Green, Red, Amber, Blue, White }

/// <summary>Presentation of one stable state identifier.</summary>
public readonly record struct StateTimelineStateDefinition(string StateId, string Label, StateTimelineTone Tone);

/// <summary>Immutable channel collection and state palette. Publish a new instance for a coherent update.</summary>
public sealed class StateTimelineData
{
    public static StateTimelineData Empty { get; } = new(Array.Empty<StateTimelineChannelSnapshot>());
    private readonly Dictionary<string, StateTimelineStateDefinition> _definitions = new(StringComparer.Ordinal);
    public IReadOnlyList<StateTimelineChannelSnapshot> Channels { get; }
    public IReadOnlyList<StateTimelineStateDefinition> Definitions { get; }

    public StateTimelineData(IEnumerable<StateTimelineChannelSnapshot> channels,
        IEnumerable<StateTimelineStateDefinition>? definitions = null)
    {
        ArgumentNullException.ThrowIfNull(channels);
        var copy = channels.ToArray();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var channel in copy)
        {
            ArgumentNullException.ThrowIfNull(channel);
            if (!ids.Add(channel.ChannelId)) throw new ArgumentException("Duplicate channel identifier.", nameof(channels));
        }
        var palette = definitions?.ToArray() ?? Array.Empty<StateTimelineStateDefinition>();
        foreach (var definition in palette)
        {
            if (string.IsNullOrWhiteSpace(definition.StateId) || string.IsNullOrWhiteSpace(definition.Label) ||
                !Enum.IsDefined(definition.Tone) || !_definitions.TryAdd(definition.StateId, definition))
                throw new ArgumentException("Invalid or duplicate state definition.", nameof(definitions));
        }
        Channels = Array.AsReadOnly(copy);
        Definitions = Array.AsReadOnly(palette);
    }

    internal StateTimelineStateDefinition Describe(string stateId) => _definitions.TryGetValue(stateId, out var item)
        ? item : new(stateId, stateId, StateTimelineTone.Neutral);
}

internal readonly record struct StateTimelineMarker(int Column, int Count);

internal static class StateTimelinePresentation
{
    // Relative subtraction in decimal BEFORE conversion. Covers the complete long domain.
    internal static double Fraction(long time, StateTimelineWindow window)
    {
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(window));
        return (double)(Math.Clamp((decimal)time - window.StartMicroseconds, 0m, window.DurationMicroseconds) / window.DurationMicroseconds);
    }

    // Integer microsecond steps, anchored at the right boundary. At most target+1 ticks.
    internal static IReadOnlyList<decimal> TickOffsets(StateTimelineWindow window, int target)
    {
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(window));
        target = Math.Clamp(target, 1, 12);
        var duration = window.DurationMicroseconds;
        var requested = Math.Max(1m, duration / target);
        decimal power = 1;
        while (power * 10 <= requested) power *= 10;
        var step = requested <= power ? power : requested <= 2 * power ? 2 * power : requested <= 5 * power ? 5 * power : 10 * power;
        var result = new List<decimal>();
        for (var offset = duration; offset >= 0; offset -= step) result.Add(offset);
        result.Reverse();
        return result.AsReadOnly();
    }

    internal static string Seconds(decimal microseconds) => (microseconds / 1_000_000m).ToString("0.######", CultureInfo.InvariantCulture) + " s";

    // Preserve all visible raw event counts, including simultaneous events. One marker per
    // occupied logical column; not a claim that subpixel durations are visually resolvable.
    internal static IReadOnlyList<StateTimelineMarker> Markers(StateTimelineChannelSnapshot channel, StateTimelineWindow window, int columns)
    {
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(window));
        if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns));
        var events = channel.Events;
        var lo = StateTimelineNavigation.LowerBound(events, window.StartMicroseconds);
        var hi = StateTimelineNavigation.LowerBound(events, window.EndMicroseconds);
        // For dense histories count each bucket by binary search rather than visiting every event.
        if ((long)hi - lo > (long)columns * 16)
        {
            var dense = new List<StateTimelineMarker>();
            var first = lo;
            for (var column = 0; column < columns; column++)
            {
                var boundary = (long)(window.StartMicroseconds + decimal.Ceiling(window.DurationMicroseconds * (column + 1m) / columns));
                var after = StateTimelineNavigation.LowerBound(events, boundary);
                if (after > first) dense.Add(new(column, after - first));
                first = after;
            }
            return dense.AsReadOnly();
        }
        var result = new List<StateTimelineMarker>();
        var previous = -1;
        var count = 0;
        for (var i = lo; i < hi; i++)
        {
            var offset = (decimal)events[i].TimestampMicroseconds - window.StartMicroseconds;
            var column = Math.Min(columns - 1, (int)decimal.Floor(offset * columns / window.DurationMicroseconds));
            if (column != previous)
            {
                if (count > 0) result.Add(new(previous, count));
                previous = column;
                count = 0;
            }
            count++;
        }
        if (count > 0) result.Add(new(previous, count));
        return result.AsReadOnly();
    }
}
