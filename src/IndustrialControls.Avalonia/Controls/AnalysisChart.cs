using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Offline analog analysis with independent vertical scales and a common closed time window.</summary>
public sealed partial class AnalysisChart : Control
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<AnalysisChart, string>(nameof(Title), "PROCESS SIGNAL ANALYZER");
    public static readonly StyledProperty<AnalysisChartData> DataProperty = AvaloniaProperty.Register<AnalysisChart, AnalysisChartData>(nameof(Data), AnalysisChartData.Empty, validate: v => v is not null);
    public static readonly StyledProperty<AnalysisChartWindow> WindowProperty = AvaloniaProperty.Register<AnalysisChart, AnalysisChartWindow>(nameof(Window), new(0, 60_000_000), validate: v => v.IsValid);
    public static readonly StyledProperty<bool> ShowGridProperty = AvaloniaProperty.Register<AnalysisChart, bool>(nameof(ShowGrid), true);
    public static readonly StyledProperty<bool> ShowOverviewProperty = AvaloniaProperty.Register<AnalysisChart, bool>(nameof(ShowOverview), true);
    public static readonly StyledProperty<bool> IsNavigationEnabledProperty = AvaloniaProperty.Register<AnalysisChart, bool>(nameof(IsNavigationEnabled));
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public AnalysisChartData Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public AnalysisChartWindow Window { get => GetValue(WindowProperty); set => SetValue(WindowProperty, value); }
    public bool ShowGrid { get => GetValue(ShowGridProperty); set => SetValue(ShowGridProperty, value); }
    public bool ShowOverview { get => GetValue(ShowOverviewProperty); set => SetValue(ShowOverviewProperty, value); }
    public bool IsNavigationEnabled { get => GetValue(IsNavigationEnabledProperty); set => SetValue(IsNavigationEnabledProperty, value); }

    private static IImmutableBrush Brush(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IImmutableBrush Frame = Brush("#303436"), Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"), Selection = Brush("#40555D");
    private static readonly ImmutablePen Outer = new(Brush("#151719"), 4), Rim = new(Brush("#969DA1"), 1), Grid = new(Brush("#555D60"), 1), Uncertain = new(Brush("#E3C83B"), 1), Gap = new(Brush("#A8ADA8"), 1), Bad = new(Brush("#F3A19A"), 1);
    private static readonly ImmutablePen[] Traces = [new(Brush("#58D46C"), 1.4), new(Brush("#57A8E8"), 1.4), new(Brush("#D0B060"), 1.4), new(Brush("#D6A0DE"), 1.4)];
    private AnalysisChartData? _cachedData, _overviewData;
    private AnalysisChartWindow _cachedWindow;
    private int _cachedColumns, _overviewColumns;
    private AnalysisPlotPlan[] _plans = [];
    private AnalysisPlotPlan? _overview;

    static AnalysisChart()
    {
        AffectsRender<AnalysisChart>(TitleProperty, DataProperty, WindowProperty, ShowGridProperty, ShowOverviewProperty, IsNavigationEnabledProperty, CursorsProperty);
        CursorsProperty.Changed.AddClassHandler<AnalysisChart>((c, _) => { c.RefreshMeasurements(); c.UpdateMetadata(); });
        AffectsMeasure<AnalysisChart>(DataProperty, ShowOverviewProperty);
        DataProperty.Changed.AddClassHandler<AnalysisChart>((c, _) => { c._cachedData = c._overviewData = null; c._plans = []; c._overview = null; c.RefreshMeasurements(); c.UpdateMetadata(); });
        WindowProperty.Changed.AddClassHandler<AnalysisChart>((c, _) => { c._cachedData = null; c._plans = []; c.RefreshMeasurements(); c.UpdateMetadata(); });
        TitleProperty.Changed.AddClassHandler<AnalysisChart>((c, _) => c.UpdateMetadata());
        IsNavigationEnabledProperty.Changed.AddClassHandler<AnalysisChart>((c, _) => { c.SetCurrentValue(FocusableProperty, c.IsNavigationEnabled); c.UpdateMetadata(); });
    }

    public AnalysisChart() { Focusable = false; RefreshMeasurements(); UpdateMetadata(); }
    private void UpdateMetadata() => IndustrialAutomationMetadata.Apply(this, Title,
        $"{Data.Channels.Count} channels, {Data.SampleCount} samples; independent scales; closed window {StateTimelinePresentation.Seconds(Window.StartMicroseconds)} to {StateTimelinePresentation.Seconds(Window.EndMicroseconds)}; " +
        string.Join("; ", Data.Channels.Select(c => $"{c.Label} [{c.Unit}]")) + (IsNavigationEnabled ? "; Ctrl+wheel zoom; Shift+wheel pan; Home fit; overview click centers window; click A, Shift+click B, A/B selects active cursor; arrows move; Escape clears; " + Measurements.Summary : ""), "AnalysisChart");

    /// <summary>Explicit viewport; both endpoints are included in visible sample queries.</summary>
    public void SetWindow(long startMicroseconds, long endMicroseconds)
    {
        var window = new AnalysisChartWindow(startMicroseconds, endMicroseconds);
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(endMicroseconds));
        SetCurrentValue(WindowProperty, window);
    }
    public void FitData() => SetCurrentValue(WindowProperty, AnalysisPlotPlan.Extent(Data));
    public void Zoom(double factor, double anchorFraction = .5) => Navigate(AnalysisChartWindow.FromGeometry(StateTimelineNavigation.Zoom(Window.Geometry, factor, anchorFraction)));
    public void Pan(long offsetMicroseconds) => Navigate(AnalysisChartWindow.FromGeometry(StateTimelineNavigation.Pan(Window.Geometry, offsetMicroseconds)));
    private void Navigate(AnalysisChartWindow proposed) => SetCurrentValue(WindowProperty, AnalysisPlotPlan.ClampToExtent(proposed, AnalysisPlotPlan.Extent(Data)));
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(800, availableSize.Width), Math.Min(76 + (ShowOverview ? 62 : 0) + Math.Max(1, Data.Channels.Count) * 112.0, availableSize.Height));
    private Rect PlotRect() => new(Math.Min(106, Bounds.Width * .28), 30, Math.Max(0, Bounds.Width - Math.Min(106, Bounds.Width * .28) - 14), Math.Max(0, Bounds.Height - 58 - (ShowOverview ? 62 : 0)));
    private Rect OverviewRect() => new(12, Math.Max(0, Bounds.Height - 48), Math.Max(0, Bounds.Width - 24), 34);
    private int Columns(double width) => (int)Math.Clamp(Math.Ceiling(width * (TopLevel.GetTopLevel(this)?.RenderScaling ?? 1)), 1, 4096);
    internal IReadOnlyList<AnalysisPlotPlan> GetPlans(int columns)
    {
        if (ReferenceEquals(_cachedData, Data) && _cachedWindow == Window && _cachedColumns == columns) return _plans;
        _plans = Data.Channels.Select(c => AnalysisPlotPlan.Create(c, Window, columns)).ToArray();
        _cachedData = Data; _cachedWindow = Window; _cachedColumns = columns;
        return _plans;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (!double.IsFinite(Bounds.Width) || !double.IsFinite(Bounds.Height) || Bounds.Width < 24 || Bounds.Height < 24) return;
        using var outer = context.PushClip(new Rect(Bounds.Size));
        context.DrawRectangle(Frame, Outer, new Rect(2, 2, Bounds.Width - 4, Bounds.Height - 4), 3, 3);
        Label(context, Title, new Rect(12, 7, Bounds.Width - 24, 19), 12, Text);
        var plot = PlotRect();
        if (plot.Width < 12 || plot.Height < 20) return;
        if (Data.Channels.Count == 0) { Label(context, "NO CHANNELS", plot, 11, Muted); return; }
        double height = plot.Height / Data.Channels.Count;
        // Never silently overlay incompatible scales. If lanes cannot fit, request more space.
        if (height < 60) { Label(context, "INCREASE HEIGHT / TOO MANY CHANNELS", plot, 10, Muted); return; }
        GetPlans(Columns(plot.Width));
        if (_plans.Any(p => p.Dense))
        {
            context.DrawRectangle(Frame, null, new Rect(9, 6, Bounds.Width - 18, 21));
            Label(context, "* DENSE EXTREMA / " + Title, new Rect(12, 7, Bounds.Width - 24, 19), 12, Text);
        }
        var ticks = StateTimelinePresentation.TickOffsets(Window.Geometry, (int)Math.Clamp(plot.Width / 90, 1, 12));
        for (int i = 0; i < _plans.Length; i++)
        {
            var lane = new Rect(plot.X, plot.Y + i * height, plot.Width, height - 3);
            var channel = Data.Channels[i]; var pen = Traces[i % Traces.Length]; var plan = _plans[i];
            context.DrawRectangle(Interior, Rim, lane);
            double labelWidth = plot.X - 15;
            var caption = $"{channel.Label} [{channel.Unit}]" + (plan.Dense ? " *" : "");
            if (plan.Range.HasUsableSamples)
            {
                double min = channel.Samples[plan.Range.MinimumIndex].Value, max = channel.Samples[plan.Range.MaximumIndex].Value;
                Label(context, caption, new Rect(12, min == max ? lane.Y : lane.Center.Y - 8, labelWidth, 16), 9, pen.Brush!);
                if (min == max)
                    ScaleLabel(context, min, new Rect(12, lane.Center.Y - 7, labelWidth, 14));
                else
                {
                    ScaleLabel(context, max, new Rect(12, lane.Y, labelWidth, 14));
                    ScaleLabel(context, min, new Rect(12, lane.Bottom - 14, labelWidth, 14));
                }
            }
            else Label(context, caption, new Rect(12, lane.Center.Y - 8, labelWidth, 16), 9, pen.Brush!);
            if (ShowGrid)
            {
                foreach (var t in ticks) { var x = lane.X + (double)(t / Window.DurationMicroseconds) * lane.Width; context.DrawLine(Grid, new Point(x, lane.Top), new Point(x, lane.Bottom)); }
                context.DrawLine(Grid, new Point(lane.Left, lane.Center.Y), new Point(lane.Right, lane.Center.Y));
            }
            DrawTrace(context, channel, plan, Window, lane, pen);
        }
        DrawCursors(context, plot, height);
        double previousLeft = plot.Right + 1;
        for (int i = ticks.Count - 1; i >= 0; i--)
        {
            var t = ticks[i]; var x = plot.X + (double)(t / Window.DurationMicroseconds) * plot.Width;
            var label = Format(StateTimelinePresentation.Seconds(Window.StartMicroseconds + t), 9, Muted);
            if (label.Width > plot.Width) continue;
            var left = Math.Clamp(x - label.Width / 2, plot.Left, plot.Right - label.Width);
            if (left + label.Width + 5 > previousLeft && i != ticks.Count - 1) continue;
            context.DrawText(label, new Point(left, plot.Bottom + 3)); previousLeft = left;
        }
        if (ShowOverview) DrawOverview(context);
    }

    private static void DrawTrace(DrawingContext context, AnalysisChannelSnapshot channel, AnalysisPlotPlan plan, AnalysisChartWindow window, Rect lane, ImmutablePen pen)
    {
        using var clip = context.PushClip(lane);
        if (!plan.Range.HasUsableSamples) { Label(context, plan.Range.SampleCount == 0 ? "NO SAMPLES" : "NO USABLE SAMPLES", lane, 10, Muted); }
        double min = plan.Range.HasUsableSamples ? channel.Samples[plan.Range.MinimumIndex].Value : 0;
        double max = plan.Range.HasUsableSamples ? channel.Samples[plan.Range.MaximumIndex].Value : 0;
        Point Position(int index) => new(lane.X + StateTimelinePresentation.Fraction(channel.Samples[index].TimestampMicroseconds, window.Geometry) * lane.Width,
            lane.Bottom - 7 - AnalysisPlotPlan.ValueFraction(channel.Samples[index].Value, min, max) * Math.Max(0, lane.Height - 14));
        AnalysisPlotBucket? previous = null;
        Span<int> indices = stackalloc int[4];
        foreach (var bucket in plan.Buckets)
        {
            var s = bucket.Summary;
            bool uncertain = (s.Qualities & AnalysisQualityMask.Uncertain) != 0;
            bool invalid = (s.Qualities & (AnalysisQualityMask.Bad | AnalysisQualityMask.Unavailable)) != 0;
            var trace = uncertain ? Uncertain : pen;
            if (s.HasDiscontinuity || invalid || uncertain)
            {
                double a = lane.X + bucket.Left * lane.Width, b = lane.X + bucket.Right * lane.Width;
                context.DrawLine((s.Qualities & AnalysisQualityMask.Bad) != 0 ? Bad : invalid || s.HasDiscontinuity ? Gap : Uncertain,
                    new Point(a, lane.Top + 2), new Point(Math.Min(lane.Right, Math.Max(a + 2, b)), lane.Top + 2));
            }
            int count = AnalysisPlotPlan.CopyIndices(s, indices);
            if (count == 0) { previous = null; continue; }
            if (previous is { } p && AnalysisPlotPlan.CanConnect(p, bucket))
                context.DrawLine(uncertain || (p.Summary.Qualities & AnalysisQualityMask.Uncertain) != 0 ? Uncertain : pen, Position(p.Summary.LastUsableIndex), Position(indices[0]));
            for (int j = 0; j < count; j++)
            {
                var point = Position(indices[j]);
                if (j > 0 && !s.HasDiscontinuity) context.DrawLine(trace, Position(indices[j - 1]), point);
                context.DrawEllipse(trace.Brush, null, point, 1.25, 1.25);
            }
            previous = bucket;
        }
    }

    private void DrawOverview(DrawingContext context)
    {
        var area = OverviewRect(); if (area.Width < 12 || area.Height < 12) return;
        var extent = AnalysisPlotPlan.Extent(Data); var channel = Data.Channels.FirstOrDefault(c => c.Samples.Count > 0);
        context.DrawRectangle(Interior, Rim, area);
        if (channel is null) { Label(context, "NO OVERVIEW DATA", area, 9, Muted); return; }
        int columns = Columns(area.Width);
        if (!ReferenceEquals(_overviewData, Data) || _overviewColumns != columns || _overview is null)
        { _overview = AnalysisPlotPlan.Create(channel, extent, columns); _overviewData = Data; _overviewColumns = columns; }
        Label(context, "OVERVIEW: " + channel.Label + (IsNavigationEnabled ? " / CLICK TO CENTER" : ""), new Rect(area.X, area.Y - 13, area.Width, 13), 9, Muted);
        var left = area.X + StateTimelinePresentation.Fraction(Window.StartMicroseconds, extent.Geometry) * area.Width;
        var right = area.X + StateTimelinePresentation.Fraction(Window.EndMicroseconds, extent.Geometry) * area.Width;
        if (right > left) context.DrawRectangle(Selection, Rim, new Rect(left, area.Y + 1, right - left, area.Height - 2));
        DrawTrace(context, channel, _overview!, extent, area, Traces[0]);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled || !e.Properties.IsLeftButtonPressed || Data.SampleCount == 0) return;
        var point = e.GetPosition(this);
        if (TryPlaceCursor(point, e.KeyModifiers)) { e.Handled = true; return; }
        if (!ShowOverview || e.KeyModifiers != KeyModifiers.None) return;
        var area = OverviewRect();
        if (area.Width < 12 || !area.Contains(point)) return;
        Focus(); var extent = AnalysisPlotPlan.Extent(Data);
        decimal center = extent.StartMicroseconds + extent.DurationMicroseconds * (decimal)Math.Clamp((point.X - area.X) / area.Width, 0, 1);
        Navigate(AnalysisChartWindow.FromGeometry(StateTimelineNavigation.Fit(center - Window.DurationMicroseconds / 2, Window.DurationMicroseconds))); e.Handled = true;
    }
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled || Data.SampleCount == 0 || !double.IsFinite(e.Delta.Y) || e.Delta.Y == 0) return;
        var plot = PlotRect(); var point = e.GetPosition(this); if (plot.Width < 12 || !plot.Contains(point)) return;
        if (e.KeyModifiers == KeyModifiers.Control) Zoom(e.Delta.Y > 0 ? .8 : 1.25, Math.Clamp((point.X - plot.X) / plot.Width, 0, 1));
        else if (e.KeyModifiers == KeyModifiers.Shift) Navigate(AnalysisChartWindow.FromGeometry(StateTimelineNavigation.Pan(Window.Geometry, Window.DurationMicroseconds * (e.Delta.Y > 0 ? -.1m : .1m))));
        else return;
        e.Handled = true;
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled || Data.SampleCount == 0) { base.OnKeyDown(e); return; }
        if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Home) FitData();
        else if (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.Up or Key.Down) Zoom(e.Key == Key.Up ? .8 : 1.25);
        else if (e.KeyModifiers == KeyModifiers.Shift && e.Key is Key.Left or Key.Right) Navigate(AnalysisChartWindow.FromGeometry(StateTimelineNavigation.Pan(Window.Geometry, Window.DurationMicroseconds * (e.Key == Key.Left ? -.1m : .1m))));
        else if (!TryCursorKey(e)) { base.OnKeyDown(e); return; }
        e.Handled = true;
    }
    private static void ScaleLabel(DrawingContext context, double value, Rect area)
    {
        var exact = value.ToString("G", CultureInfo.InvariantCulture);
        if (Format(exact, 9, Muted).Width <= area.Width) Label(context, exact, area, 9, Muted);
        else
        {
            // Never clip a numeric prefix and misrepresent the scale. Approximation is explicit.
            var abbreviated = "~" + value.ToString("G4", CultureInfo.InvariantCulture);
            Label(context, Format(abbreviated, 9, Muted).Width <= area.Width ? abbreviated : "SCALE", area, 9, Muted);
        }
    }
    private static FormattedText Format(string? text, double size, IBrush brush) => new(text ?? string.Empty, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
    private static void Label(DrawingContext context, string? text, Rect area, double size, IBrush brush)
    {
        if (area.Width < 4 || area.Height < 10 || string.IsNullOrEmpty(text)) return;
        var formatted = Format(text, size, brush); if (formatted.Height > area.Height) return;
        using var clip = context.PushClip(area);
        context.DrawText(formatted, new Point(area.X, area.Y + (area.Height - formatted.Height) / 2));
    }
}
