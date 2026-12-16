using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

public sealed partial class StateTimeline
{
    public static readonly StyledProperty<bool> IsNavigationEnabledProperty = AvaloniaProperty.Register<StateTimeline, bool>(nameof(IsNavigationEnabled));
    public static readonly StyledProperty<StateTimelineCursor?> InspectionCursorProperty = AvaloniaProperty.Register<StateTimeline, StateTimelineCursor?>(nameof(InspectionCursor), validate: v => v is null || !string.IsNullOrWhiteSpace(v.Value.ChannelId));
    public static readonly DirectProperty<StateTimeline, string> InspectionTextProperty = AvaloniaProperty.RegisterDirect<StateTimeline, string>(nameof(InspectionText), c => c.InspectionText);
    public static readonly DirectProperty<StateTimeline, IReadOnlyList<StateTimelineEvent>> InspectedEventsProperty = AvaloniaProperty.RegisterDirect<StateTimeline, IReadOnlyList<StateTimelineEvent>>(nameof(InspectedEvents), c => c.InspectedEvents);

    public bool IsNavigationEnabled { get => GetValue(IsNavigationEnabledProperty); set => SetValue(IsNavigationEnabledProperty, value); }
    public StateTimelineCursor? InspectionCursor { get => GetValue(InspectionCursorProperty); set => SetValue(InspectionCursorProperty, value); }
    private string _inspectionText = "NO CURSOR";
    private IReadOnlyList<StateTimelineEvent> _inspectedEvents = Array.Empty<StateTimelineEvent>();
    public string InspectionText => _inspectionText;
    /// <summary>Ordered exact events at cursor, or the complete raw group after clicking the event rail.</summary>
    public IReadOnlyList<StateTimelineEvent> InspectedEvents => _inspectedEvents;
    private static readonly ImmutablePen CursorPen = new(Brush("#E3C83B"), 1);
    private double InspectionHeight => IsNavigationEnabled || InspectionCursor.HasValue ? 28 : 0;

    private static void InitializeNavigation()
    {
        IsNavigationEnabledProperty.Changed.AddClassHandler<StateTimeline>((c, _) =>
        {
            c.SetCurrentValue(FocusableProperty, c.IsNavigationEnabled);
            c.RefreshInspection(); c.UpdateMetadata();
        });
        InspectionCursorProperty.Changed.AddClassHandler<StateTimeline>((c, _) => { c.RefreshInspection(); c.UpdateMetadata(); });
    }

    private Rect PlotRect()
    {
        var labelWidth = Math.Min(148, Bounds.Width * .30);
        return new Rect(10 + labelWidth, 32, Math.Max(0, Bounds.Width - labelWidth - 20),
            Math.Max(0, Bounds.Height - (ShowAxes ? 62 : 44) - InspectionHeight));
    }

    private StateTimelineChannelSnapshot? FindChannel(string id) => Data.Channels.FirstOrDefault(c => c.ChannelId == id);

    /// <summary>Inspect the exact cursor time without modifying the viewport or the data.</summary>
    public StateTimelineInspection? GetInspection(StateTimelineCursor cursor) => FindChannel(cursor.ChannelId) is { } channel
        ? StateTimelineNavigation.Inspect(channel, Window, cursor.TimestampMicroseconds) : null;

    /// <summary>Exact visible duration totals; calculated only on explicit request.</summary>
    public IReadOnlyList<StateTimelineDuration> GetVisibleDurations(string channelId) => FindChannel(channelId) is { } channel
        ? channel.GetDurations(Window.StartMicroseconds, Window.EndMicroseconds) : Array.Empty<StateTimelineDuration>();

    /// <summary>Return all events represented by a logical marker column, in acquisition order.</summary>
    public IReadOnlyList<StateTimelineEvent> GetEventsInColumn(string channelId, int column, int columns) => FindChannel(channelId) is { } channel
        ? StateTimelineNavigation.EventsInColumn(channel, Window, column, columns) : Array.Empty<StateTimelineEvent>();

    /// <summary>Move the viewport, saturating at the signed timestamp boundaries.</summary>
    public void Pan(long offsetMicroseconds) => ChangeWindow(StateTimelineNavigation.Pan(Window, offsetMicroseconds));
    /// <summary>Zoom around a fractional viewport anchor; factor below one zooms in.</summary>
    public void Zoom(double factor, double anchorFraction = .5) => ChangeWindow(StateTimelineNavigation.Zoom(Window, factor, anchorFraction));
    private void ChangeWindow(StateTimelineWindow window) { if (window != Window) SetCurrentValue(WindowProperty, window); }

    private void RefreshInspection()
    {
        var cursor = InspectionCursor;
        var inspection = cursor is { } selected ? GetInspection(selected) : null;
        SetAndRaise(InspectedEventsProperty, ref _inspectedEvents, inspection?.Events ?? Array.Empty<StateTimelineEvent>());
        var summary = cursor is null ? "NO CURSOR" : inspection is null ? "CURSOR OUTSIDE WINDOW / CHANNEL MISSING" :
            $"{cursor.Value.ChannelId} | {StateTimelinePresentation.Seconds(cursor.Value.TimestampMicroseconds)} | " +
            $"{(inspection.Interval.StateId is { } id ? Data.Describe(id).Label : inspection.Interval.Quality == SignalQuality.Bad ? "BAD" : "GAP")} | {inspection.Interval.Quality} | " +
            $"DURATION {StateTimelinePresentation.Seconds(inspection.Interval.DurationMicroseconds)} | {inspection.Events.Count} EVENT(S)";
        SetAndRaise(InspectionTextProperty, ref _inspectionText, summary);
    }

