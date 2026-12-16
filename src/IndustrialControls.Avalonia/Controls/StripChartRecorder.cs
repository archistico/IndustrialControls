using System;
using System.Globalization;
using System.Buffers;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Registratore multicanale a carta continua.
/// </summary>
public sealed class StripChartRecorder : TimeSeriesControlBase
{
    private readonly StripChartRangeHold _rangeHold = new();

    private static readonly IImmutableBrush FrameBrush =
        new ImmutableSolidColorBrush(
            Color.Parse("#202326"));

    private static readonly IImmutableBrush PaperBrush =
        new ImmutableSolidColorBrush(
            Color.Parse("#D9D5C0"));

    private static readonly IImmutableBrush HeaderBrush =
        new ImmutableSolidColorBrush(
            Color.Parse("#2E372B"));

    private static readonly ImmutablePen FramePen =
        new(
            new ImmutableSolidColorBrush(
                Color.Parse("#0B0C0D")),
            6);

    private static readonly ImmutablePen PaperPen =
        new(
            new ImmutableSolidColorBrush(
                Color.Parse("#77766E")),
            1);

    private static readonly ImmutablePen MinorGridPen =
        new(
            new ImmutableSolidColorBrush(
                Color.Parse("#B8C1A8")),
            1);

    private static readonly ImmutablePen MajorGridPen =
        new(
            new ImmutableSolidColorBrush(
                Color.Parse("#8FA47F")),
            1);

    private static readonly IImmutableBrush UncertainTraceBrush =
        new ImmutableSolidColorBrush(Color.Parse("#A27E18"));

    private static readonly ImmutablePen UncertainTracePen =
        new(UncertainTraceBrush, 2);

    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<StripChartRecorder, bool>(
            nameof(IsRunning),
            true);

    public static readonly StyledProperty<double> MajorGridSecondsProperty =
        AvaloniaProperty.Register<StripChartRecorder, double>(
            nameof(MajorGridSeconds),
            10.0,
            validate: value => double.IsFinite(value) && value > 0);

    public static readonly StyledProperty<bool> RejectOutOfOrderSamplesProperty =
        AvaloniaProperty.Register<StripChartRecorder, bool>(nameof(RejectOutOfOrderSamples));

    public static readonly StyledProperty<double?> MaximumGapSecondsProperty =
        AvaloniaProperty.Register<StripChartRecorder, double?>(nameof(MaximumGapSeconds),
            validate: value => value is null || (double.IsFinite(value.Value) && value.Value > 0));

    public static readonly StyledProperty<bool> ShowAxesProperty =
        AvaloniaProperty.Register<StripChartRecorder, bool>(nameof(ShowAxes), true);
    public static readonly StyledProperty<bool> AdaptiveGridProperty =
        AvaloniaProperty.Register<StripChartRecorder, bool>(nameof(AdaptiveGrid));
    public static readonly StyledProperty<StripChartTimeLabelMode> TimeLabelModeProperty =
        AvaloniaProperty.Register<StripChartRecorder, StripChartTimeLabelMode>(nameof(TimeLabelMode),
            validate: value => value is StripChartTimeLabelMode.Relative or StripChartTimeLabelMode.AcquisitionSeconds);
    public static readonly StyledProperty<double> AutoScaleHoldSecondsProperty =
        AvaloniaProperty.Register<StripChartRecorder, double>(nameof(AutoScaleHoldSeconds),
            validate: value => double.IsFinite(value) && value >= 0);

