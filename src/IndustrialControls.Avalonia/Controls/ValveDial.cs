using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Vector rendering helper for ValveIndicator; no operator input.</summary>
public sealed class ValveDial : Control
{
    public static readonly StyledProperty<ValveReading?> ReadingProperty = AvaloniaProperty.Register<ValveDial, ValveReading?>(nameof(Reading));
    public static readonly StyledProperty<ValveKind> KindProperty = AvaloniaProperty.Register<ValveDial, ValveKind>(nameof(Kind));
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<ValveDial, Orientation>(nameof(Orientation));
    public static readonly StyledProperty<bool> ShowPipesProperty = AvaloniaProperty.Register<ValveDial, bool>(nameof(ShowPipes), true);
    public static readonly StyledProperty<bool> ShowActuatorProperty = AvaloniaProperty.Register<ValveDial, bool>(nameof(ShowActuator), true);
    public static readonly StyledProperty<bool> ShowPositionProperty = AvaloniaProperty.Register<ValveDial, bool>(nameof(ShowPosition), true);
    public static readonly StyledProperty<IBrush> StatusBrushProperty = AvaloniaProperty.Register<ValveDial, IBrush>(nameof(StatusBrush), Brushes.Gray);
    public ValveReading? Reading { get => GetValue(ReadingProperty); set => SetValue(ReadingProperty, value); }
    public ValveKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public bool ShowPipes { get => GetValue(ShowPipesProperty); set => SetValue(ShowPipesProperty, value); }
    public bool ShowActuator { get => GetValue(ShowActuatorProperty); set => SetValue(ShowActuatorProperty, value); }
    public bool ShowPosition { get => GetValue(ShowPositionProperty); set => SetValue(ShowPositionProperty, value); }
    public IBrush StatusBrush { get => GetValue(StatusBrushProperty); set => SetValue(StatusBrushProperty, value); }

