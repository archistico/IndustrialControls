using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 rendering helper. Applications should use TankDisplay.</summary>
public sealed class TankDial : Control
{
    public static readonly StyledProperty<TankReading?> ReadingProperty = AvaloniaProperty.Register<TankDial, TankReading?>(nameof(Reading));
    public static readonly StyledProperty<TankShape> ShapeProperty = AvaloniaProperty.Register<TankDial, TankShape>(nameof(Shape), TankShape.RoundedRectangle);
    public static readonly StyledProperty<TankMaterial> MaterialProperty = AvaloniaProperty.Register<TankDial, TankMaterial>(nameof(Material));
    public static readonly StyledProperty<double> AspectRatioProperty = AvaloniaProperty.Register<TankDial, double>(nameof(AspectRatio), .8, validate: v => v is >= .35 and <= 3);
    public static readonly StyledProperty<double> CornerFractionProperty = AvaloniaProperty.Register<TankDial, double>(nameof(CornerFraction), .14, validate: v => v is >= 0 and <= .5);
    public static readonly StyledProperty<IBrush> FillBrushProperty = AvaloniaProperty.Register<TankDial, IBrush>(nameof(FillBrush), Brushes.SteelBlue);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<TankDial, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 8);
    public TankReading? Reading { get => GetValue(ReadingProperty); set => SetValue(ReadingProperty, value); }
    public TankShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    public TankMaterial Material { get => GetValue(MaterialProperty); set => SetValue(MaterialProperty, value); }
    public double AspectRatio { get => GetValue(AspectRatioProperty); set => SetValue(AspectRatioProperty, value); }
    public double CornerFraction { get => GetValue(CornerFractionProperty); set => SetValue(CornerFractionProperty, value); }
    public IBrush FillBrush { get => GetValue(FillBrushProperty); set => SetValue(FillBrushProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }

    private static IImmutableBrush Brush(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IImmutableBrush Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"),
        Amber = Brush("#E3C83B"), Red = Brush("#F14C4C"), Granule = Brush("#17191B");
    private static readonly ImmutablePen Outer = new(Brush("#17191B"), 7), Rim = new(Brush("#969DA1"), 1.5),
        CautionRim = new(Amber, 3.5), CriticalRim = new(Red, 3.5),
        Tick = new(Muted, 1), Surface = new(Brush("#B3D5E0"), 1.5), LowPen = new(Amber, 1), CriticalPen = new(Red, 1);
    internal static ImmutablePen RimFor(TankLevelState? state) => state switch
    {
        TankLevelState.High or TankLevelState.Low => CautionRim,
        TankLevelState.HighHigh or TankLevelState.LowLow or TankLevelState.AboveRange or TankLevelState.BelowRange => CriticalRim,
        _ => Rim
    };

    private (TankShape, double, double)? _geometryKey;
    private Geometry? _geometry;

    static TankDial() => AffectsRender<TankDial>(ReadingProperty, ShapeProperty, MaterialProperty,
        AspectRatioProperty, CornerFractionProperty, FillBrushProperty, DecimalPlacesProperty);

    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(240, availableSize.Width), Math.Min(170, availableSize.Height));

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width / 240, Bounds.Height / 170);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var outerClip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale, (Bounds.Width - 240 * scale) / 2, (Bounds.Height - 170 * scale) / 2));
        var body = TankLevelModel.Body(new Rect(51, 10, 128, 150), Shape, AspectRatio);
        var key = (Shape, AspectRatio, CornerFraction);
        if (_geometry is null || _geometryKey != key)
        {
            var radius = TankLevelModel.CornerRadius(body, CornerFraction);
            _geometry = Shape == TankShape.Circle ? new EllipseGeometry(body) : new RectangleGeometry(body, radius, radius);
            _geometryKey = key;
        }
        var geometry = _geometry;
        context.DrawGeometry(Interior, Outer, geometry);
        var reading = Reading;
        if (reading is { HasLevel: true })
        {
            var y = TankLevelModel.SurfaceY(body, reading.NormalizedLevel);
            using var clip = context.PushGeometryClip(geometry);
            using var opacity = context.PushOpacity(reading.Quality == SignalQuality.Uncertain ? .45 : 1);
            if (reading.NormalizedLevel > 0)
            {
                context.DrawRectangle(FillBrush, null, new Rect(body.X, y, body.Width, body.Bottom - y));
                if (Material == TankMaterial.Granular)
                    for (var row = 0; row * 6 + y + 3 < body.Bottom; row++)
                        for (var x = body.X + 3 + (row % 2) * 3; x < body.Right; x += 6)
                            context.DrawEllipse(Granule, null, new Point(x, y + 3 + row * 6), .8, .8);
                if (reading.NormalizedLevel < 1)
                    context.DrawLine(Surface, new Point(body.X, y), new Point(body.Right, y));
            }
        }
        context.DrawGeometry(null, RimFor(reading?.State), geometry);
        if (reading is not { HasLevel: true }) Label(context, "—", body.Center.X, body.Center.Y, Text, 40, true, 20);
        if (reading is not { RangeValid: true }) return;
        var tickCount = body.Height < 70 ? 2 : 4;
        for (var i = 0; i <= tickCount; i++)
        {
            var fraction = (double)i / tickCount;
            var y = TankLevelModel.SurfaceY(body, fraction);
            context.DrawLine(Tick, new Point(body.Right + 7, y), new Point(body.Right + 13, y));
            var value = i == tickCount ? reading.Maximum : reading.Minimum + (reading.Maximum - reading.Minimum) * fraction;
            Label(context, value.ToString("F" + DecimalPlaces, CultureInfo.InvariantCulture), body.Right + 16, y, Muted, 240 - body.Right - 17);
        }
        if (reading.VisibleThresholds is not { } t) return;
        var marks = ThresholdMarks(t);
        if (marks.Length == 0) return;
        var positions = marks.Select(m => TankLevelModel.SurfaceY(body, TankLevelModel.Normalize(reading.Minimum, reading.Maximum, m.Value))).ToArray();
        var labels = (double[])positions.Clone();
        for (var i = 1; i < labels.Length; i++) labels[i] = Math.Max(labels[i], labels[i - 1] + 12);
        var shift = Math.Max(0, labels[^1] - 163);
        for (var i = 0; i < marks.Length; i++)
        {
            var mark = marks[i];
            var labelY = labels[i] - shift;
            var y = positions[i];
            var x = body.X - 7;
            context.DrawLine(mark.Critical ? CriticalPen : LowPen, new Point(body.X - 2, y), new Point(x, y));
            context.DrawLine(mark.Critical ? CriticalPen : LowPen, new Point(x, y), new Point(x - 9, labelY));
            Label(context, mark.Label, x - 24, labelY, mark.Critical ? Red : Amber, 17);
        }
    }

    internal static (string Label, double Value, bool Critical)[] ThresholdMarks(TankThresholds thresholds)
    {
        var marks = new List<(string Label, double Value, bool Critical)>(4);
        if (thresholds.HighHighLimit is { } hh) marks.Add(("HH", hh, true));
        if (thresholds.HighLimit is { } h) marks.Add(("H", h, false));
        if (thresholds.LowLimit is { } l) marks.Add(("L", l, false));
        if (thresholds.LowLowLimit is { } ll) marks.Add(("LL", ll, true));
        return marks.ToArray();
    }

    private static void Label(DrawingContext context, string value, double x, double y, IBrush brush, double maxWidth, bool centered = false, double fontSize = 9)
    {
        var text = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, fontSize, brush);
        // Bound very long engineering-unit labels without distorting the geometry.
        if (text.Width > maxWidth)
            text = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, Math.Max(.1, fontSize * maxWidth / text.Width), brush);
        context.DrawText(text, new Point(centered ? x - text.Width / 2 : x, y - text.Height / 2));
    }
}
