using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 vector level bars with a common scale and independently drawn channels.</summary>
public sealed class LevelMeterDial : Control
{
    public static readonly StyledProperty<IReadOnlyList<LevelMeterReading>> ReadingsProperty = AvaloniaProperty.Register<LevelMeterDial, IReadOnlyList<LevelMeterReading>>(nameof(Readings), Array.Empty<LevelMeterReading>());
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<LevelMeterDial, double>(nameof(Minimum), 0);
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<LevelMeterDial, double>(nameof(Maximum), 100);
    public static readonly StyledProperty<double> WarningThresholdProperty = AvaloniaProperty.Register<LevelMeterDial, double>(nameof(WarningThreshold), double.NaN);
    public static readonly StyledProperty<double> ErrorThresholdProperty = AvaloniaProperty.Register<LevelMeterDial, double>(nameof(ErrorThreshold), double.NaN);
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<LevelMeterDial, string>(nameof(Unit), "%");
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<LevelMeterDial, int>(nameof(DecimalPlaces), 1);
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<LevelMeterDial, Orientation>(nameof(Orientation), Orientation.Vertical);
    public static readonly StyledProperty<LevelMeterStyle> MeterStyleProperty = AvaloniaProperty.Register<LevelMeterDial, LevelMeterStyle>(nameof(MeterStyle), LevelMeterStyle.Segmented);
    public static readonly StyledProperty<int> SegmentCountProperty = AvaloniaProperty.Register<LevelMeterDial, int>(nameof(SegmentCount), 20);
    public static readonly StyledProperty<bool> ShowInactiveSegmentsProperty = AvaloniaProperty.Register<LevelMeterDial, bool>(nameof(ShowInactiveSegments), true);
    public static readonly StyledProperty<bool> ShowPeakProperty = AvaloniaProperty.Register<LevelMeterDial, bool>(nameof(ShowPeak), true);
    public IReadOnlyList<LevelMeterReading> Readings { get => GetValue(ReadingsProperty); set => SetValue(ReadingsProperty, value); }
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double WarningThreshold { get => GetValue(WarningThresholdProperty); set => SetValue(WarningThresholdProperty, value); }
    public double ErrorThreshold { get => GetValue(ErrorThresholdProperty); set => SetValue(ErrorThresholdProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public LevelMeterStyle MeterStyle { get => GetValue(MeterStyleProperty); set => SetValue(MeterStyleProperty, value); }
    public int SegmentCount { get => GetValue(SegmentCountProperty); set => SetValue(SegmentCountProperty, value); }
    public bool ShowInactiveSegments { get => GetValue(ShowInactiveSegmentsProperty); set => SetValue(ShowInactiveSegmentsProperty, value); }
    public bool ShowPeak { get => GetValue(ShowPeakProperty); set => SetValue(ShowPeakProperty, value); }
    private static IBrush Brush(string color) => new SolidColorBrush(Color.Parse(color));
    private static readonly IBrush Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"),
        Green = Brush("#58D46C"), Amber = Brush("#E3C83B"), Red = Brush("#F14C4C"),
        DarkGreen = Brush("#203A27"), DarkAmber = Brush("#413B22"), DarkRed = Brush("#422323");
    private static readonly Pen Rim = new(Brush("#555D60"), 1), Tick = new(Muted, 1), Peak = new(Text, 2);
    private bool Vertical => Orientation == Orientation.Vertical;
    private int _lastChannelCount;
    private int Count => Math.Max(1, Readings.Count);
    private Size NaturalSize => Vertical ? new Size(46 + Count * 106, 250) : new Size(340, 24 + Count * 70);
    static LevelMeterDial()
    {
        AffectsRender<LevelMeterDial>(ReadingsProperty, MinimumProperty, MaximumProperty, WarningThresholdProperty, ErrorThresholdProperty, UnitProperty, DecimalPlacesProperty, OrientationProperty, MeterStyleProperty, SegmentCountProperty, ShowInactiveSegmentsProperty, ShowPeakProperty);
        AffectsMeasure<LevelMeterDial>(OrientationProperty);
        ReadingsProperty.Changed.AddClassHandler<LevelMeterDial>((c, _) =>
        {
            if (c._lastChannelCount == c.Readings.Count) return;
            c._lastChannelCount = c.Readings.Count;
            c.InvalidateMeasure();
        });
    }
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(NaturalSize.Width, availableSize.Width), Math.Min(NaturalSize.Height, availableSize.Height));
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var natural = NaturalSize;
        var scale = Math.Min(Bounds.Width / natural.Width, Bounds.Height / natural.Height);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale, (Bounds.Width - natural.Width * scale) / 2, (Bounds.Height - natural.Height * scale) / 2));
        if (Readings.Count == 0) { Label(context, "NO CHANNELS", new Rect(0, 0, natural.Width, natural.Height), 12, Muted); return; }
        var range = new LevelMeterScale(Minimum, Maximum, WarningThreshold, ErrorThreshold);
        for (var i = 0; i < Readings.Count; i++)
        {
            var r = Readings[i];
            var area = Vertical ? new Rect(29 + i * 106, 20, 42, 166) : new Rect(12, 24 + i * 70, 316, 22);
            DrawBar(context, area, r, range);
            var statusColor = !r.Fraction.HasValue ? (r.Quality == SignalQuality.Bad ? Red : Muted) :
                r.Status is LevelMeterStatus.Overload or LevelMeterStatus.AboveRange ? Red :
                r.Status is LevelMeterStatus.Warning or LevelMeterStatus.BelowRange || r.Quality == SignalQuality.Uncertain ? Amber : Text;
            if (Vertical)
            {
                var x = 4 + i * 106;
                Label(context, r.Label, new Rect(x, 0, 100, 18), 11, Text);
                Readout(context, r, new Rect(x, 192, 100, 23));
                Label(context, LevelMeter.StatusLabel(r), new Rect(x, 219, 100, 20), 9, statusColor);
            }
            else
            {
                var y = 24 + i * 70;
                Label(context, r.Label, new Rect(12, y - 18, 110, 17), 11, Text);
                Label(context, LevelMeter.StatusLabel(r), new Rect(123, y - 18, 112, 17), 9, statusColor);
                Readout(context, r, new Rect(236, y - 18, 92, 17));
            }
        }
        if (range.IsValid) DrawScale(context, range, natural);
    }
    private void Readout(DrawingContext context, LevelMeterReading r, Rect area)
    {
        context.DrawRectangle(Interior, Rim, area);
        Label(context, LevelMeter.Format(r, DecimalPlaces, Unit), area, 12, Text, true);
    }
    private static void Label(DrawingContext context, string label, Rect area, double fontSize, IBrush brush, bool mono = false)
    {
        using var clip = context.PushClip(area);
        var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            mono ? new Typeface(new FontFamily("Cascadia Mono,Consolas,monospace")) : Typeface.Default, fontSize, brush);
        if (text.Width > area.Width - 2 && text.Width > 0)
            text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                mono ? new Typeface(new FontFamily("Cascadia Mono,Consolas,monospace")) : Typeface.Default, Math.Max(6, fontSize * (area.Width - 2) / text.Width), brush);
        context.DrawText(text, new Point(area.X + Math.Max(0, (area.Width - text.Width) / 2), area.Y + (area.Height - text.Height) / 2));
    }
    private Rect Band(Rect r, double from, double to) => Vertical ? new Rect(r.X, r.Bottom - r.Height * to, r.Width, r.Height * (to - from)) :
        new Rect(r.X + r.Width * from, r.Y, r.Width * (to - from), r.Height);
    private void DrawBar(DrawingContext context, Rect outer, LevelMeterReading reading, LevelMeterScale range)
    {
        context.DrawRectangle(Interior, Rim, outer);
        var bar = new Rect(outer.X + 3, outer.Y + 3, outer.Width - 6, outer.Height - 6);
        if (reading.Fraction is not double fraction)
        {
            // No data must not resemble a valid reading at minimum.
            context.DrawLine(Tick, new Point(bar.X, bar.Bottom), new Point(bar.Right, bar.Y));
            context.DrawLine(Tick, new Point(bar.X, bar.Y), new Point(bar.Right, bar.Bottom));
            return;
        }
        var warning = double.IsNaN(range.Warning) ? 1 : range.Fraction(range.Warning);
        var error = double.IsNaN(range.Error) ? 1 : range.Fraction(range.Error);
        // If only error is set, the region below it is green; without error, warning extends to the end.
        if (double.IsNaN(range.Warning)) warning = error;
        var segmentCount = Math.Clamp(SegmentCount, 2, 100);
        if (MeterStyle == LevelMeterStyle.Segmented)
        {
            var length = Vertical ? bar.Height : bar.Width;
            var gap = Math.Min(1.7 / length, .40 / segmentCount);
            for (var i = 0; i < segmentCount; i++)
            {
                var from = (double)i / segmentCount + gap / 2;
                var to = (double)(i + 1) / segmentCount - gap / 2;
                DrawBands(context, bar, from, to, fraction, warning, error, reading.Quality);
            }
        }
        else DrawBands(context, bar, 0, 1, fraction, warning, error, reading.Quality);
        if (ShowPeak && reading.PeakFraction is double peak)
        {
            var p = Math.Clamp(peak, 0, 1);
            if (Vertical) context.DrawLine(Peak, new Point(bar.X, bar.Bottom - p * bar.Height), new Point(bar.Right, bar.Bottom - p * bar.Height));
            else context.DrawLine(Peak, new Point(bar.X + p * bar.Width, bar.Y), new Point(bar.X + p * bar.Width, bar.Bottom));
        }
    }
    private void DrawBands(DrawingContext context, Rect bar, double from, double to, double value, double warning, double error, SignalQuality quality)
    {
        DrawZone(context, bar, from, Math.Min(to, warning), value, Green, DarkGreen, quality);
        DrawZone(context, bar, Math.Max(from, warning), Math.Min(to, error), value, Amber, DarkAmber, quality);
        DrawZone(context, bar, Math.Max(from, error), to, value, Red, DarkRed, quality);
    }
    private void DrawZone(DrawingContext context, Rect bar, double from, double to, double value, IBrush lit, IBrush unlit, SignalQuality quality)
    {
        if (to <= from) return;
        if (ShowInactiveSegments) context.DrawRectangle(unlit, null, Band(bar, from, to));
        var end = Math.Min(to, value);
        if (end <= from) return;
        using var opacity = context.PushOpacity(quality == SignalQuality.Uncertain ? .45 : 1);
        context.DrawRectangle(lit, null, Band(bar, from, end));
    }
    private void DrawScale(DrawingContext context, LevelMeterScale range, Size natural)
    {
        for (var i = 0; i <= 4; i++)
        {
            var fraction = i / 4d;
            var label = (range.Minimum + (range.Maximum - range.Minimum) * fraction).ToString("G5", CultureInfo.InvariantCulture);
            if (Vertical)
            {
                var x = natural.Width - 65;
                var y = 183 - fraction * 160;
                context.DrawLine(Tick, new Point(x - 5, y), new Point(x, y));
                Label(context, label, new Rect(x + 2, y - 7, 62, 14), 10, Muted);
            }
            else
            {
                var x = 15 + fraction * 310;
                var y = 24 + (Readings.Count - 1) * 70 + 24;
                context.DrawLine(Tick, new Point(x, y), new Point(x, y + 5));
                Label(context, label, new Rect(Math.Clamp(x - 27, 0, natural.Width - 54), y + 6, 54, 14), 10, Muted);
            }
        }
    }
}
