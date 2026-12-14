using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 dot-matrix renderer. Applications should use LedMatrixDisplay or LedMarqueeDisplay.</summary>
public sealed class LedMatrixDial : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<LedMatrixDial, string>(nameof(Text), string.Empty);
    public static readonly StyledProperty<LedMatrixSize> MatrixSizeProperty =
        AvaloniaProperty.Register<LedMatrixDial, LedMatrixSize>(nameof(MatrixSize), LedMatrixSize.Font5x7);
    public static readonly StyledProperty<int> CharacterSpacingProperty =
        AvaloniaProperty.Register<LedMatrixDial, int>(nameof(CharacterSpacing), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<IBrush> LedBrushProperty =
        AvaloniaProperty.Register<LedMatrixDial, IBrush>(nameof(LedBrush), Brushes.Red);
    public static readonly StyledProperty<double> BrightnessProperty =
        AvaloniaProperty.Register<LedMatrixDial, double>(nameof(Brightness), .9, validate: v => v is >= 0 and <= 1);

    private static readonly IBrush UnlitBrush = new SolidColorBrush(Color.Parse("#29322D"));

    static LedMatrixDial()
    {
        AffectsMeasure<LedMatrixDial>(TextProperty, MatrixSizeProperty, CharacterSpacingProperty);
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
        return new Size(Math.Min(availableSize.Width, columns * LedMatrixLayout.NominalPitch),
            Math.Min(availableSize.Height, LedMatrixFont.Rows(MatrixSize) * LedMatrixLayout.NominalPitch));
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var text = Text ?? string.Empty;
        var layout = LedMatrixLayout.Create(text.Length, MatrixSize, CharacterSpacing, Bounds.Width, Bounds.Height);
        if (layout.Cells == 0) return;
        var pitch = layout.Pitch;
        var radius = pitch * .36;
        var top = (Bounds.Height - layout.Rows * pitch) / 2;
        using var clip = context.PushClip(new Rect(0, 0, Bounds.Width, Bounds.Height));
        for (var row = 0; row < layout.Rows; row++)
            for (var column = 0; column < layout.GridColumns; column++)
                context.DrawEllipse(UnlitBrush, null, new Point((column + .5) * pitch, top + (row + .5) * pitch), radius, radius);

        if (Brightness <= 0) return;
        using var lit = context.PushOpacity(Brightness);
        for (var cell = 0; cell < layout.Cells; cell++)
        {
            var glyph = LedMatrixFont.Glyph(layout.CharacterAt(text, cell));
            var offset = cell * (layout.Columns + layout.Spacing);
            for (var row = 0; row < layout.Rows; row++)
                for (var column = 0; column < layout.Columns; column++)
                    if (LedMatrixFont.IsLit(glyph, MatrixSize, column, row))
                        context.DrawEllipse(LedBrush, null, new Point((offset + column + .5) * pitch, top + (row + .5) * pitch), radius, radius);
        }
    }
}
