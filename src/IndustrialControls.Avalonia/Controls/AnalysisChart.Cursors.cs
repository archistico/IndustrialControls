using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

public sealed partial class AnalysisChart
{
    public static readonly StyledProperty<AnalysisCursorPair> CursorsProperty =
        AvaloniaProperty.Register<AnalysisChart, AnalysisCursorPair>(nameof(Cursors));
    public static readonly DirectProperty<AnalysisChart, AnalysisMeasurementSnapshot> MeasurementsProperty =
        AvaloniaProperty.RegisterDirect<AnalysisChart, AnalysisMeasurementSnapshot>(nameof(Measurements), c => c.Measurements);
    private AnalysisMeasurementSnapshot _measurements = new(default, []);
    private bool _activeB;
    private static readonly ImmutablePen CursorAPen = new(Brush("#E3C83B"), 1.2);
    private static readonly ImmutablePen CursorBPen = new(Brush("#E5E7DE"), 1.2);

    public AnalysisCursorPair Cursors { get => GetValue(CursorsProperty); set => SetValue(CursorsProperty, value); }
    public AnalysisMeasurementSnapshot Measurements => _measurements;

    /// <summary>Set or clear both requested timestamps atomically. No change to source data or viewport.</summary>
    public void SetCursors(long? a, long? b) => SetCurrentValue(CursorsProperty, new AnalysisCursorPair(a, b));
    /// <summary>Read original observations for an arbitrary cursor pair in the current viewport, without modifying selection.</summary>
    public AnalysisMeasurementSnapshot MeasureCursors(AnalysisCursorPair cursors) => AnalysisMeasurements.Measure(Data, Window, cursors);
    private void RefreshMeasurements() => SetAndRaise(MeasurementsProperty, ref _measurements, MeasureCursors(Cursors));

    private void PlaceCursor(long timestamp)
    {
        var pair = Cursors;
        SetCurrentValue(CursorsProperty, _activeB ? pair with { B = timestamp } : pair with { A = timestamp });
    }

    private bool TryPlaceCursor(Point point, KeyModifiers modifiers)
    {
        var plot = PlotRect();
        if (modifiers is not (KeyModifiers.None or KeyModifiers.Shift) || Data.Channels.Count == 0 ||
            plot.Width < 12 || plot.Height / Data.Channels.Count < 60 || !plot.Contains(point)) return false;
        Focus();
        if (!IsNavigationEnabled || !IsEffectivelyEnabled) return false;
        _activeB = modifiers == KeyModifiers.Shift;
        PlaceCursor(AnalysisMeasurements.TimeAt(Window, (point.X - plot.X) / plot.Width));
        return true;
    }

    private bool TryCursorKey(KeyEventArgs e)
    {
        if (e.KeyModifiers != KeyModifiers.None) return false;
        if (e.Key == Key.Escape) { SetCursors(null, null); return true; }
        if (e.Key is Key.A or Key.B)
        {
            _activeB = e.Key == Key.B;
            if ((_activeB ? Cursors.B : Cursors.A) is null) PlaceCursor(AnalysisMeasurements.TimeAt(Window, .5));
            InvalidateVisual(); return true;
        }
        if (e.Key is not (Key.Left or Key.Right)) return false;
        var current = (_activeB ? Cursors.B : Cursors.A) ?? AnalysisMeasurements.TimeAt(Window, .5);
        var step = Math.Max(1m, decimal.Round(Window.DurationMicroseconds / 100, 0, MidpointRounding.AwayFromZero));
        PlaceCursor((long)Math.Clamp((decimal)current + (e.Key == Key.Left ? -step : step), Window.StartMicroseconds, Window.EndMicroseconds));
        return true;
    }

    private void DrawCursors(DrawingContext context, Rect plot, double height)
    {
        bool Visible(long? t) => t is long v && v >= Window.StartMicroseconds && v <= Window.EndMicroseconds;
        double X(long t) => plot.X + StateTimelinePresentation.Fraction(t, Window.Geometry) * plot.Width;
        var pair = Cursors;
        using var clip = context.PushClip(plot);
        void DrawLine(long? t, ImmutablePen pen, string caption, double labelY)
        {
            if (t is not long time || !Visible(time)) return;
            double x = X(time);
            context.DrawLine(pen, new Point(x, plot.Top), new Point(x, plot.Bottom));
            Label(context, caption, new Rect(Math.Clamp(x - 9, plot.Left, plot.Right - 18), labelY, 18, 14), 10, pen.Brush!);
        }
        // Separate label rows retain both identifiers even when the cursors coincide.
        DrawLine(pair.A, CursorAPen, _activeB ? "A" : "A*", plot.Top + 3);
        DrawLine(pair.B, CursorBPen, _activeB ? "B*" : "B", plot.Top + 17);
        var rows = Measurements.Channels;
        for (int i = 0; i < Math.Min(rows.Count, _plans.Length); i++)
        {
            var plan = _plans[i]; if (!plan.Range.HasUsableSamples) continue;
            var channel = Data.Channels[i];
            double min = channel.Samples[plan.Range.MinimumIndex].Value, max = channel.Samples[plan.Range.MaximumIndex].Value;
            var lane = new Rect(plot.X, plot.Y + i * height, plot.Width, height - 3);
            void Mark(AnalysisCursorReading reading, ImmutablePen pen, double radius)
            {
                if (reading.Value is not double value || reading.SampleMicroseconds is not long time || !Visible(time)) return;
                var point = new Point(X(time), lane.Bottom - 7 - AnalysisPlotPlan.ValueFraction(value, min, max) * Math.Max(0, lane.Height - 14));
                // Marker is placed at actual sample time, not the requested cursor time.
                context.DrawEllipse(null, pen, point, radius, radius);
            }
            Mark(rows[i].A, CursorAPen, 4);
            Mark(rows[i].B, CursorBPen, 6);
        }
    }
}
