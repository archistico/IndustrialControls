using Avalonia;
using Avalonia.Controls;

namespace IndustrialControls.Avalonia.Controls;

// Keep the rim square for circular bezels without constraining the title or unit.
internal sealed class BezelFrame : Decorator
{
    public static readonly StyledProperty<InstrumentBezelShape> ShapeProperty =
        InstrumentBezel.ShapeProperty.AddOwner<BezelFrame>();

    public InstrumentBezelShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    static BezelFrame() => AffectsMeasure<BezelFrame>(ShapeProperty);

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (Shape != InstrumentBezelShape.Circular) return size;

        // The diagonal of the padded rectangular content fits inside the rim.
        var diameter = Math.Ceiling(double.Hypot(size.Width, size.Height));
        diameter = Math.Min(diameter, Math.Min(availableSize.Width, availableSize.Height));
        return new Size(diameter, diameter);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Shape != InstrumentBezelShape.Circular) return base.ArrangeOverride(finalSize);

        var side = Math.Min(finalSize.Width, finalSize.Height);
        Child?.Arrange(new Rect((finalSize.Width - side) / 2, (finalSize.Height - side) / 2, side, side));
        return finalSize;
    }
}
