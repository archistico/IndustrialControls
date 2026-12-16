using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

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
            if (dial.ScrollCells > 0)
            {
                dial.ResetScroll();
                return;
            }
            // Same-width values need no layout unless word wrapping can change.
            var length = (change.NewValue as string)?.Length ?? 0;
            if ((change.OldValue as string)?.Length != length ||
                (dial.TemplatedParent is not LedMarqueeDisplay && length > dial._measuredCapacity))
                dial.InvalidateMeasure();
        });
        AffectsRender<LedMatrixDial>(TextProperty, MatrixSizeProperty, CharacterSpacingProperty, LedBrushProperty, BrightnessProperty);
    }

    public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public LedMatrixSize MatrixSize { get => GetValue(MatrixSizeProperty); set => SetValue(MatrixSizeProperty, value); }
    public int CharacterSpacing { get => GetValue(CharacterSpacingProperty); set => SetValue(CharacterSpacingProperty, value); }
    public IBrush LedBrush { get => GetValue(LedBrushProperty); set => SetValue(LedBrushProperty, value); }
    public double Brightness { get => GetValue(BrightnessProperty); set => SetValue(BrightnessProperty, value); }

    private SharedControlTimer? _scrollTimer;
    private int _scrollCells;
    private int _offset;
    private string _loop = string.Empty;
    internal string WindowText { get; private set; } = string.Empty;
    internal bool IsScrolling => _scrollTimer?.IsEnabled == true;

    // Fixed single-line windows keep the complete status in Text for consumers.
    internal int ScrollCells
    {
        get => _scrollCells;
        set
        {
            if (_scrollCells == value) return;
            _scrollCells = value;
            ResetScroll();
            InvalidateMeasure();
        }
    }

    private void ResetScroll()
    {
        _offset = 0;
        var text = Text ?? string.Empty;
        _loop = ScrollCells > 0 && text.Length > ScrollCells ? text + "   " : string.Empty;
        WindowText = _loop.Length == 0 ? text : text[..ScrollCells];
        if (_loop.Length > 0 && _scrollTimer is null)
        {
            _scrollTimer = new SharedControlTimer(Dispatcher) { Interval = TimeSpan.FromMilliseconds(200) };
            _scrollTimer.Tick += (_, _) => { if (IsEffectivelyVisible) AdvanceScroll(); };
            AttachedToVisualTree += (_, _) => UpdateScrollTimer();
        }
        UpdateScrollTimer();
        InvalidateVisual();
    }

    private void UpdateScrollTimer()
    {
        if (_scrollTimer is null) return;
        if (_loop.Length > 0 && this.IsAttachedToVisualTree())
        {
            if (!_scrollTimer.IsEnabled) _scrollTimer.Start();
        }
        else _scrollTimer.Stop();
    }

    internal void AdvanceScroll()
    {
        if (_loop.Length == 0) return;
        _offset = (_offset + 1) % _loop.Length;
        var first = Math.Min(ScrollCells, _loop.Length - _offset);
        WindowText = string.Concat(_loop.AsSpan(_offset, first), _loop.AsSpan(0, ScrollCells - first));
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // An auto-sized marquee must not feed its fitted window back into its preferred width.
        var cells = ScrollCells > 0 ? ScrollCells : TemplatedParent is LedMarqueeDisplay { AutoFitVisibleCharacters: true } marquee
            ? marquee.VisibleCharacters
            : Math.Clamp(Text?.Length ?? 0, 1, LedMatrixLayout.MaximumCells);
        var columns = LedMatrixLayout.ContentColumns(cells, LedMatrixFont.Columns(MatrixSize), CharacterSpacing);
        var width = Math.Min(availableSize.Width, Math.Ceiling(columns * LedMatrixLayout.NominalPitch));
        var lines = Lines(width).Length;
        _measuredCapacity = _capacity;
        return new Size(width, Math.Min(availableSize.Height, 30 + (lines - 1) * RowStep));
    }

    // Match a 30 DIP slot and a 1 DIP gap, including wrapped static messages.
    internal const double RowStep = 31;
    private const double InkHeight = 9 * LedMatrixLayout.NominalPitch;
    private string? _source;
    private int _capacity;
    private int _measuredCapacity;
    private string[] _lines = [];

    private string[] Lines(double width)
    {
        if (ScrollCells > 0)
        {
            if (_lines.Length != 1) _lines = new string[1];
            _lines[0] = WindowText;
            _source = null;
            return _lines;
        }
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
        if (rows < 1) { ReleaseRaster(); return; }
        var top = (Bounds.Height - (rows - 1) * RowStep - InkHeight) / 2;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        for (var i = 0; i < rows; i++)
        {
            var text = lines[i];
            var layout = LedMatrixLayout.CreateStandard(text.AsSpan().TrimEnd().Length,
                CharacterSpacing, Bounds.Width, Bounds.Height);
            if (layout.Cells == 0) { ReleaseRaster(); return; }
            if (i == rows - 1 && (rows < lines.Length || Text?.Length > LedMatrixLayout.MaximumCells))
                layout = layout with { IsTruncated = true };
            if (rows == 1 && LedBrush is ISolidColorBrush solid && DrawRaster(context, text, layout, top, solid))
                return;
            ReleaseRaster();
            DrawRow(context, text, layout, top + i * RowStep);
        }
    }

    private LedMatrixRaster? _raster;
    internal int RasterUpdates => _raster?.Updates ?? 0;

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _scrollTimer?.Stop();
        ReleaseRaster();
        base.OnDetachedFromVisualTree(e);
    }

    private void ReleaseRaster()
    {
        _raster?.Dispose();
        _raster = null;
    }

    private bool DrawRaster(DrawingContext context, string text, LedMatrixLayout layout, double top, ISolidColorBrush brush)
    {
        var scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        if (scale is < 1 or > 4) return false;
        var origin = Math.Floor(top * scale);
        var grid = new LedMatrixRaster.Grid(layout.GridColumns, layout.Columns + layout.Spacing, scale, top * scale - origin);
        if (grid.Width * grid.Height > LedMatrixRaster.MaxPixels) return false;
        if (_raster is null || !_raster.Matches(grid))
        {
            ReleaseRaster();
            _raster = new LedMatrixRaster(grid);
        }
        var color = brush.Color;
        var alpha = (byte)Math.Round(color.A * brush.Opacity * Brightness);
        _raster.Update(text, layout, Color.FromArgb(alpha, color.R, color.G, color.B), Brightness > 0);
        _raster.Draw(context, origin / scale);
        return true;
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
