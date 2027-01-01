using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Time labels in acquisition seconds, relative to the right edge, or host-anchored clock time.</summary>
public enum TrendTimeLabelMode { AcquisitionSeconds, Relative, Clock }

/// <summary>
/// Trend multicanale con griglia, legenda e cursore temporale.
/// </summary>
public sealed class TrendChart : TimeSeriesControlBase
{
    private static readonly IImmutableBrush FrameBrush =
        new ImmutableSolidColorBrush(Color.Parse("#080B0C"));
    private static readonly IImmutableBrush PlotBrush =
        new ImmutableSolidColorBrush(Color.Parse("#101719"));
    private static readonly IImmutableBrush TitleBrush =
        new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IImmutableBrush LabelBrush =
        new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));
    private static readonly IImmutableBrush LegendBrush =
        new ImmutableSolidColorBrush(Color.Parse("#D8DBD4"));
    private static readonly IImmutableBrush UncertainBrush =
        new ImmutableSolidColorBrush(Color.Parse("#E3C83B"));
    private static readonly IImmutableBrush BadBrush =
        new ImmutableSolidColorBrush(Color.Parse("#F14C4C"));
    private static readonly IImmutableBrush UnavailableBrush =
        new ImmutableSolidColorBrush(Color.Parse("#7B7F80"));

    private static readonly ImmutablePen FramePen =
        new(new ImmutableSolidColorBrush(Color.Parse("#111315")), 5);
    private static readonly ImmutablePen EdgePen =
        new(new ImmutableSolidColorBrush(Color.Parse("#7A8286")), 1);
    private static readonly ImmutablePen PlotPen =
        new(new ImmutableSolidColorBrush(Color.Parse("#35464B")), 1);
    private static readonly ImmutablePen MinorGridPen =
        new(new ImmutableSolidColorBrush(Color.Parse("#243236")), 1);
    private static readonly ImmutablePen MajorGridPen =
        new(new ImmutableSolidColorBrush(Color.Parse("#34474C")), 1);
    private static readonly ImmutablePen CursorPen =
        new(new ImmutableSolidColorBrush(Color.Parse("#F1F1DF")), 1);
    private static readonly ImmutablePen UncertainPen =
        new(UncertainBrush, 2);
    private static readonly ImmutablePen BadPen = new(BadBrush, 2);
    private static readonly ImmutablePen UnavailablePen = new(UnavailableBrush, 2);

    public static readonly StyledProperty<bool> ShowCursorProperty =
        AvaloniaProperty.Register<TrendChart, bool>(
            nameof(ShowCursor), true);

    public static readonly StyledProperty<double> CursorFractionProperty =
        AvaloniaProperty.Register<TrendChart, double>(
            nameof(CursorFraction),
            0.75,
            validate: value => value is >= 0 and <= 1);

    public static readonly StyledProperty<int> HorizontalGridDivisionsProperty =
        AvaloniaProperty.Register<TrendChart, int>(
            nameof(HorizontalGridDivisions),
            6,
            validate: value => value is >= 2 and <= 20);

    public static readonly StyledProperty<int> VerticalGridDivisionsProperty =
        AvaloniaProperty.Register<TrendChart, int>(
            nameof(VerticalGridDivisions),
            5,
            validate: value => value is >= 2 and <= 20);

    /// <summary>Maximum permitted interval between connected samples; null disables time-gap splitting.</summary>
    public static readonly StyledProperty<double?> MaximumGapSecondsProperty =
        AvaloniaProperty.Register<TrendChart, double?>(nameof(MaximumGapSeconds),
            validate: value => value is null || (double.IsFinite(value.Value) && value.Value > 0));

    /// <summary>Optional contraction delay in acquisition seconds; zero disables the hold.</summary>
    public static readonly StyledProperty<double> AutoScaleHoldSecondsProperty =
        AvaloniaProperty.Register<TrendChart, double>(nameof(AutoScaleHoldSeconds),
            validate: value => double.IsFinite(value) && value >= 0);

    /// <summary>Time presentation shared by the grid and cursor.</summary>
    public static readonly StyledProperty<TrendTimeLabelMode> TimeLabelModeProperty =
        AvaloniaProperty.Register<TrendChart, TrendTimeLabelMode>(nameof(TimeLabelMode),
            validate: value => value is TrendTimeLabelMode.AcquisitionSeconds or TrendTimeLabelMode.Relative or TrendTimeLabelMode.Clock);

    /// <summary>Host-supplied clock instant corresponding to acquisition timestamp zero.</summary>
    public static readonly StyledProperty<DateTimeOffset?> AcquisitionTimeOriginProperty =
        AvaloniaProperty.Register<TrendChart, DateTimeOffset?>(nameof(AcquisitionTimeOrigin));

    public static readonly DirectProperty<TrendChart, string> CursorReadoutProperty =
        AvaloniaProperty.RegisterDirect<TrendChart, string>(
            nameof(CursorReadout), control => control.CursorReadout);

    private readonly StripChartRangeHold _rangeHold = new();
    private readonly StringBuilder _cursorBuilder = new(256);
    private string _cursorReadout = "NO DATA";
    private bool _cursorReadoutDirty = true;
    private bool _cursorUpdateQueued;

    static TrendChart()
    {
        AffectsRender<TrendChart>(
            ShowCursorProperty,
            CursorFractionProperty,
            HorizontalGridDivisionsProperty,
            VerticalGridDivisionsProperty,
            MaximumGapSecondsProperty,
            AutoScaleHoldSecondsProperty, TimeLabelModeProperty, AcquisitionTimeOriginProperty);

        CursorFractionProperty.Changed.AddClassHandler<TrendChart>(
            (control, _) => control.MarkCursorReadoutDirty());

        TimeWindowSecondsProperty.Changed.AddClassHandler<TrendChart>(
            (control, _) => control.MarkCursorReadoutDirty());
        HorizontalGridDivisionsProperty.Changed.AddClassHandler<TrendChart>(
            (control, _) => control.MarkCursorReadoutDirty());
        TimeLabelModeProperty.Changed.AddClassHandler<TrendChart>(
            (control, _) => control.MarkCursorReadoutDirty());
        AcquisitionTimeOriginProperty.Changed.AddClassHandler<TrendChart>(
            (control, _) => control.MarkCursorReadoutDirty());
    }

    public bool ShowCursor
    {
        get => GetValue(ShowCursorProperty);
        set => SetValue(ShowCursorProperty, value);
    }

    public double CursorFraction
    {
        get => GetValue(CursorFractionProperty);
        set => SetValue(CursorFractionProperty, value);
    }

    public int HorizontalGridDivisions
    {
        get => GetValue(HorizontalGridDivisionsProperty);
        set => SetValue(HorizontalGridDivisionsProperty, value);
    }

    public int VerticalGridDivisions
    {
        get => GetValue(VerticalGridDivisionsProperty);
        set => SetValue(VerticalGridDivisionsProperty, value);
    }

    /// <summary>Gap threshold in acquisition seconds; null preserves legacy cadence-independent connectivity.</summary>
    public double? MaximumGapSeconds
    {
        get => GetValue(MaximumGapSecondsProperty);
        set => SetValue(MaximumGapSecondsProperty, value);
    }

    /// <summary>Optional acquisition-time hold before shrinking the visible vertical scale.</summary>
    public double AutoScaleHoldSeconds
    {
        get => GetValue(AutoScaleHoldSecondsProperty);
        set => SetValue(AutoScaleHoldSecondsProperty, value);
    }

    /// <summary>Effective vertical range of visible Good/Uncertain samples in the current window.</summary>
    public override (double Minimum, double Maximum) GetEffectiveRange()
    {
        if (!AutoScale) return StripChartAxes.Normalize(Minimum, Maximum);
        var end = LatestTimeSeconds;
        var start = end - TimeWindowSeconds;
        var target = StripChartAxes.WindowRange(TraceSeries, start, end, Minimum, Maximum, out var hasUsableSamples, MaximumGapSeconds);
        // An empty/invalid-only window is not a measurement; do not retain a stale measured range.
        if (!hasUsableSamples)
        {
            _rangeHold.Reset();
            return target;
        }
        return _rangeHold.Update(target, end, AutoScaleHoldSeconds);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MaximumGapSecondsProperty || change.Property == AutoScaleProperty || change.Property == MinimumProperty ||
            change.Property == MaximumProperty || change.Property == TimeWindowSecondsProperty ||
            change.Property == AutoScaleHoldSecondsProperty || change.Property == MaxSamplesPerSeriesProperty)
            _rangeHold?.Reset();
    }

    /// <summary>AcquisitionSeconds is the legacy default; Clock needs an explicit origin.</summary>
    public TrendTimeLabelMode TimeLabelMode
    {
        get => GetValue(TimeLabelModeProperty);
        set => SetValue(TimeLabelModeProperty, value);
    }

    /// <summary>Clock instant at acquisition second zero. No system-clock inference.</summary>
    public DateTimeOffset? AcquisitionTimeOrigin
    {
        get => GetValue(AcquisitionTimeOriginProperty);
        set => SetValue(AcquisitionTimeOriginProperty, value);
    }

    public string CursorReadout
    {
        get
        {
            EnsureCursorReadout();
            return _cursorReadout;
        }

        private set => SetAndRaise(
            CursorReadoutProperty,
            ref _cursorReadout,
            value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Bounds.Width < 120 || Bounds.Height < 100)
        {
            return;
        }

        var frame = new Rect(0, 0, Bounds.Width, Bounds.Height);
        using var frameClip = context.PushClip(frame);
        context.DrawRectangle(FrameBrush, FramePen, frame);
        context.DrawRectangle(null, EdgePen, frame.Deflate(5));
        var legend = BuildLegend(Bounds.Width, Bounds.Height);
        var plot = legend.Plot;

        context.DrawRectangle(PlotBrush, PlotPen, plot);

        var range = GetEffectiveRange();
        var windowEnd = LatestTimeSeconds;
        var windowStart = windowEnd - TimeWindowSeconds;

        if (ShowGrid)
        {
            DrawGrid(
                context,
                plot,
                range.Minimum,
                range.Maximum,
                windowStart,
                windowEnd);
        }

        using (context.PushClip(plot))
        {
            DrawSeries(context, plot, range.Minimum, range.Maximum, windowStart, windowEnd);
            if (ShowCursor)
            {
                var cursorX = plot.X + (plot.Width * CursorFraction);
                context.DrawLine(CursorPen, new Point(cursorX, plot.Top), new Point(cursorX, plot.Bottom));
            }
        }
        DrawLegend(context, legend);

        DrawTitle(context);
    }

    protected override void OnSeriesChanged()
    {
        _rangeHold.Reset();
        MarkCursorReadoutDirty();
    }

    protected override void OnSamplesChanged()
    {
        // ClearSamples resets the acquisition clock and every channel, not just the visible set.
        var empty = true;
        for (var index = 0; index < TraceSeries.Count; index++)
            if (TraceSeries[index].Samples.Count != 0) { empty = false; break; }
        if (empty) _rangeHold.Reset();
        MarkCursorReadoutDirty();
    }

    private void DrawTitle(DrawingContext context)
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            return;
        }

        using var clip = context.PushClip(new Rect(12, 5, Math.Max(0, Bounds.Width - 24), 22));
        context.DrawText(CreateText(Title, 12, TitleBrush), new Point(12, 8));
    }

    private void DrawGrid(
        DrawingContext context,
        Rect plot,
        double minimum,
        double maximum,
        double windowStart,
        double windowEnd)
    {
        var lastLabelRight = double.NegativeInfinity;
        for (var index = 0; index <= HorizontalGridDivisions; index++)
        {
            var fraction = index / (double)HorizontalGridDivisions;
            var x = plot.Left + (plot.Width * fraction);

            context.DrawLine(
                index is 0 || index == HorizontalGridDivisions
                    ? MajorGridPen
                    : MinorGridPen,
                new Point(x, plot.Top),
                new Point(x, plot.Bottom));

            var seconds = InterpolateValue(windowStart, windowEnd, fraction);
            var label = CreateText(FormatTime(seconds, windowEnd, false), 9, LabelBrush);
            var left = Math.Clamp(x - label.Width / 2, 6, Math.Max(6, Bounds.Width - 6 - label.Width));
            if (left >= lastLabelRight + 3 && label.Width <= Bounds.Width - 12)
            {
                using var clip = context.PushClip(new Rect(6, plot.Bottom + 3, Bounds.Width - 12, 20));
                context.DrawText(label, new Point(left, plot.Bottom + 5));
                lastLabelRight = left + label.Width;
            }
        }

        for (var index = 0; index <= VerticalGridDivisions; index++)
        {
            var fraction = index / (double)VerticalGridDivisions;
            var y = plot.Bottom - (plot.Height * fraction);

            context.DrawLine(
                index is 0 || index == VerticalGridDivisions
                    ? MajorGridPen
                    : MinorGridPen,
                new Point(plot.Left, y),
                new Point(plot.Right, y));

            var value = InterpolateValue(minimum, maximum, fraction);

            var label = CreateText(
                value.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture),
                9,
                LabelBrush);

            using var clip = context.PushClip(new Rect(5, plot.Top - 8, plot.Left - 9, plot.Height + 16));
            context.DrawText(label, new Point(plot.Left - label.Width - 7, y - label.Height / 2));
        }
    }

    // The diagnostic/test path and the renderer walk the same bounded history.
    // Acquisition order is preserved; no sorting, copying or mutation.
    internal StripChartRenderDiagnostics WalkSeries(
        SignalTraceSeries series, double windowStart, double windowEnd,
        double plotWidth, double renderScaling,
        Action<SignalSample, bool>? visit = null,
        Action<SignalSample>? visitQualityBreak = null,
        Action<SignalSample, SignalSample>? drawSegment = null)
        => StripChartDecimator.Walk(series.Samples, windowStart, windowEnd,
            StripChartDecimator.ColumnCount(plotWidth, renderScaling), visit,
            MaximumGapSeconds, visitQualityBreak, series.InterpolationMode, drawSegment);

    private void DrawSeries(
        DrawingContext context,
        Rect plot,
        double minimum,
        double maximum,
        double windowStart,
        double windowEnd)
    {
        var renderScaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        foreach (var series in TraceSeries)
        {
            if (!series.IsVisible) continue;

            WalkSeries(series, windowStart, windowEnd, plot.Width, renderScaling,
                (sample, connect) =>
                {
                    var point = MapPoint(plot, minimum, maximum, windowStart, windowEnd, sample);
                    // Preserve visible singleton runs and uncertain-point indication.
                    // Continuous Good runs do not need a dot at every retained vertex.
                    var brush = sample.Quality == SignalQuality.Uncertain ? UncertainBrush : series.TraceBrush;
                    if (sample.Value < minimum || sample.Value > maximum)
                        DrawOverflow(context, plot, point.X, sample.Value > maximum,
                            sample.Quality == SignalQuality.Uncertain ? UncertainPen : series.TracePen);
                    else if (!connect || sample.Quality == SignalQuality.Uncertain)
                        DrawSamplePoint(context, point, brush);
                },
                sample =>
                {
                    // Invalid values cannot be mapped to a finite drawing point.
                    // Legacy Bad/Unavailable markers remain disconnected from the trace.
                    if (double.IsFinite(sample.Value))
                    {
                        var point = MapPoint(plot, minimum, maximum, windowStart, windowEnd, sample);
                        var brush = GetPointBrush(sample.Quality);
                        if (sample.Value < minimum || sample.Value > maximum)
                            DrawOverflow(context, plot, point.X, sample.Value > maximum,
                                sample.Quality == SignalQuality.Bad ? BadPen : UnavailablePen);
                        else DrawSamplePoint(context, point, brush);
                    }
                },
                (a, b) =>
                {
                    if (TryClipSegment(plot, minimum, maximum, a, b,
                        MapPoint(plot, minimum, maximum, windowStart, windowEnd, a),
                        MapPoint(plot, minimum, maximum, windowStart, windowEnd, b), out var from, out var to))
                        context.DrawLine(a.Quality == SignalQuality.Uncertain || b.Quality == SignalQuality.Uncertain
                            ? UncertainPen : series.TracePen, from, to);
                });
        }
    }

    private static void DrawSamplePoint(
        DrawingContext context,
        Point point,
        IBrush brush) =>
        context.DrawEllipse(
            brush,
            null,
            point,
            2.4,
            2.4);

    // Actual measured widths determine row wrapping before the plot is allocated.
    internal readonly record struct LegendEntry(SignalTraceSeries Series, string Text, Rect Bounds);
    internal sealed record LegendLayout(Rect Plot, IReadOnlyList<LegendEntry> Entries, int HiddenCount, Rect OverflowBounds);

    internal LegendLayout BuildLegend(double width, double height, Func<string, double>? measure = null)
    {
        measure ??= text => CreateText(text, 9, LegendBrush).Width;
        const double left = 58, top = 30, rowHeight = 16;
        var plotWidth = Math.Max(20, width - 76);
        var maxRows = Math.Max(0, (int)Math.Floor((height - top - 20 - 34) / rowHeight));
        var visible = 0;
        var entries = new List<LegendEntry>();
        var row = 0;
        var x = 0.0;
        if (ShowLegend)
        {
            foreach (var series in TraceSeries)
            {
                if (!series.IsVisible) continue;
                visible++;
                if (row >= maxRows) continue;
                var text = string.IsNullOrWhiteSpace(series.Unit) ? series.Name : $"{series.Name} [{series.Unit}]";
                var itemWidth = Math.Min(plotWidth, 36 + measure(text));
                if (x > 0 && x + itemWidth > plotWidth) { row++; x = 0; }
                if (row >= maxRows) continue;
                entries.Add(new(series, text, new Rect(x, row * rowHeight, itemWidth, rowHeight)));
                x += itemWidth;
            }
        }
        var hidden = visible - entries.Count;
        Rect overflow = default;
        if (hidden > 0 && maxRows > 0)
        {
            // Make room for a measured +N indicator, removing trailing items only.
            while (true)
            {
                var last = entries.Count == 0 ? default : entries[^1].Bounds;
                var markerWidth = Math.Min(plotWidth, measure($"+{hidden}") + 6);
                var markerX = entries.Count == 0 ? 0 : last.Right;
                var markerY = entries.Count == 0 ? 0 : last.Y;
                if (markerX + markerWidth > plotWidth) { markerX = 0; markerY += rowHeight; }
                if (markerY < maxRows * rowHeight)
                {
                    overflow = new Rect(markerX, markerY, markerWidth, rowHeight);
                    break;
                }
                entries.RemoveAt(entries.Count - 1);
                hidden++;
            }
        }
        var usedRows = entries.Count == 0 ? 0 : (int)(entries[^1].Bounds.Bottom / rowHeight);
        if (overflow.Height > 0) usedRows = Math.Max(usedRows, (int)(overflow.Bottom / rowHeight));
        var bottomReserve = usedRows == 0 ? 22 : 34 + usedRows * rowHeight;
        var plot = new Rect(left, top, plotWidth, Math.Max(20, height - top - bottomReserve));
        var origin = new Point(plot.Left, plot.Bottom + 26);
        for (var i = 0; i < entries.Count; i++)
        {
            var item = entries[i];
            entries[i] = item with { Bounds = new Rect(item.Bounds.X + origin.X, item.Bounds.Y + origin.Y, item.Bounds.Width, item.Bounds.Height) };
        }
        if (overflow.Height > 0)
            overflow = new Rect(overflow.X + origin.X, overflow.Y + origin.Y, overflow.Width, overflow.Height);
        return new(plot, entries, hidden, overflow);
    }

    private static void DrawLegend(DrawingContext context, LegendLayout layout)
    {
        foreach (var entry in layout.Entries)
        {
            using var clip = context.PushClip(entry.Bounds);
            var x = entry.Bounds.X; var y = entry.Bounds.Y;
            context.DrawLine(entry.Series.TracePen, new Point(x, y + 6), new Point(x + 18, y + 6));
            var textWidth = Math.Max(0, entry.Bounds.Width - 28);
            var label = CreateText(entry.Text, 9, LegendBrush);
            if (label.Width > textWidth)
            {
                var ellipsis = CreateText("…", 9, LegendBrush);
                var available = Math.Max(0, textWidth - ellipsis.Width);
                using (context.PushClip(new Rect(x + 24, y, available, entry.Bounds.Height)))
                    context.DrawText(label, new Point(x + 24, y));
                if (textWidth >= ellipsis.Width)
                    context.DrawText(ellipsis, new Point(x + 24 + available, y));
            }
            else context.DrawText(label, new Point(x + 24, y));
        }
        if (layout.OverflowBounds.Height > 0)
        {
            using var clip = context.PushClip(layout.OverflowBounds);
            context.DrawText(CreateText($"+{layout.HiddenCount}", 9, LegendBrush), new Point(layout.OverflowBounds.X, layout.OverflowBounds.Y));
        }
    }

    // Clipped segment endpoints use the actual value intersection, not a flat
    // line along the boundary between two out-of-range observations.
    internal static bool TryClipSegment(Rect plot, double minimum, double maximum,
        SignalSample a, SignalSample b, Point pointA, Point pointB, out Point from, out Point to)
    {
        from = pointA; to = pointB;
        if ((a.Value < minimum && b.Value < minimum) || (a.Value > maximum && b.Value > maximum)) return false;
        if (a.Value < minimum || a.Value > maximum) from = Boundary(a.Value < minimum ? minimum : maximum);
        if (b.Value < minimum || b.Value > maximum) to = Boundary(b.Value < minimum ? minimum : maximum);
        return true;

        Point Boundary(double value)
        {
            var fraction = a.Value <= b.Value
                ? StripChartAxes.Fraction(value, a.Value, b.Value)
                : 1 - StripChartAxes.Fraction(value, b.Value, a.Value);
            return new Point(InterpolateValue(pointA.X, pointB.X, fraction), value == minimum ? plot.Bottom : plot.Top);
        }
    }

    private static void DrawOverflow(DrawingContext context, Rect plot, double x, bool above, IPen pen)
    {
        // Inward chevron, clipped to plot. No connection between overflow markers.
        var y = above ? plot.Top + 1 : plot.Bottom - 1;
        var baseY = y + (above ? 5 : -5);
        x = Math.Clamp(x, plot.Left + 3, plot.Right - 3);
        context.DrawLine(pen, new Point(x - 3, baseY), new Point(x, y));
        context.DrawLine(pen, new Point(x, y), new Point(x + 3, baseY));
    }

    internal string FormatTime(double seconds, double windowEnd, bool cursor)
    {
        if (TimeLabelMode == TrendTimeLabelMode.Clock && AcquisitionTimeOrigin is { } origin && double.IsFinite(seconds))
        {
            try
            {
                var time = origin.AddSeconds(seconds);
                var clock = TimeWindowSeconds / HorizontalGridDivisions < .001 ? "HH:mm:ss.fffffff" : "HH:mm:ss.fff";
                return time.ToString(cursor ? "yyyy-MM-dd " + clock + " zzz" : clock, CultureInfo.InvariantCulture);
            }
            catch (ArgumentOutOfRangeException) { /* Explicit acquisition-seconds fallback. */ }
        }
        var value = TimeLabelMode == TrendTimeLabelMode.Relative ? seconds - windowEnd : seconds;
        var step = TimeWindowSeconds / HorizontalGridDivisions;
        return (step >= .1 ? value.ToString("0.0", CultureInfo.InvariantCulture)
            : StripChartAxes.Format(value, step)) + " s";
    }

    internal static SignalSample? NearestVisibleSample(IReadOnlyList<SignalSample> samples,
        double start, double end, double cursorTime)
    {
        SignalSample? nearest = null;
        var best = double.PositiveInfinity;
        for (var i = 0; i < samples.Count; i++)
        {
            var candidate = samples[i];
            if (!double.IsFinite(candidate.TimestampSeconds) || candidate.TimestampSeconds < start || candidate.TimestampSeconds > end) continue;
            var distance = Math.Abs(candidate.TimestampSeconds - cursorTime);
            if (nearest is not null && distance >= best) continue;
            nearest = candidate; best = distance;
        }
        return nearest;
    }

    private void MarkCursorReadoutDirty()
    {
        // Until the first read (including a binding's initial read), stay lazy.
        if (_cursorReadoutDirty) return;
        _cursorReadoutDirty = true;
        if (_cursorUpdateQueued) return;
        _cursorUpdateQueued = true;
        Dispatcher.Post(FlushCursorReadout);
    }

    private void FlushCursorReadout()
    {
        _cursorUpdateQueued = false;
        EnsureCursorReadout();
    }

    private void EnsureCursorReadout()
    {
        if (!_cursorReadoutDirty)
        {
            return;
        }

        _cursorReadoutDirty = false;

        if (TraceSeries.Count == 0)
        {
            CursorReadout = "NO DATA";
            return;
        }

        var hasSamples = false;
        var windowEnd = LatestTimeSeconds;
        var windowStart = windowEnd - TimeWindowSeconds;
        var cursorTime = InterpolateValue(windowStart, windowEnd, CursorFraction);

        _cursorBuilder.Clear();
        _cursorBuilder.Append(FormatTime(cursorTime, windowEnd, true));

        foreach (var series in TraceSeries)
        {
            if (!series.IsVisible) continue;
            var selected = NearestVisibleSample(series.Samples, windowStart, windowEnd, cursorTime);
            _cursorBuilder.Append(" | ");
            _cursorBuilder.Append(series.Name);
            _cursorBuilder.Append(": ");
            if (selected is not { } nearest)
            {
                _cursorBuilder.Append("NO DATA");
                continue;
            }
            hasSamples = true;
            _cursorBuilder.Append(
                nearest.Value.ToString(
                    "0.###",
                    CultureInfo.InvariantCulture));

            if (!string.IsNullOrWhiteSpace(series.Unit))
            {
                _cursorBuilder.Append(' ');
                _cursorBuilder.Append(series.Unit);
            }

            _cursorBuilder.Append(" [");
            _cursorBuilder.Append(
                (nearest.Quality is SignalQuality.Good or SignalQuality.Uncertain or SignalQuality.Bad
                    ? nearest.Quality : SignalQuality.Unavailable).ToString().ToUpperInvariant());
            _cursorBuilder.Append(']');
        }

        CursorReadout = hasSamples
            ? _cursorBuilder.ToString()
            : "NO DATA";
    }

    private static IBrush GetPointBrush(
        SignalQuality quality) =>
        quality switch
        {
            SignalQuality.Bad => BadBrush,
            SignalQuality.Unavailable => UnavailableBrush,
            SignalQuality.Uncertain => UncertainBrush,
            _ => UnavailableBrush
        };

    private static Point MapPoint(
        Rect plot,
        double minimum,
        double maximum,
        double windowStart,
        double windowEnd,
        SignalSample sample)
    {
        var xFraction = windowEnd > windowStart && double.IsFinite(windowStart) && double.IsFinite(windowEnd)
            ? StripChartAxes.Fraction(sample.TimestampSeconds, windowStart, windowEnd) : 1;
        var yFraction = StripChartAxes.Fraction(sample.Value, minimum, maximum);

        return new Point(
            plot.Left + (plot.Width * xFraction),
            plot.Bottom - (plot.Height * yFraction));
    }

    // Weighted interpolation avoids overflow when both finite endpoints span more than double.MaxValue.
    internal static double InterpolateValue(double minimum, double maximum, double fraction)
        => fraction == 0 ? minimum : fraction == 1 ? maximum : double.IsFinite(maximum - minimum)
            ? minimum + (maximum - minimum) * fraction
            : minimum * (1 - fraction) + maximum * fraction;

    private static FormattedText CreateText(
        string text,
        double size,
        IBrush brush) =>
        new(
            text,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            size,
            brush);
}
