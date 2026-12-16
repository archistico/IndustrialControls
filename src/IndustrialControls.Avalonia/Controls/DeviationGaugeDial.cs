using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive Industrial90 template renderer for a signed deviation bar and its zero reference.</summary>
public sealed class DeviationGaugeDial : Control
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, double>(nameof(Minimum), -100);
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, double>(nameof(Maximum), 100);
    public static readonly StyledProperty<double> EffectiveDeviationProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, double>(nameof(EffectiveDeviation));
    public static readonly StyledProperty<double> DeadbandProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, double>(nameof(Deadband));
    public static readonly StyledProperty<GaugeStatus> StatusProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, GaugeStatus>(nameof(Status), GaugeStatus.Unavailable);
    public static readonly StyledProperty<IBrush?> StatusBrushProperty =
        AvaloniaProperty.Register<DeviationGaugeDial, IBrush?>(nameof(StatusBrush));

    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double EffectiveDeviation { get => GetValue(EffectiveDeviationProperty); set => SetValue(EffectiveDeviationProperty, value); }
    public double Deadband { get => GetValue(DeadbandProperty); set => SetValue(DeadbandProperty, value); }
    public GaugeStatus Status { get => GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
    public IBrush? StatusBrush { get => GetValue(StatusBrushProperty); set => SetValue(StatusBrushProperty, value); }

    private static readonly IImmutableBrush Track = new ImmutableSolidColorBrush(Color.Parse("#252A2C"));
    private static readonly IImmutableBrush Band = new ImmutableSolidColorBrush(Color.Parse("#345446"));
    private static readonly IImmutableBrush Reference = new ImmutableSolidColorBrush(Color.Parse("#F1F1DF"));
    private static readonly IImmutableBrush Label = new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));
    private static readonly ImmutablePen ReferencePen = new(Reference, 2);
    private static readonly ImmutablePen OverflowPen = new(Reference, 2);

    static DeviationGaugeDial() => AffectsRender<DeviationGaugeDial>(MinimumProperty,
        MaximumProperty, EffectiveDeviationProperty, DeadbandProperty, StatusProperty, StatusBrushProperty);

    internal DeviationBarLayout GetBarLayout() =>
        DeviationBarLayout.Create(Minimum, Maximum, EffectiveDeviation, Deadband, Status);

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var width = Bounds.Width;
        if (width <= 16 || Bounds.Height < 54) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        var track = new Rect(7, 7, width - 14, 24);
        context.DrawRectangle(Track, null, track);
        var layout = GetBarLayout();
        if (!layout.HasScale || !layout.HasZero)
        {
            DrawCentered(context, layout.HasScale ? "ZERO OUTSIDE SCALE" : "INVALID SCALE", width / 2, 42);
            return;
        }

        if (!layout.HasReading)
        {
            DrawCentered(context, "NO DATA", width / 2, 12);
            return;
        }

        // The entire drawable domain is the track, not the surrounding bezel.
        double X(double fraction) => track.X + fraction * track.Width;
        var zero = X(layout.Zero);
        if (layout.DeadbandEnd > layout.DeadbandStart)
            context.DrawRectangle(Band, null, new Rect(X(layout.DeadbandStart), track.Y,
                (layout.DeadbandEnd - layout.DeadbandStart) * track.Width, track.Height));
        if (layout.HasReading && layout.FillEnd > layout.FillStart)
            context.DrawRectangle(StatusBrush ?? Reference, null, new Rect(X(layout.FillStart), track.Y + 2,
                (layout.FillEnd - layout.FillStart) * track.Width, track.Height - 4));
        // Clamp the marker stroke only, so endpoint references stay visible.
        var marker = Math.Clamp(zero, track.X + 1, track.Right - 1);
        context.DrawLine(ReferencePen, new Point(marker, track.Y), new Point(marker, track.Bottom));
        if (layout.OverflowDirection != 0)
        {
            var direction = layout.OverflowDirection;
            var tip = direction < 0 ? track.X + 2 : track.Right - 2;
            var back = tip - direction * Math.Min(9, track.Width / 3);
            var y = track.Y + track.Height / 2;
            context.DrawLine(OverflowPen, new Point(back, y - 6), new Point(tip, y));
            context.DrawLine(OverflowPen, new Point(tip, y), new Point(back, y + 6));
        }

        var setpoint = Text("SETPOINT");
        if (zero - setpoint.Width / 2 < 7 || zero + setpoint.Width / 2 > width - 7)
            setpoint = Text("0");
        var left = Math.Clamp(zero - setpoint.Width / 2, 0, Math.Max(0, width - setpoint.Width));
        context.DrawText(setpoint, new Point(left, 42));
        var neg = Text("NEG");
        var pos = Text("POS");
        if (Minimum < 0 && 7 + neg.Width + 5 < left)
            context.DrawText(neg, new Point(7, 42));
        if (Maximum > 0 && left + setpoint.Width + 5 < width - 7 - pos.Width)
            context.DrawText(pos, new Point(width - 7 - pos.Width, 42));
    }

    private static FormattedText Text(string text) => new(text, CultureInfo.InvariantCulture,
        FlowDirection.LeftToRight, Typeface.Default, 9, Label);

    private void DrawCentered(DrawingContext context, string label, double center, double y)
    {
        var text = Text(label);
        if (text.Width <= Bounds.Width)
            context.DrawText(text, new Point(Math.Clamp(center - text.Width / 2, 0, Bounds.Width - text.Width), y));
    }
}
