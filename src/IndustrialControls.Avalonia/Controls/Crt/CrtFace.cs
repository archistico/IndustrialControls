using System.Globalization;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.Immutable;
using Avalonia.Platform;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Internal CRT04 face with optional CRT06 software optics. Snapshot-driven; no buffer subscriptions or clock.</summary>
internal sealed class CrtFace : Control
{
    private static readonly ImmutableSolidColorBrush Edge = new(Color.Parse("#171C1E"));
    private static readonly ImmutableSolidColorBrush Rim = new(Color.Parse("#687174"));
    private static readonly ImmutableSolidColorBrush Lettering = new(Color.Parse("#E5E7DE"));
    private static readonly ImmutableSolidColorBrush Screw = new(Color.Parse("#AEB7B8"));
    private static readonly ImmutablePen Outline = new(Edge, 2);
    private static readonly ImmutablePen Bevel = new(Rim, 2);
    private readonly CrtTextRenderer _renderer = new();
    private byte[]? _bgra;
    private WriteableBitmap? _bitmap;
    private bool _dirty = true;
    private bool _cursor, _hideBlink;

    internal void SetPhase(bool cursor, bool hideBlink)
    {
        if (_cursor == cursor && _hideBlink == hideBlink) return;
        _cursor = cursor;
        _hideBlink = hideBlink;
        _dirty = true;
        InvalidateVisual();
    }
    private bool _powered = true;
    private CrtOptics _optics = CrtOptics.Fast();
    private CrtOpticalPlan? _opticalPlan;
    internal CrtOpticalPlan? OpticalPlan => _opticalPlan;
    internal CrtOptics Optics => _optics;
    private string _title = "CRT-640 / INDUSTRIAL90";
    internal CrtGeometry Geometry => CrtGeometry.Fit(Bounds.Size);
    internal CrtTextFrame? Frame => _renderer.Frame;
    internal bool HasBitmap => _bitmap is not null;
    internal long BitmapUpdates { get; private set; }

    public CrtFace()
    {
        Focusable = false;
        IsHitTestVisible = false;
        ClipToBounds = true;
        RenderOptions.SetBitmapInterpolationMode(this, BitmapInterpolationMode.None);
    }

    internal void Present(CrtBufferSnapshot snapshot, string title = "CRT-640 / INDUSTRIAL90", bool powered = true)
    {
        ArgumentNullException.ThrowIfNull(title);
        if (_renderer.Present(snapshot) || _cursor || _hideBlink) _dirty = true;
        if (!powered) ReleaseDisplayResources();
        _title = title;
        _powered = powered;
        InvalidateVisual();
    }

    internal void SetOptics(CrtOptics optics)
    {
        if (_optics == optics) return;
        _optics = optics;
        _opticalPlan = null;
        ReleaseBitmap();
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double w = double.IsFinite(availableSize.Width) ? availableSize.Width : CrtGeometry.CaseWidth;
        double h = double.IsFinite(availableSize.Height) ? availableSize.Height : CrtGeometry.CaseHeight;
        return CrtGeometry.Fit(new Size(w, h)).Case.Size;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseDisplayResources();
        base.OnDetachedFromVisualTree(e);
    }

    private void ReleaseDisplayResources()
    {
        ReleaseBitmap();
        _opticalPlan = null;
        _bgra = null;
        _renderer.ReleaseScratch();
    }

    private void ReleaseBitmap() { _bitmap?.Dispose(); _bitmap = null; _dirty = true; }

    // Neutral green remains the reference for CRT04 and the isolated CRT05 probe.
    internal static byte[] ToBgra(CrtTextFrame frame) => CrtOpticalRenderer.Render(frame, default);

    // The span is borrowed until the next composition on this face.
    internal ReadOnlySpan<byte> ComposeFrame()
    {
        _opticalPlan ??= new CrtOpticalPlan(_optics);
        _bgra ??= new byte[CrtTextFrame.PixelCount * 4];
        _renderer.ComposeInto(_opticalPlan, _bgra, _cursor, _hideBlink);
        return _bgra;
    }

    private void UpdateBitmap(WriteableBitmap bitmap)
    {
        ComposeFrame();
        using var target = bitmap.Lock();
        const int stride = CrtTextFrame.Width * 4;
        if (target.RowBytes == stride)
            Marshal.Copy(_bgra!, 0, target.Address, stride * CrtTextFrame.Height);
        else
            for (int y = 0; y < CrtTextFrame.Height; y++)
                Marshal.Copy(_bgra!, y * stride, target.Address + y * target.RowBytes, stride);
        _dirty = false;
        BitmapUpdates++;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var layout = Geometry;
        if (layout.Scale <= 0) return;
        using var transform = context.PushTransform(new Matrix(layout.Scale, 0, 0, layout.Scale, layout.Case.X, layout.Case.Y));
        var metal = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative)
        };
        metal.GradientStops.Add(new GradientStop(Color.Parse("#535B5D"), 0));
        metal.GradientStops.Add(new GradientStop(Color.Parse("#444B4D"), .14));
        metal.GradientStops.Add(new GradientStop(Color.Parse("#303638"), 1));
        context.DrawRectangle(metal, Outline, new Rect(1, 1, 710, 574), 6, 6);
        context.DrawRectangle(Edge, Bevel, new Rect(24, 36, 664, 504), 12, 12);
        context.DrawRectangle(Rim, null, new Rect(31, 43, 650, 490), 5, 5);
        var background = CrtOpticalRenderer.ColorOf(_optics.Phosphor, CrtPixel.Background);
        context.DrawRectangle(_powered ? new ImmutableSolidColorBrush(Color.FromRgb(background.R, background.G, background.B)) : Edge,
            null, CrtGeometry.VirtualScreen);
        if (_powered && _renderer.HasViewport)
        {
            _bitmap ??= new WriteableBitmap(new PixelSize(CrtTextFrame.Width, CrtTextFrame.Height),
                new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
            if (_dirty) UpdateBitmap(_bitmap);
            context.DrawImage(_bitmap, new Rect(0, 0, CrtTextFrame.Width, CrtTextFrame.Height), CrtGeometry.VirtualScreen);
        }
        foreach (var p in new[] { new Point(14, 14), new Point(698, 14), new Point(14, 562), new Point(698, 562) })
        {
            context.DrawEllipse(Screw, Outline, p, 6, 6);
            context.DrawLine(Outline, new Point(p.X - 3, p.Y + 2), new Point(p.X + 3, p.Y - 2));
        }
        DrawLabel(context, _title, 34, 12, 644, 13);
        DrawLabel(context, "DIAGNOSTIC TERMINAL", 34, 550, 430, 11);
        DrawLabel(context, "640 x 480 / 4:3", 520, 550, 158, 11);
    }

    private static void DrawLabel(DrawingContext context, string label, double x, double y, double width, double size)
    {
        if (label.Length == 0) return;
        var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            Typeface.Default, size, Lettering);
        using var clip = context.PushClip(new Rect(x, y, width, 22));
        context.DrawText(text, new Point(x, y));
    }
}