    /// <summary>Show numeric labels independently of grid lines.</summary>
    public bool ShowAxes { get => GetValue(ShowAxesProperty); set => SetValue(ShowAxesProperty, value); }
    /// <summary>Choose time grid spacing using 1–2–5 steps instead of the requested manual spacing.</summary>
    public bool AdaptiveGrid { get => GetValue(AdaptiveGridProperty); set => SetValue(AdaptiveGridProperty, value); }
    /// <summary>Relative to the right edge, or elapsed seconds from the acquisition origin.</summary>
    public StripChartTimeLabelMode TimeLabelMode { get => GetValue(TimeLabelModeProperty); set => SetValue(TimeLabelModeProperty, value); }
    /// <summary>Optional contraction delay measured in acquisition seconds; zero disables the hold.</summary>
    public double AutoScaleHoldSeconds { get => GetValue(AutoScaleHoldSecondsProperty); set => SetValue(AutoScaleHoldSecondsProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AutoScaleProperty || change.Property == MinimumProperty ||
            change.Property == MaximumProperty || change.Property == TimeWindowSecondsProperty ||
            change.Property == AutoScaleHoldSecondsProperty)
            _rangeHold?.Reset();
    }

    protected override void OnSeriesChanged() => _rangeHold.Reset();

    protected override void OnSamplesChanged()
    {
        // ClearSamples resets the clock and empties every channel.
        foreach (var channel in TraceSeries)
            if (channel.Samples.Count != 0) return;
        _rangeHold.Reset();
    }

    /// <summary>Effective scale shared by traces and axes; uses only visible samples in the window.</summary>
    public override (double Minimum, double Maximum) GetEffectiveRange()
    {
        if (!AutoScale) return StripChartAxes.Normalize(Minimum, Maximum);
        var end = LatestTimeSeconds;
        var start = end - TimeWindowSeconds;
        if (!double.IsFinite(start) || start >= end) return StripChartAxes.Normalize(Minimum, Maximum);
        var target = StripChartAxes.WindowRange(TraceSeries, start, end, Minimum, Maximum);
        return _rangeHold.Update(target, end, AutoScaleHoldSeconds);
    }

    /// <summary>Opt-in chronological validation of the legacy single-sample API.</summary>
    public bool RejectOutOfOrderSamples
    {
        get => GetValue(RejectOutOfOrderSamplesProperty);
        set => SetValue(RejectOutOfOrderSamplesProperty, value);
    }

    /// <summary>Break a path when adjacent valid acquisition timestamps differ by more than this value.</summary>
    public double? MaximumGapSeconds
    {
        get => GetValue(MaximumGapSecondsProperty);
        set => SetValue(MaximumGapSecondsProperty, value);
    }

    /// <summary>Largest absolute supported timestamp for the relative microsecond API.</summary>
    public const long MaxAbsoluteTimestampMicroseconds = StripChartAcquisition.MaxAbsoluteMicroseconds;