    private static IImmutableBrush Brush(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IImmutableBrush Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Feedback = Brush("#477E96"), Amber = Brush("#E3C83B");
    private static readonly ImmutablePen Pipe = new(Brush("#969DA1"), 2), Rim = new(Brush("#555D60"), 1), Mark = new(Text, 2);
    private static readonly ImmutablePen CautionRim = new(Amber, 2.5), ErrorRim = new(Brush("#F14C4C"), 2.5);
    internal static ImmutablePen PositionRim(ValveReading? reading) => reading switch
    {
        { PositionQuality: SignalQuality.Bad } or
        { PositionStatus: ValvePositionStatus.BelowRange or ValvePositionStatus.AboveRange } => ErrorRim,
        { EndpointMismatch: true } or { PositionStatus: ValvePositionStatus.Uncertain } => CautionRim,
        _ => Rim
    };

    // Geometry is UI-owned, lazily built once for each dial.
    private Shapes? _shapes;
    private sealed class Shapes
    {
        internal readonly Geometry Left = Polygon(new(40, 43), new(90, 60), new(40, 77));
        internal readonly Geometry Right = Polygon(new(140, 43), new(90, 60), new(140, 77));
        internal readonly Geometry Butterfly = Polygon(new(74, 43), new(90, 54), new(106, 43), new(106, 77), new(90, 66), new(74, 77));
        internal readonly Geometry Actuator = Polygon(new(66, 27), new(66, 19), new(76, 11), new(104, 11), new(114, 19), new(114, 27));
    }
    private static Geometry Polygon(params Point[] points)
    {
        var geometry = new StreamGeometry();
        using (var builder = geometry.Open())
        {
            builder.BeginFigure(points[0], true);
            foreach (var point in points.Skip(1)) builder.LineTo(point);
            builder.EndFigure(true);
        }
        return geometry;
    }

    static ValveDial()
    {
        AffectsRender<ValveDial>(ReadingProperty, KindProperty, OrientationProperty, ShowPipesProperty, ShowActuatorProperty, ShowPositionProperty, StatusBrushProperty);
        AffectsMeasure<ValveDial>(OrientationProperty, ShowPositionProperty);
    }
    private double SymbolWidth => Orientation == Orientation.Horizontal ? 180 : 120;
    private double SymbolHeight => Orientation == Orientation.Horizontal ? 120 : 180;
    private double TotalHeight => SymbolHeight + (ShowPosition ? 16 : 0);
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(SymbolWidth, availableSize.Width), Math.Min(TotalHeight, availableSize.Height));

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width / SymbolWidth, Bounds.Height / TotalHeight);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale, (Bounds.Width - SymbolWidth * scale) / 2, (Bounds.Height - TotalHeight * scale) / 2));
        if (Orientation == Orientation.Vertical)
        {
            using var rotate = context.PushTransform(new Matrix(0, 1, -1, 0, 120, 0));
            DrawSymbol(context);
        }
        else DrawSymbol(context);
        // The state badge and analog scale stay upright regardless of the pipe axis.
        var state = Reading?.DisplayState ?? ValveState.Unknown;
        var center = ValveIndicatorModel.Orient(new Point(90, 60), Orientation);
        if (state == ValveState.Fault || state == ValveState.Unknown || Reading?.StateQuality == SignalQuality.Uncertain)
        {
            var label = state == ValveState.Fault ? "!" : "?";
            context.DrawEllipse(Interior, new Pen(StatusBrush, 1.5), new Point(center.X + 24, center.Y + 24), 9, 9);
            var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 13, Text);
            context.DrawText(text, new Point(center.X + 24 - text.Width / 2, center.Y + 24 - text.Height / 2));
        }
        if (ShowPosition) DrawPosition(context);
    }

    private void DrawSymbol(DrawingContext context)
    {
        var shapes = _shapes ??= new Shapes();
        var state = Reading?.DisplayState ?? ValveState.Unknown;
        var pen = new Pen(StatusBrush, 2.5);
        if (ShowPipes)
        {
            context.DrawLine(Pipe, new Point(10, 60), new Point(40, 60));
            context.DrawLine(Pipe, new Point(140, 60), new Point(170, 60));
            foreach (var x in new[] { 10, 36, 144, 170 }) context.DrawLine(Pipe, new Point(x, 53), new Point(x, 67));
        }
        if (ShowActuator)
        {
            context.DrawLine(Pipe, new Point(90, 27), new Point(90, 60));
            if (Kind == ValveKind.Control) context.DrawGeometry(Interior, Pipe, shapes.Actuator);
            else context.DrawRectangle(Interior, Pipe, new Rect(76, 11, 28, 16));
        }
        var leftFill = state is ValveState.Closed or ValveState.Transit ? StatusBrush : Interior;
        var rightFill = state == ValveState.Closed ? StatusBrush : Interior;
        if (Kind == ValveKind.Butterfly)
        {
            context.DrawLine(Pipe, new Point(40, 60), new Point(74, 60));
            context.DrawLine(Pipe, new Point(106, 60), new Point(140, 60));
            context.DrawEllipse(Interior, pen, new Point(90, 60), 19, 19);
            context.DrawGeometry(state == ValveState.Closed ? StatusBrush : Interior, pen, shapes.Butterfly);
        }
        else
        {
            context.DrawGeometry(leftFill, pen, shapes.Left);
            context.DrawGeometry(rightFill, pen, shapes.Right);
            if (Kind == ValveKind.Ball) context.DrawEllipse(Interior, pen, new Point(90, 60), 10, 10);
            if (Kind == ValveKind.Control) context.DrawEllipse(StatusBrush, null, new Point(90, 60), 3, 3);
        }
        if (state == ValveState.Closed) context.DrawLine(Mark, new Point(90, 48), new Point(90, 72));
        if (state == ValveState.Open) context.DrawLine(pen, new Point(79, 60), new Point(101, 60));
        if (state == ValveState.Transit)
        {
            context.DrawLine(pen, new Point(82, 69), new Point(98, 51));
            context.DrawLine(pen, new Point(91, 51), new Point(98, 51));
        }
        if (state == ValveState.Fault)
        {
            context.DrawLine(pen, new Point(80, 50), new Point(100, 70));
            context.DrawLine(pen, new Point(100, 50), new Point(80, 70));
        }
    }

    private void DrawPosition(DrawingContext context)
    {
        var area = new Rect(10, SymbolHeight + 1, SymbolWidth - 20, 10);
        context.DrawRectangle(Interior, PositionRim(Reading), area);
        if (Reading is not { HasPosition: true } reading)
        {
            context.DrawLine(Rim, new Point(area.X + 3, area.Bottom - 2), new Point(area.Right - 3, area.Y + 2));
            return;
        }
        if (reading.NormalizedPosition > 0)
        {
            using var opacity = context.PushOpacity(reading.PositionQuality == SignalQuality.Uncertain ? .45 : 1);
            context.DrawRectangle(Feedback, null, new Rect(area.X + 1, area.Y + 1, (area.Width - 2) * reading.NormalizedPosition, area.Height - 2));
        }
    }
}
