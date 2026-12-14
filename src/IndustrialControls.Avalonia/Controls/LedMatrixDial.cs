using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 dot-matrix renderer. Applications should use LedMatrixDisplay or LedMarqueeDisplay.</summary>
public sealed class LedMatrixDial : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<LedMatrixDial, string>(nameof(Text), string.Empty);
    public static readonly StyledProperty<LedMatrixSize> MatrixSizeProperty =
        AvaloniaProperty.Register<LedMatrixDial, LedMatrixSize>(nameof(MatrixSize), LedMatrixSize.Font7x9, coerce: (_, _) => LedMatrixSize.Font7x9);
    public static readonly StyledProperty<int> CharacterSpacingProperty =
        AvaloniaProperty.Register<LedMatrixDial, int>(nameof(CharacterSpacing), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<IBrush> LedBrushProperty =
        AvaloniaProperty.Register<LedMatrixDial, IBrush>(nameof(LedBrush), Brushes.Red);
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<LedMatrixDial, double>(nameof(Brightness), .9, validate: v => v is >= 0 and <= 1);

    private static readonly IBrush UnlitBrush = new ImmutableSolidColorBrush(Color.Parse("#29322D"));

    static LedMatrixDial()
    {
        AffectsMeasure<LedMatrixDial>(MatrixSizeProperty, CharacterSpacingProperty);
        TextProperty.Changed.AddClassHandler<LedMatrixDial>((dial, change) =>
        {
            // Moving a fixed-size marquee window needs only a paint pass.
            if (dial.TemplatedParent is not LedMarqueeDisplay ||
                (change.OldValue as string)?.Length != (change.NewValue as string)?.Length)
                dial.InvalidateMeasure();
        });
        AffectsRender<LedMatrixDial>(TextProperty, MatrixSizeProperty, CharacterSpacingProperty, LedBrushProperty, BrightnessProperty);
    }

    public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public LedMatrixSize MatrixSize { get => GetValue(MatrixSizeProperty); set => SetValue(MatrixSizeProperty, value); }
    public int CharacterSpacing { get => GetValue(CharacterSpacingProperty); set => SetValue(CharacterSpacingProperty, value); }
    public IBrush LedBrush { get => GetValue(LedBrushProperty); set => SetValue(LedBrushProperty, value); }
    public double Brightness { get => GetValue(BrightnessProperty); set => SetValue(BrightnessProperty, value); }

    protected override Size MeasureOverride(Size availableSize)
    {
        // An auto-sized marquee must not feed its fitted window back into its preferred width.
        var cells = TemplatedParent is LedMarqueeDisplay { AutoFitVisibleCharacters: true } marquee
            ? marquee.VisibleCharacters
            : Math.Clamp(Text?.Length ?? 0, 1, LedMatrixLayout.MaximumCells);
        var columns = LedMatrixLayout.ContentColumns(cells, LedMatrixFont.Columns(MatrixSize), CharacterSpacing);
        var width = Math.Min(availableSize.Width, Math.Ceiling(columns * LedMatrixLayout.NominalPitch));
        var lines = Lines(width).Length;
        return new Size(width, Math.Min(availableSize.Height, 30 + (lines - 1) * RowStep));
    }

    // Match a 30 DIP slot and a 1 DIP gap, including wrapped static messages.
    internal const double RowStep = 31;
    private const double InkHeight = 9 * LedMatrixLayout.NominalPitch;
    private string? _source;
    private int _capacity;
    private string[] _lines = [];

    private string[] Lines(double width)
    {
        var text = Text ?? string.Empty;
        var capacity = LedMatrixLayout.CreateStandard(LedMatrixLayout.MaximumCells, CharacterSpacing, width, 30).Cells;
        if (_source == text && _capacity == capacity) return _lines;
        _source = text;
        _capacity = capacity;
        if (TemplatedParent is LedMarqueeDisplay || capacity == 0 || text.AsSpan().TrimEnd().Length <= capacity)
        {
            if (_lines.Length != 1) _lines = new string[1];
            _lines[0] = text;
            return _lines;
        }

        var remaining = text.AsSpan(0, Math.Min(text.Length, LedMatrixLayout.MaximumCells)).TrimEnd();
        var result = new List<string>();
        while (remaining.Length > capacity)
        {
            var end = remaining[..(capacity + 1)].LastIndexOf(' ');
            if (end <= 0) end = capacity;
            result.Add(remaining[..end].ToString());
            remaining = remaining[end..].TrimStart();
        }
        if (!remaining.IsEmpty) result.Add(remaining.ToString());
        return _lines = result.ToArray();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var lines = Lines(Bounds.Width);
        var rows = Math.Min(lines.Length, (int)Math.Floor((Bounds.Height + RowStep - InkHeight + 1e-9) / RowStep));
        if (rows < 1) return;
        var top = (Bounds.Height - (rows - 1) * RowStep - InkHeight) / 2;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        for (var i = 0; i < rows; i++)
        {
            var text = lines[i];
            var layout = LedMatrixLayout.CreateStandard(text.AsSpan().TrimEnd().Length,
                CharacterSpacing, Bounds.Width, Bounds.Height);
            if (layout.Cells == 0) return;
            if (i == rows - 1 && (rows < lines.Length || Text?.Length > LedMatrixLayout.MaximumCells))
                layout = layout with { IsTruncated = true };
            DrawRow(context, text, layout, top + i * RowStep);
        }
    }

    private void DrawRow(DrawingContext context, string text, LedMatrixLayout layout, double top)
    {
        var pitch = layout.Pitch;
        var radius = pitch * .36;
        var spacing = layout.Columns + layout.Spacing;
        var color = LedBrush;
        var brightness = Brightness;
        if (brightness is > 0 and < 1 && color is ISolidColorBrush solid)
        {
            color = new ImmutableSolidColorBrush(solid.Color, solid.Opacity * brightness);
            brightness = 1;
        }
        // Submit each diode once, including the unlit gutter around the 5x7 ink.
        // A marquee changes the glyphs every tick, never the number of grid columns.
        Span<ulong> glyphs = stackalloc ulong[layout.Cells];
        for (var i = 0; i < glyphs.Length; i++)
            glyphs[i] = LedMatrixFont.Glyph(layout.CharacterAt(text, i));

        for (var row = 0; row < layout.Rows; row++)
        {
            var y = top + (row + .5) * pitch;
            for (var column = 0; column < layout.GridColumns; column++)
            {
                var cell = column / spacing;
                var lit = brightness > 0 && cell < glyphs.Length &&
                    LedMatrixFont.IsLit(glyphs[cell], LedMatrixSize.Font7x9, column % spacing, row);
                var point = new Point((column + .5) * pitch, y);
                if (lit && brightness < 1)
                {
                    using var opacity = context.PushOpacity(brightness);
                    context.DrawEllipse(color, null, point, radius, radius);
                }
                else context.DrawEllipse(lit ? color : UnlitBrush, null, point, radius, radius);
            }
        }
    }
}
