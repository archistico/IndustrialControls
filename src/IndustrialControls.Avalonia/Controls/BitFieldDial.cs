using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 renderer for passive bit cells; no input or timers.</summary>
public sealed class BitFieldDial : Control
{
    public static readonly StyledProperty<IReadOnlyList<BitFieldReading>> ReadingsProperty = AvaloniaProperty.Register<BitFieldDial, IReadOnlyList<BitFieldReading>>(nameof(Readings), Array.Empty<BitFieldReading>());
    public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<BitFieldDial, int>(nameof(Columns), 8, validate: v => v is >= 1 and <= 64);
    public static readonly StyledProperty<LedDisplayColor> LedColorProperty = AvaloniaProperty.Register<BitFieldDial, LedDisplayColor>(nameof(LedColor), LedDisplayColor.Green);
    public IReadOnlyList<BitFieldReading> Readings { get => GetValue(ReadingsProperty); set => SetValue(ReadingsProperty, value); }
    public int Columns { get => GetValue(ColumnsProperty); set => SetValue(ColumnsProperty, value); }
    public LedDisplayColor LedColor { get => GetValue(LedColorProperty); set => SetValue(LedColorProperty, value); }
    private static IImmutableBrush Brush(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IImmutableBrush Interior = Brush("#111416"), Text = Brush("#E5E7DE"), Muted = Brush("#A8ADA8"), Off = Brush("#29322D"), Unknown = Brush("#E3C83B");
    private static readonly IImmutableBrush Green = Brush("#58D46C"), Red = Brush("#F14C4C"), Amber = Brush("#FFB238"), Blue = Brush("#57A8E8"), White = Brush("#F1F1DF");
    private static readonly ImmutablePen Rim = new(Brush("#555D60"), 1), LensRim = new(Brush("#969DA1"), 1), Cross = new(Interior, 1.5);
    private int _lastCount;
    private int EffectiveColumns => Math.Min(Columns, Math.Max(1, Readings.Count));
    private Size NaturalSize => new(EffectiveColumns * 58, Math.Max(1, (Readings.Count + EffectiveColumns - 1) / EffectiveColumns) * 65);
    static BitFieldDial()
    {
        AffectsMeasure<BitFieldDial>(ColumnsProperty);
        ReadingsProperty.Changed.AddClassHandler<BitFieldDial>((c, _) =>
        {
            if (c._lastCount == c.Readings.Count) return;
            c._lastCount = c.Readings.Count;
            c.InvalidateMeasure();
        });
        AffectsRender<BitFieldDial>(ReadingsProperty, ColumnsProperty, LedColorProperty);
    }
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(NaturalSize.Width, availableSize.Width), Math.Min(NaturalSize.Height, availableSize.Height));
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = NaturalSize;
        var scale = Math.Min(Bounds.Width / size.Width, Bounds.Height / size.Height);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale, (Bounds.Width - size.Width * scale) / 2, (Bounds.Height - size.Height * scale) / 2));
        var lit = LedColor switch { LedDisplayColor.Red => Red, LedDisplayColor.Amber => Amber, LedDisplayColor.Blue => Blue, LedDisplayColor.White => White, _ => Green };
        for (var i = 0; i < Readings.Count; i++)
        {
            var bit = Readings[i];
            var x = i % EffectiveColumns * 58;
            var y = i / EffectiveColumns * 65;
            context.DrawRectangle(Interior, Rim, new Rect(x + 2, y + 2, 54, 61), 2, 2);
            Label(context, bit.Index.ToString(CultureInfo.InvariantCulture), new Rect(x + 3, y + 4, 52, 13), 10, Muted);
            context.DrawEllipse(bit.State == BitFieldState.On ? lit : bit.State == BitFieldState.Unknown ? Unknown : Off, LensRim, new Point(x + 29, y + 32), 12, 12);
            if (bit.State == BitFieldState.Unknown)
            {
                context.DrawLine(Cross, new Point(x + 22, y + 25), new Point(x + 36, y + 39));
                context.DrawLine(Cross, new Point(x + 36, y + 25), new Point(x + 22, y + 39));
            }
            Label(context, bit.Label, new Rect(x + 3, y + 50, 52, 12), 8, Text);
        }
    }
    private static void Label(DrawingContext context, string label, Rect area, double fontSize, IBrush brush)
    {
        if (string.IsNullOrEmpty(label)) return;
        using var clip = context.PushClip(area);
        var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, fontSize, brush);
        if (text.Width > area.Width - 2 && text.Width > 0)
            text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, Math.Max(6, fontSize * (area.Width - 2) / text.Width), brush);
        context.DrawText(text, new Point(area.X + Math.Max(0, (area.Width - text.Width) / 2), area.Y + (area.Height - text.Height) / 2));
    }
}
