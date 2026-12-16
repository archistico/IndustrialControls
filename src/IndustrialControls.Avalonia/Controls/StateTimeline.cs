using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 recorder for discrete state intervals in a common acquisition window.</summary>
public sealed partial class StateTimeline : Control
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<StateTimeline, string>(nameof(Title), "STATE RECORDER");
    public static readonly StyledProperty<StateTimelineData> DataProperty = AvaloniaProperty.Register<StateTimeline, StateTimelineData>(nameof(Data), StateTimelineData.Empty, validate: v => v is not null);
    public static readonly StyledProperty<StateTimelineWindow> WindowProperty = AvaloniaProperty.Register<StateTimeline, StateTimelineWindow>(nameof(Window), new(0, 60_000_000), validate: v => v.IsValid);
    public static readonly StyledProperty<bool> ShowGridProperty = AvaloniaProperty.Register<StateTimeline, bool>(nameof(ShowGrid), true);
    public static readonly StyledProperty<bool> ShowAxesProperty = AvaloniaProperty.Register<StateTimeline, bool>(nameof(ShowAxes), true);
    public static readonly StyledProperty<bool> ShowTransitionsProperty = AvaloniaProperty.Register<StateTimeline, bool>(nameof(ShowTransitions), true);
    public static readonly StyledProperty<StripChartTimeLabelMode> TimeLabelModeProperty = AvaloniaProperty.Register<StateTimeline, StripChartTimeLabelMode>(nameof(TimeLabelMode), StripChartTimeLabelMode.Relative, validate: v => Enum.IsDefined(v));

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public StateTimelineData Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public StateTimelineWindow Window { get => GetValue(WindowProperty); set => SetValue(WindowProperty, value); }
    public bool ShowGrid { get => GetValue(ShowGridProperty); set => SetValue(ShowGridProperty, value); }
    public bool ShowAxes { get => GetValue(ShowAxesProperty); set => SetValue(ShowAxesProperty, value); }
    public bool ShowTransitions { get => GetValue(ShowTransitionsProperty); set => SetValue(ShowTransitionsProperty, value); }
    public StripChartTimeLabelMode TimeLabelMode { get => GetValue(TimeLabelModeProperty); set => SetValue(TimeLabelModeProperty, value); }

    private static IImmutableBrush Brush(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IImmutableBrush Frame = Brush("#303436"), Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"), Unknown = Brush("#373B3C"), Bad = Brush("#572D2C");
    private static readonly IImmutableBrush Neutral = Brush("#555D60"), Green = Brush("#315E42"), Red = Brush("#963B35"), Amber = Brush("#735521"), Blue = Brush("#345A74"), White = Brush("#D0D3CB");
    private static readonly ImmutablePen Outer = new(Brush("#151719"), 4), Rim = new(Brush("#969DA1"), 1), GridPen = new(Brush("#555D60"), 1), BandEdge = new(Interior, 1);
    private static readonly ImmutablePen UnknownHatch = new(Brush("#8C9295"), 1), BadHatch = new(Brush("#F3A19A"), 1), UncertainHatch = new(Brush("#E3C83B"), 1);
    private static readonly ImmutablePen MixedHatch = new(Brush("#81B3D2"), 1);
    private static readonly ImmutablePen EventPen = new(Text, 1), MultipleEventPen = new(Brush("#81B3D2"), 1);
    private StateTimelineData? _projectedData;
    private StateTimelineWindow _projectedWindow;
    private StateTimelineRenderPlan[] _rows = [];
    private int _projectedColumns;
    private bool _projectedTransitions;

    static StateTimeline()
    {
        AffectsRender<StateTimeline>(TitleProperty, DataProperty, WindowProperty, ShowGridProperty, ShowAxesProperty, ShowTransitionsProperty, TimeLabelModeProperty, IsNavigationEnabledProperty, InspectionCursorProperty);
        AffectsMeasure<StateTimeline>(DataProperty, IsNavigationEnabledProperty, InspectionCursorProperty);
        InitializeNavigation();
        TitleProperty.Changed.AddClassHandler<StateTimeline>((c, _) => c.UpdateMetadata());
        DataProperty.Changed.AddClassHandler<StateTimeline>((c, _) => { c._projectedData = null; c._rows = []; c.RefreshInspection(); c.UpdateMetadata(); });
        WindowProperty.Changed.AddClassHandler<StateTimeline>((c, _) => { c._projectedData = null; c._rows = []; c.RefreshInspection(); c.UpdateMetadata(); });
    }

    public StateTimeline() { Focusable = false; UpdateMetadata(); }

    /// <summary>Set both endpoints together; never expose an inverted intermediate viewport.</summary>
    public void SetWindow(long startMicroseconds, long endMicroseconds)
    {
        var window = new StateTimelineWindow(startMicroseconds, endMicroseconds);
        if (!window.IsValid) throw new ArgumentOutOfRangeException(nameof(endMicroseconds));
        SetCurrentValue(WindowProperty, window);
    }

    private void UpdateMetadata() => IndustrialAutomationMetadata.Apply(this, Title,
        $"{Data.Channels.Count} channels; acquisition window {StateTimelinePresentation.Seconds(Window.StartMicroseconds)} to {StateTimelinePresentation.Seconds(Window.EndMicroseconds)}; " +
        string.Join("; ", Data.Channels.Select(c => c.ChannelId)) + "; dense view MIXED means multiple states or qualities; inspect original events for exact values" + (IsNavigationEnabled ? "; Ctrl+wheel zoom; Shift+wheel pan; arrow keys inspect; " + InspectionText : string.Empty), "StateTimeline");

    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(720, availableSize.Width),
        Math.Min(68 + InspectionHeight + Math.Max(1, Data.Channels.Count) * 34.0, availableSize.Height));

    private int RenderColumns(double width) => StateTimelineRenderPlan.Columns(width, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);

    internal IReadOnlyList<StateTimelineRenderPlan> GetRenderRows(int columns)
    {
        if (ReferenceEquals(_projectedData, Data) && _projectedWindow == Window &&
            _projectedColumns == columns && _projectedTransitions == ShowTransitions) return _rows;
        _rows = Data.Channels.Select(c => StateTimelineRenderPlan.Create(c, Window, columns, ShowTransitions)).ToArray();
        _projectedData = Data;
        _projectedWindow = Window;
        _projectedColumns = columns;
        _projectedTransitions = ShowTransitions;
        return _rows;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (!double.IsFinite(width) || !double.IsFinite(height) || width < 24 || height < 24) return;
        using var outerClip = context.PushClip(new Rect(Bounds.Size));
        context.DrawRectangle(Frame, Outer, new Rect(2, 2, width - 4, height - 4), 3, 3);
        Label(context, Title, new Rect(12, 8, width - 24, 18), 12, Text, false);
        if (width < 90 || height < 60) return;
        var labelWidth = Math.Min(148, width * .30);
        var plot = PlotRect();
        if (plot.Width < 8 || plot.Height < 8) return;
        context.DrawRectangle(Interior, Rim, new Rect(10, plot.Y, width - 20, plot.Height));
        if (Data.Channels.Count == 0)
        {
            Label(context, "NO CHANNELS", plot, 11, Muted, true);
            return;
        }
        var columns = RenderColumns(plot.Width);
        GetRenderRows(columns);
        if (_rows.Any(r => r.IsDense))
        {
            // Visible mode indicator even when no individual mixed band is wide enough for text.
            context.DrawRectangle(Frame, null, new Rect(10, 7, width - 20, 20));
            Label(context, "DENSE · " + Title + " · MIXED = MULTIPLE STATES / QUALITY", new Rect(12, 8, width - 24, 18), 10, Text, false);
        }
        var rowHeight = plot.Height / Data.Channels.Count;
        var ticks = StateTimelinePresentation.TickOffsets(Window, (int)Math.Clamp(plot.Width / 90, 1, 12));
        if (ShowGrid)
            foreach (var offset in ticks)
            {
                var x = plot.X + (double)(offset / Window.DurationMicroseconds) * plot.Width;
                context.DrawLine(GridPen, new Point(x, plot.Top), new Point(x, plot.Bottom));
            }
        for (var row = 0; row < _rows.Length; row++)
        {
            var y = plot.Y + row * rowHeight;
            Label(context, Data.Channels[row].ChannelId, new Rect(15, y, labelWidth - 9, rowHeight), 10, Text, false);
            var band = new Rect(plot.X, y, plot.Width, rowHeight);
            using var rowClip = context.PushClip(band);
            // Top rail is reserved for raw events, independent of positive-duration bands.
            var rail = ShowTransitions ? Math.Min(4, rowHeight / 4) : 0;
            foreach (var interval in _rows[row].Bands)
            {
                var left = plot.X + interval.Left * plot.Width;
                var right = plot.X + interval.Right * plot.Width;
                if (right <= left) continue;
                var area = new Rect(left, y + rail, right - left, Math.Max(0, rowHeight - rail - Math.Min(2, rowHeight / 4)));
                if (area.Height <= 0) continue;
                DrawBand(context, interval, area);
            }
            if (ShowTransitions && rail > 0)
            {
                foreach (var marker in _rows[row].Markers)
                {
                    var x = plot.X + (marker.Column + .5) / columns * plot.Width;
                    context.DrawLine(marker.Count > 1 ? MultipleEventPen : EventPen, new Point(x, y), new Point(x, y + rail));
                }
            }
        }
        if (ShowAxes) DrawAxis(context, plot, ticks);
        DrawInspection(context, plot);
    }

    private void DrawBand(DrawingContext context, StateTimelineRenderBand interval, Rect area)
    {
        var definition = interval.StateId is { } id ? Data.Describe(id) : default;
        var brush = interval.Mixed ? Unknown : interval.Quality switch
        {
            SignalQuality.Bad => Bad,
            SignalQuality.Unavailable => Unknown,
            _ => ToneBrush(definition.Tone)
        };
        // Do not outline subpixel bands with a fixed-width pen (would invent duration).
        context.DrawRectangle(brush, area.Width >= 3 && area.Height >= 3 ? BandEdge : null, area);
        var hatch = interval.Mixed ? MixedHatch : interval.Quality switch
        {
            SignalQuality.Bad => BadHatch,
            SignalQuality.Unavailable => UnknownHatch,
            SignalQuality.Uncertain => UncertainHatch,
            _ => null
        };
        if (hatch is not null)
        {
            using var clip = context.PushClip(area);
            var step = Math.Max(7, (area.Width + area.Height) / 256);
            for (var x = area.Left - area.Height; x < area.Right; x += step)
            {
                context.DrawLine(hatch, new Point(x, area.Bottom), new Point(x + area.Height, area.Top));
                if (interval.Mixed || interval.Quality == SignalQuality.Bad)
                    context.DrawLine(hatch, new Point(x, area.Top), new Point(x + area.Height, area.Bottom));
            }
        }
        var label = interval.Mixed ? "MIXED" : interval.Quality switch
        {
            SignalQuality.Bad => "BAD",
            SignalQuality.Unavailable => "GAP",
            SignalQuality.Uncertain => definition.Label + " (?)",
            _ => definition.Label
        };
        // A solid label backing keeps hatching from obscuring the text.
        if (area.Width < 14 || area.Height < 13) return;
        var textBrush = (interval.Quality is SignalQuality.Good or SignalQuality.Uncertain) && definition.Tone == StateTimelineTone.White ? Interior : Text;
        var formatted = Format(label, 10, textBrush);
        if (formatted.Width + 8 > area.Width || formatted.Height > area.Height - 2) return;
        var origin = new Point(area.X + (area.Width - formatted.Width) / 2, area.Y + (area.Height - formatted.Height) / 2);
        if (hatch is not null) context.DrawRectangle(brush, null, new Rect(origin.X - 2, origin.Y, formatted.Width + 4, formatted.Height));
        context.DrawText(formatted, origin);
    }

    private static IBrush ToneBrush(StateTimelineTone tone) => tone switch
    {
        StateTimelineTone.Green => Green, StateTimelineTone.Red => Red, StateTimelineTone.Amber => Amber,
        StateTimelineTone.Blue => Blue, StateTimelineTone.White => White, _ => Neutral
    };

    private void DrawAxis(DrawingContext context, Rect plot, IReadOnlyList<decimal> ticks)
    {
        // Prioritize the right edge; discard colliding labels, not ticks.
        var previousLeft = plot.Right + 1;
        for (var i = ticks.Count - 1; i >= 0; i--)
        {
            var offset = ticks[i];
            var x = plot.X + (double)(offset / Window.DurationMicroseconds) * plot.Width;
            context.DrawLine(Rim, new Point(x, plot.Bottom), new Point(x, plot.Bottom + 4));
            var value = TimeLabelMode == StripChartTimeLabelMode.Relative ? offset - Window.DurationMicroseconds : Window.StartMicroseconds + offset;
            var text = Format(StateTimelinePresentation.Seconds(value), 9, Muted);
            if (text.Width > plot.Width) continue;
            var left = Math.Clamp(x - text.Width / 2, plot.Left, plot.Right - text.Width);
            if (left + text.Width + 5 > previousLeft && i != ticks.Count - 1) continue;
            context.DrawText(text, new Point(left, plot.Bottom + 6));
            previousLeft = left;
        }
    }

    private static FormattedText Format(string? value, double size, IBrush brush) => new(value ?? string.Empty,
        CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
    private static void Label(DrawingContext context, string? value, Rect area, double size, IBrush brush, bool center)
    {
        if (area.Width < 4 || area.Height < 10 || string.IsNullOrEmpty(value)) return;
        var text = Format(value, size, brush);
        if (text.Height > area.Height) return;
        using var clip = context.PushClip(area);
        context.DrawText(text, new Point(area.X + (center ? Math.Max(0, (area.Width - text.Width) / 2) : 0), area.Y + (area.Height - text.Height) / 2));
    }
}
