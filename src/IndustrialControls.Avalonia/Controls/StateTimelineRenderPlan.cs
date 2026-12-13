namespace IndustrialControls.Avalonia.Controls;

internal readonly record struct StateTimelineRenderBand(double Left, double Right, string? StateId,
    SignalQuality Quality, bool Mixed = false);

/// <summary>Width-bounded presentation only; never used for duration totals or cursor inspection.</summary>
internal sealed record StateTimelineRenderPlan(IReadOnlyList<StateTimelineRenderBand> Bands,
    IReadOnlyList<StateTimelineMarker> Markers, bool IsDense)
{
    internal const int MaximumColumns = 32768;
    internal static int Columns(double width, double scale = 1)
    {
        if (!double.IsFinite(width) || width <= 0) return 1;
        if (!double.IsFinite(scale) || scale <= 0) scale = 1;
        return (int)Math.Clamp(Math.Ceiling(width * scale), 1, MaximumColumns);
    }

    private readonly record struct Category(string? StateId, SignalQuality Quality, bool Mixed = false);
    private static readonly Category MixedCategory = new(null, SignalQuality.Unavailable, true);

    internal static StateTimelineRenderPlan Create(StateTimelineChannelSnapshot channel, StateTimelineWindow window,
        int columns, bool showTransitions = true)
    {
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(window));
        if (columns is < 1 or > MaximumColumns) throw new ArgumentOutOfRangeException(nameof(columns));
        var markers = showTransitions ? StateTimelinePresentation.Markers(channel, window, columns) : Array.Empty<StateTimelineMarker>();
        // Keep exact geometry for sparse data. Stop materializing once the display budget is exceeded.
        var exact = new List<StateTimelineRenderBand>();
        using var intervals = channel.EnumerateIntervals(window.StartMicroseconds, window.EndMicroseconds).GetEnumerator();
        while (intervals.MoveNext())
        {
            var item = intervals.Current;
            if (exact.Count == 2 * columns)
            {
                // Fold previously visited intervals and the remainder into conservative categorical columns.
                // Revisit the immutable source rather than retaining O(N) intervals or rounded pixel positions.
                return new(BuildDense(channel, window, columns), markers, true);
            }
            exact.Add(new(StateTimelinePresentation.Fraction(item.StartMicroseconds, window),
                StateTimelinePresentation.Fraction(item.EndMicroseconds, window), item.StateId, item.Quality));
        }
        return new(exact.AsReadOnly(), markers, false);
    }

    private static IReadOnlyList<StateTimelineRenderBand> BuildDense(StateTimelineChannelSnapshot channel,
        StateTimelineWindow window, int columns)
    {
        var categories = new Category?[columns];
        var duration = window.DurationMicroseconds;
        foreach (var item in channel.EnumerateIntervals(window.StartMicroseconds, window.EndMicroseconds))
        {
            var left = ((decimal)item.StartMicroseconds - window.StartMicroseconds) * columns / duration;
            var right = ((decimal)item.EndMicroseconds - window.StartMicroseconds) * columns / duration;
            // Every column with positive overlap contributes, including sub-microsecond column boundaries.
            var first = Math.Clamp((int)decimal.Floor(left), 0, columns - 1);
            var last = Math.Clamp((int)decimal.Ceiling(right) - 1, first, columns - 1);
            var category = new Category(item.StateId, item.Quality);
            for (var i = first; i <= last; i++)
                categories[i] = categories[i] is { } existing && existing != category ? MixedCategory : category;
        }
        // Adjacent equal categories can share one draw call; MIXED does not assert a state or duration.
        var result = new List<StateTimelineRenderBand>();
        var from = 0;
        while (from < columns)
        {
            var category = categories[from] ?? throw new InvalidOperationException("Timeline projection left an uncovered column.");
            var to = from + 1;
            while (to < columns && categories[to] == category) to++;
            result.Add(new((double)from / columns, (double)to / columns, category.StateId, category.Quality, category.Mixed));
            from = to;
        }
        return result.AsReadOnly();
    }
}
