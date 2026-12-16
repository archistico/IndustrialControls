using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive scale and independently shaped SP/PV marks for the slider theme.</summary>
public sealed class IndustrialSliderScale : Control
{
    public static readonly StyledProperty<SliderFeedbackReading?> ReadingProperty = AvaloniaProperty.Register<IndustrialSliderScale, SliderFeedbackReading?>(nameof(Reading));
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<IndustrialSliderScale, double>(nameof(Minimum));
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<IndustrialSliderScale, double>(nameof(Maximum), 100);
    public static readonly StyledProperty<int> DivisionsProperty = AvaloniaProperty.Register<IndustrialSliderScale, int>(nameof(Divisions), 4, validate: v => v is >= 1 and <= 20);
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<IndustrialSliderScale, Orientation>(nameof(Orientation));
    public static readonly StyledProperty<bool> IsDirectionReversedProperty = AvaloniaProperty.Register<IndustrialSliderScale, bool>(nameof(IsDirectionReversed));
    public SliderFeedbackReading? Reading { get => GetValue(ReadingProperty); set => SetValue(ReadingProperty, value); }
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public int Divisions { get => GetValue(DivisionsProperty); set => SetValue(DivisionsProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public bool IsDirectionReversed { get => GetValue(IsDirectionReversedProperty); set => SetValue(IsDirectionReversedProperty, value); }
    private static readonly IImmutableBrush Text = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IImmutableBrush Green = new ImmutableSolidColorBrush(Color.Parse("#58D46C"));
    private static readonly IImmutableBrush Blue = new ImmutableSolidColorBrush(Color.Parse("#81B3D2"));
    private static readonly IImmutableBrush Amber = new ImmutableSolidColorBrush(Color.Parse("#E3C83B"));
    private static readonly ImmutablePen TickPen = new(new ImmutableSolidColorBrush(Color.Parse("#969DA1")), 1);
    private static readonly ImmutablePen SpPen = new(Green, 2);
    private static readonly ImmutablePen PvPen = new(Blue, 2);
    private static readonly ImmutablePen WarningPen = new(Amber, 2);

    static IndustrialSliderScale()
    {
        AffectsRender<IndustrialSliderScale>(ReadingProperty, MinimumProperty, MaximumProperty, DivisionsProperty, OrientationProperty, IsDirectionReversedProperty);
        AffectsMeasure<IndustrialSliderScale>(OrientationProperty);
    }

    protected override Size MeasureOverride(Size availableSize) => Orientation == Orientation.Horizontal
        ? new(Math.Min(280, availableSize.Width), Math.Min(44, availableSize.Height))
        : new(Math.Min(100, availableSize.Width), Math.Min(220, availableSize.Height));

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var vertical = Orientation == Orientation.Vertical;
        var length = vertical ? Bounds.Height : Bounds.Width;
        var cross = vertical ? Bounds.Width : Bounds.Height;
        if (length <= 50 || cross < 30 || IndustrialSliderModel.Normalize(Minimum, Minimum, Maximum) is null) return;
        // Both views have 12 DIP track margins plus a 12 DIP half-thumb.
        const double inset = 24;
        double Axis(double n) => inset + (length - 2 * inset) * IndustrialSliderModel.AxisFraction(n, vertical, IsDirectionReversed);
        Point P(double axis, double across) => vertical ? new(across, axis) : new(axis, across);
        using var clip = context.PushClip(new Rect(Bounds.Size));
        context.DrawLine(TickPen, P(inset, 18), P(length - inset, 18));
        for (var i = 0; i <= Divisions; i++)
        {
            var n = (double)i / Divisions;
            var a = Axis(n);
            context.DrawLine(TickPen, P(a, 18), P(a, 23));
            // Avoid intermediate labels when there is insufficient room.
            if (i != 0 && i != Divisions && (length - 2 * inset) / Divisions < (vertical ? 24 : 70)) continue;
            var label = (Minimum + n * (Maximum - Minimum)).ToString("G5", CultureInfo.InvariantCulture);
            var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 9, Text);
            var x = vertical ? 27 : Math.Clamp(a - text.Width / 2, 0, Math.Max(0, Bounds.Width - text.Width));
            var y = vertical ? a - text.Height / 2 : 25;
            context.DrawText(text, new Point(x, y));
        }
        if (Reading is not { } reading) return;
        if (reading.NormalizedSetpoint is double sp && reading.NormalizedFeedback is double pv &&
            reading.State == SliderFeedbackState.Deviation)
            context.DrawLine(WarningPen, P(Axis(sp), 12), P(Axis(pv), 12));
        if (reading.NormalizedSetpoint is double s)
        {
            var a = Axis(s);
            // SP: open chevron, above/left of the scale line.
            context.DrawLine(SpPen, P(a - 5, 2), P(a, 9));
            context.DrawLine(SpPen, P(a, 9), P(a + 5, 2));
        }
        if (reading.NormalizedFeedback is double f)
        {
            var a = Axis(f);
            var pen = reading.State == SliderFeedbackState.Normal ? PvPen : WarningPen;
            // PV: diamond, distinguishable from SP even in monochrome.
            context.DrawLine(pen, P(a, 10), P(a + 4, 14));
            context.DrawLine(pen, P(a + 4, 14), P(a, 18));
            context.DrawLine(pen, P(a, 18), P(a - 4, 14));
            context.DrawLine(pen, P(a - 4, 14), P(a, 10));
        }
    }
}