    static StripChartRecorder()
    {
        AffectsRender<StripChartRecorder>(
            IsRunningProperty,
            MajorGridSecondsProperty, MaximumGapSecondsProperty, ShowAxesProperty,
            AdaptiveGridProperty, TimeLabelModeProperty, AutoScaleHoldSecondsProperty);
    }

    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
    }

    public double MajorGridSeconds
    {
        get => GetValue(MajorGridSecondsProperty);
        set => SetValue(MajorGridSecondsProperty, value);
    }

    public override bool AddSample(string seriesName, double timestampSeconds,
        double value, SignalQuality quality = SignalQuality.Good)
    {
        if (!IsRunning) return false;
        var series = FindSeries(seriesName);
        return series is not null && AddSample(series, timestampSeconds, value, quality);
    }

    public override bool AddSample(SignalTraceSeries series, double timestampSeconds,
        double value, SignalQuality quality = SignalQuality.Good)
    {
        if (!IsRunning) return false;
        ArgumentNullException.ThrowIfNull(series);
        if (RejectOutOfOrderSamples && series.LatestSample is { } last &&
            timestampSeconds < last.TimestampSeconds) return false;
        return base.AddSample(series, timestampSeconds, value, quality);
    }

    /// <summary>Append one strictly ordered sample expressed in relative microseconds.</summary>
    public bool AddSampleMicroseconds(SignalTraceSeries series, long timestampMicroseconds,
        double value, SignalQuality quality = SignalQuality.Good)
    {
        if (!StripChartAcquisition.TrySeconds(timestampMicroseconds, out var seconds)) return false;
        Span<SignalSample> block = stackalloc SignalSample[1] { new(seconds, value, quality) };
        return AddSamples(series, block).IsAccepted;
    }

    /// <summary>
    /// Append a complete ordered block on the UI thread, with one publication/invalidation.
    /// Equal timestamps are accepted; order is checked against the last acquired sample.
    /// The caller must not mutate the span during this synchronous call.
    /// </summary>
    public StripChartBatchResult AddSamples(SignalTraceSeries series,
        ReadOnlySpan<SignalSample> samples, bool allowNonFiniteDropouts = false)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (!ReferenceEquals(series, FindSeries(series.Name)))
            return new(StripChartBatchStatus.UnknownSeries, 0, 0, 0, -1);
        var retained = series.Samples.Count;
        if (!IsRunning) return new(StripChartBatchStatus.Paused, 0, 0, retained, -1);
        var previous = series.LatestSample?.TimestampSeconds ?? double.NegativeInfinity;
        for (var index = 0; index < samples.Length; index++)
        {
            var status = StripChartAcquisition.Validate(samples[index], previous, allowNonFiniteDropouts);
            if (status != StripChartBatchStatus.Accepted) return new(status, 0, 0, retained, index);
            previous = samples[index].TimestampSeconds;
        }
        return CommitValidatedBlock(series, samples, retained, samples.Length);
    }

    private StripChartBatchResult CommitValidatedBlock(SignalTraceSeries series,
        ReadOnlySpan<SignalSample> samples, int retained, int acceptedCount)
    {
        var total = (long)retained + acceptedCount;
        var evicted = Math.Max(0L, total - MaxSamplesPerSeries);
        var finalCount = (int)Math.Min(total, MaxSamplesPerSeries);
        AppendValidatedSamples(series, samples);
        return new(StripChartBatchStatus.Accepted, acceptedCount, evicted, finalCount, -1);
    }

    /// <summary>Append a complete ordered block in relative microseconds.</summary>
    public StripChartBatchResult AddSamplesMicroseconds(SignalTraceSeries series,
        ReadOnlySpan<MicrosecondSignalSample> samples, bool allowNonFiniteDropouts = false)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (!ReferenceEquals(series, FindSeries(series.Name)))
            return new(StripChartBatchStatus.UnknownSeries, 0, 0, 0, -1);
        var retained = series.Samples.Count;
        if (!IsRunning) return new(StripChartBatchStatus.Paused, 0, 0, retained, -1);
        // A small block stays on the stack; larger blocks rent scratch storage.
        // Only the retainable tail is staged. No publication before validation.
        var length = Math.Min(samples.Length, MaxSamplesPerSeries);
        SignalSample[]? rented = null;
        Span<SignalSample> converted = length <= 128
            ? stackalloc SignalSample[length]
            : (rented = ArrayPool<SignalSample>.Shared.Rent(length)).AsSpan(0, length);
        try
        {
            var firstRetained = samples.Length - length;
            var previous = series.LatestSample?.TimestampSeconds ?? double.NegativeInfinity;
            for (var index = 0; index < samples.Length; index++)
            {
                var sample = samples[index];
                if (!StripChartAcquisition.TrySeconds(sample.TimestampMicroseconds, out var seconds))
                    return new(StripChartBatchStatus.InvalidTimestamp, 0, 0, retained, index);
                var normalized = new SignalSample(seconds, sample.Value, sample.Quality);
                var status = StripChartAcquisition.Validate(normalized, previous, allowNonFiniteDropouts);
                if (status != StripChartBatchStatus.Accepted) return new(status, 0, 0, retained, index);
                if (index >= firstRetained) converted[index - firstRetained] = normalized;
                previous = seconds;
            }
            return CommitValidatedBlock(series, converted, retained, samples.Length);
        }
        finally
        {
            // SignalSample contains only value types; the ring has already copied the data.
            if (rented is not null) ArrayPool<SignalSample>.Shared.Return(rented);
        }
    }

    /// <summary>Return the retained acquisition-time extents, including dropout markers.</summary>
    public StripChartSeriesCoverage? GetSeriesCoverage(SignalTraceSeries series)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (!ReferenceEquals(series, FindSeries(series.Name))) return null;
        var samples = series.Samples;
        if (samples.Count == 0) return new StripChartSeriesCoverage(0, null, null);
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;
        for (var index = 0; index < samples.Count; index++)
        {
            min = Math.Min(min, samples[index].TimestampSeconds);
            max = Math.Max(max, samples[index].TimestampSeconds);
        }
        return new StripChartSeriesCoverage(samples.Count, min, max);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Bounds.Width < 120 ||
            Bounds.Height < 100)
        {
            return;
        }

        var frame =
            new Rect(
                0,
                0,
                Bounds.Width,
                Bounds.Height);

        context.DrawRectangle(
            FrameBrush,
            FramePen,
            frame);

        var paper =
            frame.Deflate(14);

        context.DrawRectangle(
            PaperBrush,
            PaperPen,
            paper);

        using var paperClip = context.PushClip(paper);
        var windowEnd = LatestTimeSeconds;
        var windowStart = windowEnd - TimeWindowSeconds;
        var range = GetEffectiveRange();
        // Keep a useful plot at minimum dimensions; suppress labels/legend before crowding the trace.
        var axes = ShowAxes && paper.Width >= 150 && paper.Height >= 105;
        var legend = ShowLegend && paper.Width >= 100 && paper.Height >= 100 && SeriesCount > 0;
        var right = axes ? 22 : 12;
        var bottom = 10 + (axes ? 18 : 0) + (legend ? 20 : 0);
        var plotHeight = paper.Height - 25 - bottom;
        var valueStep = StripChartAxes.NiceStep((range.Maximum - range.Minimum) /
            Math.Clamp(Math.Floor(plotHeight / 25), 1, 10));
        var valueTicks = ShowGrid || axes
            ? StripChartAxes.Ticks(range.Minimum, range.Maximum, valueStep, plotHeight, includeMinor: true)
            : Array.Empty<StripChartAxisTick>();
        valueStep = StripChartAxes.LabelStep(valueTicks, valueStep);
        var left = 16.0;
        if (axes)
        {
            var labelWidth = valueTicks.Where(t => t.IsMajor)
                .Select(t => Label(StripChartAxes.Format(t.Value, valueStep)).Width).DefaultIfEmpty(0).Max();
            left = Math.Clamp(labelWidth + 10, 60, Math.Max(60, paper.Width * .45));
        }
        var plot = new Rect(paper.Left + left, paper.Top + 25,
            paper.Width - left - right, paper.Height - 25 - bottom);
        if (plot.Width <= 0 || plot.Height <= 0) return;
        var span = windowEnd - windowStart;
        var step = StripChartAxes.TimeStep(span, plot.Width, AdaptiveGrid, MajorGridSeconds);
        if (double.IsFinite(span) && span > 0)
        {
            if (ShowGrid || axes)
                DrawPaperGrid(context, plot, windowStart, windowEnd, valueTicks, valueStep, step, axes);
            using (context.PushClip(plot))
                DrawTraces(context, plot, windowStart, windowEnd, range);
        }
        if (legend) DrawLegend(context, paper);
        DrawHeader(context, paper, step);
    }

    internal StripChartRenderDiagnostics GetRenderDiagnostics(
        double plotWidth, double renderScaling = 1)
    {
        var windowEnd =
            LatestTimeSeconds;

        var windowStart =
            windowEnd -
            TimeWindowSeconds;

        var sourceSampleCount = 0;
        var visibleSampleCount = 0;
        var selectedPointCount = 0;
        var estimatedSegmentCount = 0;
        var qualityBreakCount = 0;
        var uncertainPointCount = 0;
        var temporalBreakCount = 0;

        foreach (var series in TraceSeries)
        {
            if (!series.IsVisible)
            {
                continue;
            }

            sourceSampleCount +=
                series.Samples.Count;

            AnalyzeSeries(series.Samples, windowStart, windowEnd,
                StripChartDecimator.ColumnCount(plotWidth, renderScaling), MaximumGapSeconds, out var stats);
            visibleSampleCount += stats.VisibleSampleCount;
            selectedPointCount += stats.SelectedPointCount;
            estimatedSegmentCount += stats.EstimatedSegmentCount;
            qualityBreakCount += stats.QualityBreakCount;
            uncertainPointCount += stats.UncertainPointCount;
            temporalBreakCount += stats.TemporalBreakCount;
        }

        return new StripChartRenderDiagnostics(
            sourceSampleCount,
            visibleSampleCount,
            selectedPointCount,
            estimatedSegmentCount,
            qualityBreakCount,
            uncertainPointCount) { TemporalBreakCount = temporalBreakCount };
    }

    private static FormattedText Label(string text, double size = 9) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, HeaderBrush);

    private void DrawPaperGrid(DrawingContext context, Rect plot, double start, double end,
        IReadOnlyList<StripChartAxisTick> valueTicks, double valueStep, double step, bool axes)
    {
        var relative = TimeLabelMode == StripChartTimeLabelMode.Relative;
        var timeTicks = StripChartAxes.Ticks(relative ? start - end : start, relative ? 0 : end,
            step, plot.Width, includeMinor: true);
        var timeLabelStep = StripChartAxes.LabelStep(timeTicks, step);
        var lastRight = double.NegativeInfinity;
        string? lastLabel = null;
        foreach (var tick in timeTicks)
        {
            var x = plot.Left + tick.Fraction * plot.Width;
            if (ShowGrid) context.DrawLine(tick.IsMajor ? MajorGridPen : MinorGridPen,
                new Point(x, plot.Top), new Point(x, plot.Bottom));
            if (!axes || !tick.IsMajor) continue;
            var label = StripChartAxes.Format(tick.Value, timeLabelStep) + " s";
            var text = Label(label);
            var left = Math.Clamp(x - text.Width / 2, plot.Left - 15, Math.Max(plot.Left - 15, plot.Right + 15 - text.Width));
            if (label == lastLabel || left < lastRight + 5 || text.Width > plot.Width + 30) continue;
            context.DrawText(text, new Point(left, plot.Bottom + 3));
            lastLabel = label;
            lastRight = left + text.Width;
        }
        var previousY = double.PositiveInfinity;
        lastLabel = null;
        foreach (var tick in valueTicks)
        {
            var y = plot.Bottom - tick.Fraction * plot.Height;
            if (ShowGrid) context.DrawLine(tick.IsMajor ? MajorGridPen : MinorGridPen,
                new Point(plot.Left, y), new Point(plot.Right, y));
            if (!axes || !tick.IsMajor) continue;
            var label = StripChartAxes.Format(tick.Value, valueStep);
            var text = Label(label);
            if (label == lastLabel || previousY - y < text.Height + 2 || text.Width > plot.Left - 19) continue;
            context.DrawText(text, new Point(plot.Left - text.Width - 5, y - text.Height / 2));
            previousY = y;
            lastLabel = label;
        }
    }

    private void DrawLegend(DrawingContext context, Rect paper)
    {
        var x = paper.Left + 8;
        var y = paper.Bottom - 16;
        var right = paper.Right - 8;
        var visible = 0;
        foreach (var series in TraceSeries) if (series.IsVisible) visible++;
        var drawn = 0;
        foreach (var series in TraceSeries)
        {
            if (!series.IsVisible) continue;
            var text = Label(series.Name + (string.IsNullOrEmpty(series.Unit) ? "" : " [" + series.Unit + "]"));
            var width = 24 + text.Width;
            var reserve = visible - drawn > 1 ? Label("+" + (visible - drawn)).Width + 6 : 0;
            if (x + width + reserve > right) break;
            context.DrawLine(series.TracePen, new Point(x, y + 6), new Point(x + 13, y + 6));
            context.DrawText(text, new Point(x + 17, y));
            x += width;
            drawn++;
        }
        if (drawn < visible)
            context.DrawText(Label("+" + (visible - drawn)), new Point(x, y));
        else if (visible == 0)
            context.DrawText(Label("NO VISIBLE CHANNELS"), new Point(x, y));
    }

    private void DrawTraces(DrawingContext context, Rect plot, double windowStart, double windowEnd,
        (double Minimum, double Maximum) range)
    {
        var timeSpan = windowEnd - windowStart;
        var columns = StripChartDecimator.ColumnCount(
            plot.Width, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);
        foreach (var series in TraceSeries)
        {
            if (!series.IsVisible) continue;
            DrawSeries(context, plot, series, windowStart, windowEnd,
                timeSpan, range.Minimum, range.Maximum, columns, MaximumGapSeconds);
        }
    }

    private static void DrawSeries(
        DrawingContext context,
        Rect plot,
        SignalTraceSeries series,
        double windowStart,
        double windowEnd,
        double timeSpan,
        double minimum,
        double maximum,
        int columns, double? maximumGapSeconds)
    {
        SignalSample previous = default;
        Point previousPoint = default;
        StripChartDecimator.Walk(series.Samples, windowStart, windowEnd, columns,
            (sample, connect) =>
            {
                var point = MapPoint(plot, sample, windowStart, timeSpan, minimum, maximum);
                if (connect)
                {
                    context.DrawLine(
                        previous.Quality == SignalQuality.Uncertain || sample.Quality == SignalQuality.Uncertain
                            ? UncertainTracePen : series.TracePen,
                        previousPoint, point);
                }
                else
                {
                    // A singleton between dropouts must still be visible.
                    context.DrawEllipse(sample.Quality == SignalQuality.Uncertain
                        ? UncertainTraceBrush : series.TraceBrush, null, point, 1, 1);
                }
                previous = sample;
                previousPoint = point;
            }, maximumGapSeconds);
    }

    private static void AnalyzeSeries(IReadOnlyList<SignalSample> samples,
        double windowStart, double windowEnd, int columns, double? maximumGapSeconds,
        out StripChartRenderDiagnostics stats) =>
        stats = StripChartDecimator.Walk(samples, windowStart, windowEnd, columns,
            maximumGapSeconds: maximumGapSeconds);

    private void DrawHeader(
        DrawingContext context,
        Rect paper, double effectiveStep)
    {
        var title =
            new FormattedText(
                Title,
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                11,
                HeaderBrush);

        var statusText = string.Concat(
            IsRunning
                ? "RUN"
                : "PAUSE",
            " | WINDOW ",
            TimeWindowSeconds.ToString(
                "G8",
                CultureInfo.InvariantCulture),
            ShowGrid ? " s | GRID " : " s | GRID OFF ",
            ShowGrid ? (effectiveStep == MajorGridSeconds ? MajorGridSeconds.ToString("G8", CultureInfo.InvariantCulture)
                : StripChartAxes.Format(effectiveStep)) + " s" : "");

        var status =
            new FormattedText(
                statusText,
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                9,
                HeaderBrush);

        if (title.Width + status.Width + 24 > paper.Width)
            status = Label(IsRunning ? "RUN" : "PAUSE");
        var titleWidth = Math.Max(0, paper.Width - status.Width - 24);
        if (titleWidth > 0)
        {
            using var titleClip = context.PushClip(new Rect(paper.Left + 8, paper.Top + 3, titleWidth, 20));
            context.DrawText(title, new Point(paper.Left + 8, paper.Top + 5));
        }
        context.DrawText(
            status,
            new Point(
                paper.Right -
                status.Width -
                8,
                paper.Top + 6));
    }

    private static Point MapPoint(
        Rect plot,
        SignalSample sample,
        double windowStart,
        double timeSpan,
        double minimum,
        double maximum)
    {
        var xFraction =
            Math.Clamp(
                (sample.TimestampSeconds -
                 windowStart) /
                timeSpan,
                0,
                1);

        var yFraction = StripChartAxes.Fraction(sample.Value, minimum, maximum);

        return new Point(
            plot.Left +
            (plot.Width *
             xFraction),
            plot.Bottom -
            (plot.Height *
             yFraction));
    }
}
