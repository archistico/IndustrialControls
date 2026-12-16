using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive mechanical counter windows, based on the 36 × 44 ThumbwheelSwitch cells.</summary>
public sealed class CounterDrumDial : Control
{
    public static readonly StyledProperty<string> TextProperty = AvaloniaProperty.Register<CounterDrumDial, string>(nameof(Text), "");
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<CounterDrumDial, int>(nameof(Digits), 7, validate: v => v is >= 1 and <= 16);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<CounterDrumDial, int>(nameof(DecimalPlaces), 0, validate: v => v is >= 0 and <= 15);
    public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    private static readonly IImmutableBrush Ivory = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE")), Red = new ImmutableSolidColorBrush(Color.Parse("#963B35"));
    private static readonly ImmutablePen Rim = new(new ImmutableSolidColorBrush(Colors.Black), 2);
    private const double CellWidth = 36, CellHeight = 44, Gap = 3, Dot = 10;
    static CounterDrumDial()
    {
        AffectsMeasure<CounterDrumDial>(DigitsProperty, DecimalPlacesProperty);
        AffectsRender<CounterDrumDial>(TextProperty, DigitsProperty, DecimalPlacesProperty);
    }
    private double NaturalWidth => Digits * (CellWidth + Gap) - Gap + (DecimalPlaces > 0 ? Dot : 0);
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(availableSize.Width, NaturalWidth), Math.Min(availableSize.Height, CellHeight));
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width <= 0 || Bounds.Height <= 0 || DecimalPlaces >= Digits) return;
        var characters = (Text ?? "").Replace(".", "", StringComparison.Ordinal);
        if (characters.Length > Digits || characters.Any(c => c is < '0' or > '9')) return;
        characters = characters.PadLeft(Digits);
        var scale = Math.Min(Bounds.Width / NaturalWidth, Bounds.Height / CellHeight);
        if (!double.IsFinite(scale) || scale <= 0) return;
        var x = (Bounds.Width - NaturalWidth * scale) / 2;
        var y = (Bounds.Height - CellHeight * scale) / 2;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        for (var i = 0; i < Digits; i++)
        {
            var fractional = DecimalPlaces > 0 && i >= Digits - DecimalPlaces;
            if (DecimalPlaces > 0 && i == Digits - DecimalPlaces)
            {
                context.DrawEllipse(Ivory, null, new Point(x + Dot * scale / 2, y + CellHeight * scale * .86), 2 * scale, 2 * scale);
                x += Dot * scale;
            }
            var cell = new Rect(x, y, CellWidth * scale, CellHeight * scale);
            context.DrawRectangle(fractional ? Red : Ivory, Rim, cell, scale, scale);
            if (characters[i] != ' ')
            {
                var text = new FormattedText(characters[i].ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Cascadia Mono,Consolas,monospace"), FontStyle.Normal, FontWeight.Bold), 26 * scale, fractional ? Ivory : Brushes.Black);
                using var digitClip = context.PushClip(cell);
                context.DrawText(text, new Point(cell.X + (cell.Width - text.Width) / 2, cell.Y + (cell.Height - text.Height) / 2));
            }
            x += (CellWidth + Gap) * scale;
        }
    }
}
