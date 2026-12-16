using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 template renderer. Use SevenSegmentDisplay in applications.</summary>
public sealed class SevenSegmentDial : Control
{
    public static readonly StyledProperty<string> TextProperty = AvaloniaProperty.Register<SevenSegmentDial, string>(nameof(Text), string.Empty);
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<SevenSegmentDial, string>(nameof(Unit), string.Empty);
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<SevenSegmentDial, int>(nameof(Digits), 6, validate: v => v is >= 1 and <= 16);
    public static readonly StyledProperty<bool> LimitToDigitsProperty = AvaloniaProperty.Register<SevenSegmentDial, bool>(nameof(LimitToDigits));
    public static readonly StyledProperty<IBrush> LedBrushProperty = AvaloniaProperty.Register<SevenSegmentDial, IBrush>(nameof(LedBrush), Brushes.Red);
    public static readonly StyledProperty<double> BrightnessProperty = AvaloniaProperty.Register<SevenSegmentDial, double>(nameof(Brightness), .9, validate: v => v is >= 0 and <= 1);
    public static readonly StyledProperty<int> CharacterSpacingProperty = AvaloniaProperty.Register<SevenSegmentDial, int>(nameof(CharacterSpacing), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<bool> ShowInactiveSegmentsProperty = AvaloniaProperty.Register<SevenSegmentDial, bool>(nameof(ShowInactiveSegments), true);
    public static readonly StyledProperty<double> SegmentThicknessProperty = AvaloniaProperty.Register<SevenSegmentDial, double>(nameof(SegmentThickness), .18, validate: v => v is >= .10 and <= .25);
    public static readonly StyledProperty<double> SegmentSlantProperty = AvaloniaProperty.Register<SevenSegmentDial, double>(nameof(SegmentSlant), .10, validate: v => v is >= 0 and <= .25);

    static SevenSegmentDial()
    {
        AffectsMeasure<SevenSegmentDial>(TextProperty, UnitProperty, DigitsProperty, LimitToDigitsProperty, CharacterSpacingProperty, SegmentSlantProperty);
        AffectsRender<SevenSegmentDial>(TextProperty, UnitProperty, DigitsProperty, LimitToDigitsProperty, LedBrushProperty,
            BrightnessProperty, CharacterSpacingProperty, ShowInactiveSegmentsProperty, SegmentThicknessProperty, SegmentSlantProperty);
    }

    public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public bool LimitToDigits { get => GetValue(LimitToDigitsProperty); set => SetValue(LimitToDigitsProperty, value); }
    public IBrush LedBrush { get => GetValue(LedBrushProperty); set => SetValue(LedBrushProperty, value); }
    public double Brightness { get => GetValue(BrightnessProperty); set => SetValue(BrightnessProperty, value); }
    public int CharacterSpacing { get => GetValue(CharacterSpacingProperty); set => SetValue(CharacterSpacingProperty, value); }
    public bool ShowInactiveSegments { get => GetValue(ShowInactiveSegmentsProperty); set => SetValue(ShowInactiveSegmentsProperty, value); }
    public double SegmentThickness { get => GetValue(SegmentThicknessProperty); set => SetValue(SegmentThicknessProperty, value); }
    public double SegmentSlant { get => GetValue(SegmentSlantProperty); set => SetValue(SegmentSlantProperty, value); }

    private double _geometryThickness = -1;
    private StreamGeometry[] _geometry = [];
    private StreamGeometry? _positiveGeometry;
    private (string? Text, string? Unit, int Digits, bool Limit, bool SeparateUnit) _frameKey;
    private SevenSegmentFrame? _frame;

    internal SevenSegmentFrame Frame()
    {
        // PID and gauge templates supply a bare number and a separate unit.
        // Only gauges reserve digit slots and use the larger gauge type size.
        var separateUnit = IsGaugeReadout || TemplatedParent is PidFaceplate;
        var key = (Text, Unit, Digits, LimitToDigits, separateUnit);
        if (_frame is null || key != _frameKey)
        {
            _frameKey = key;
            var frame = SevenSegmentModel.Create(Text, Unit, Digits, LimitToDigits);
            _frame = separateUnit ? frame with { Unit = Unit ?? string.Empty } : frame;
        }
        return _frame;
    }

    private FormattedText? Label(SevenSegmentFrame frame) =>
        frame.Unit is { Length: > 0 } text
            ? new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                Typeface.Default, IsGaugeReadout ? 32 : 24, LedBrush)
            : null;