    private void DrawInspection(DrawingContext context, Rect plot)
    {
        if (InspectionHeight == 0) return;
        if (InspectionCursor is { } selected && selected.TimestampMicroseconds >= Window.StartMicroseconds && selected.TimestampMicroseconds < Window.EndMicroseconds && FindChannel(selected.ChannelId) is not null)
        {
            var x = plot.X + StateTimelinePresentation.Fraction(selected.TimestampMicroseconds, Window) * plot.Width;
            context.DrawLine(CursorPen, new Point(x, plot.Top), new Point(x, plot.Bottom));
        }
        Label(context, InspectionText, new Rect(12, Bounds.Height - 27, Bounds.Width - 24, 21), 10, Text, false);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled || !e.Properties.IsLeftButtonPressed || Data.Channels.Count == 0) return;
        var plot = PlotRect();
        var point = e.GetPosition(this);
        if (plot.Width < 8 || plot.Height < 8 || !plot.Contains(point)) return;
        Focus();
        var rowHeight = plot.Height / Data.Channels.Count;
        var row = Math.Clamp((int)((point.Y - plot.Y) / rowHeight), 0, Data.Channels.Count - 1);
        var channel = Data.Channels[row];
        var fraction = Math.Clamp((point.X - plot.X) / plot.Width, 0, 1);
        var time = StateTimelineNavigation.TimeAt(Window, fraction);
        var snapshot = Data;
        var window = Window;
        IReadOnlyList<StateTimelineEvent>? group = null;
        if (ShowTransitions && point.Y - plot.Y - row * rowHeight <= Math.Min(4, rowHeight / 4))
        {
            var columns = RenderColumns(plot.Width);
            group = GetEventsInColumn(channel.ChannelId, Math.Min(columns - 1, (int)(fraction * columns)), columns);
            if (group.Count > 0) time = group[0].TimestampMicroseconds;
        }
        var selection = new StateTimelineCursor(channel.ChannelId, time);
        SetCurrentValue(InspectionCursorProperty, selection);
        // A synchronous binding callback may replace data, window or selection.
        if (ReferenceEquals(snapshot, Data) && window == Window && InspectionCursor == selection)
        {
            RefreshInspection();
            if (group is { Count: > 0 })
            {
                SetAndRaise(InspectedEventsProperty, ref _inspectedEvents, group);
                SetAndRaise(InspectionTextProperty, ref _inspectionText, InspectionText + $" | COLUMN: {group.Count} EVENT(S)");
            }
            UpdateMetadata();
            InvalidateVisual();
        }
        e.Handled = true;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled || e.Delta.Y == 0 || !double.IsFinite(e.Delta.Y)) return;
        var plot = PlotRect();
        var point = e.GetPosition(this);
        if (plot.Width < 8 || !plot.Contains(point)) return;
        if (e.KeyModifiers == KeyModifiers.Control) Zoom(e.Delta.Y > 0 ? .8 : 1.25, Math.Clamp((point.X - plot.X) / plot.Width, 0, 1));
        else if (e.KeyModifiers == KeyModifiers.Shift) ChangeWindow(StateTimelineNavigation.Pan(Window, Window.DurationMicroseconds * (e.Delta.Y > 0 ? -.1m : .1m)));
        else return; // Normal wheel belongs to the surrounding scroll viewer.
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled || !IsNavigationEnabled || !IsEffectivelyEnabled) { base.OnKeyDown(e); return; }
        if (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.Up or Key.Down)
            Zoom(e.Key == Key.Up ? .8 : 1.25);
        else if (e.KeyModifiers == KeyModifiers.Shift && e.Key is Key.Left or Key.Right)
            ChangeWindow(StateTimelineNavigation.Pan(Window, Window.DurationMicroseconds * (e.Key == Key.Left ? -.1m : .1m)));
        else if (e.KeyModifiers == KeyModifiers.None && e.Key == Key.Escape) SetCurrentValue(InspectionCursorProperty, null);
        else if (e.KeyModifiers == KeyModifiers.None && Data.Channels.Count > 0 && e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
        {
            var row = Math.Max(0, Data.Channels.ToList().FindIndex(c => c.ChannelId == InspectionCursor?.ChannelId));
            var time = Math.Clamp(InspectionCursor?.TimestampMicroseconds ?? Window.StartMicroseconds, Window.StartMicroseconds, Window.EndMicroseconds - 1);
            var step = Math.Max(1m, decimal.Ceiling(Window.DurationMicroseconds / 100));
            if (e.Key == Key.Up) row = Math.Max(0, row - 1);
            if (e.Key == Key.Down) row = Math.Min(Data.Channels.Count - 1, row + 1);
            if (e.Key == Key.Home) time = Window.StartMicroseconds;
            if (e.Key == Key.End) time = Window.EndMicroseconds - 1;
            if (e.Key is Key.Left or Key.Right) time = (long)Math.Clamp(time + (e.Key == Key.Left ? -step : step), (decimal)Window.StartMicroseconds, (decimal)Window.EndMicroseconds - 1);
            SetCurrentValue(InspectionCursorProperty, new StateTimelineCursor(Data.Channels[row].ChannelId, time));
            RefreshInspection(); UpdateMetadata(); InvalidateVisual();
        }
        else { base.OnKeyDown(e); return; }
        e.Handled = true;
    }
}