    private double NaturalWidth(SevenSegmentFrame frame, FormattedText? label) =>
        SevenSegmentModel.ContentWidth(frame.Glyphs, SegmentSlant, CharacterSpacing) + (label is null ? 0 : 10 + label.Width);

    internal bool IsGaugeReadout => Classes.Contains("gauge-readout") &&
        TemplatedParent is (DigitalGauge or LinearGauge or DeviationGauge or RadialGauge or TankDisplay or ValveIndicator or RotaryKnob or IndustrialSlider);

    internal double ReadoutWidth(SevenSegmentFrame frame, FormattedText? label) => IsGaugeReadout
        ? GaugeReadoutPresentation.ReservedWidth(Digits, SegmentSlant, CharacterSpacing) + (label is null ? 0 : 10 + label.Width)
        : NaturalWidth(frame, label);

    protected override Size MeasureOverride(Size availableSize)
    {
        var frame = Frame();
        var label = Label(frame);
        return new Size(Math.Min(availableSize.Width, ReadoutWidth(frame, label) * .5), Math.Min(availableSize.Height, Math.Max(SevenSegmentModel.Height, label?.Height ?? 0) * .5));
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
        var frame = Frame();
        var label = Label(frame);
        var contentWidth = NaturalWidth(frame, label);
        var width = ReadoutWidth(frame, label);
        if (width <= 0) return;
        var height = Math.Max(SevenSegmentModel.Height, label?.Height ?? 0);
        var scale = Math.Min(Bounds.Width / width, Bounds.Height / height);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(0, 0, Bounds.Width, Bounds.Height));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale,
            Bounds.Width - width * scale, (Bounds.Height - height * scale) / 2));
        EnsureGeometry();
        double x = IsGaugeReadout ? Math.Max(0, width - contentWidth) : 0;
        var y = (height - SevenSegmentModel.Height) / 2;
        foreach (var glyph in frame.Glyphs)
        {
            using (context.PushTransform(new Matrix(1, 0, -SegmentSlant, 1, x + SevenSegmentModel.Height * SegmentSlant, y)))
            {
                if (glyph.PositiveSign)
                {
                    using var signOpacity = context.PushOpacity(Brightness);
                    context.DrawGeometry(LedBrush, null, _positiveGeometry!);
                }
                else
                {
                    if (ShowInactiveSegments)
                    {
                        using var dim = context.PushOpacity(.12 * Brightness);
                        for (var i = 0; i < _geometry.Length; i++)
                            if ((glyph.Mask & (1 << i)) == 0) context.DrawGeometry(LedBrush, null, _geometry[i]);
                    }
                    using var lit = context.PushOpacity(Brightness);
                    for (var i = 0; i < _geometry.Length; i++)
                        if ((glyph.Mask & (1 << i)) != 0) context.DrawGeometry(LedBrush, null, _geometry[i]);
                    if (glyph.DecimalPoint) context.DrawEllipse(LedBrush, null, new Point(53, 78), 3.5, 3.5);
                }
            }
            x += SevenSegmentModel.CellWidth(SegmentSlant, glyph.DecimalPoint) + SevenSegmentModel.Gap(CharacterSpacing);
        }
        if (label is not null)
        {
            using var opacity = context.PushOpacity(Brightness);
            context.DrawText(label, new Point(width - label.Width, height - label.Height));
        }
    }

    private void EnsureGeometry()
    {
        if (_geometryThickness == SegmentThickness) return;
        _geometry = Array.ConvertAll(SevenSegmentModel.Polygons(SegmentThickness), CreateGeometry);
        _positiveGeometry = CreateGeometry(SevenSegmentModel.PositivePolygon(SegmentThickness));
        _geometryThickness = SegmentThickness;
    }

    private static StreamGeometry CreateGeometry(Point[] points)
    {
        var geometry = new StreamGeometry();
        using (var builder = geometry.Open())
        {
            builder.BeginFigure(points[0], true);
            for (var i = 1; i < points.Length; i++) builder.LineTo(points[i]);
            builder.EndFigure(true);
        }
        return geometry;
    }
}
