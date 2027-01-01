using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

internal enum CompactRockerLight { Unlit, Green, Yellow, Red }

/// <summary>Illuminated rocker for the compact IndustrialRockerSwitch. The lens shows the state, the bevel the position.</summary>
internal sealed class CompactRockerDial : Control
{
    public static readonly StyledProperty<bool> IsOnProperty =
        AvaloniaProperty.Register<CompactRockerDial, bool>(nameof(IsOn));
    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<CompactRockerDial, bool>(nameof(IsIndeterminate));
    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<CompactRockerDial, bool>(nameof(IsInterlocked));
    public static readonly StyledProperty<bool> IsFaultedProperty =
        AvaloniaProperty.Register<CompactRockerDial, bool>(nameof(IsFaulted));
    public static readonly StyledProperty<bool> ShowRedWhenOffProperty =
        AvaloniaProperty.Register<CompactRockerDial, bool>(nameof(ShowRedWhenOff));

    private static readonly ImmutableSolidColorBrush Bezel = BrushOf("#101214"), Recess = BrushOf("#080A0B"),
        Badge = BrushOf("#101214"), Ink = BrushOf("#F1F1DF"), DarkInk = BrushOf("#101214"), DimInk = BrushOf("#A8ADA8");
    private static readonly IPen BezelPen = new ImmutablePen(BrushOf("#80888C"), 1.5);
    private static readonly IPen SeamPen = new ImmutablePen(BrushOf("#080A0B"), 1.5);

    private readonly SharedControlTimer _blinkTimer;

    static CompactRockerDial()
    {
        AffectsRender<CompactRockerDial>(IsOnProperty, IsIndeterminateProperty, IsInterlockedProperty,
            IsFaultedProperty, ShowRedWhenOffProperty);
        IsFaultedProperty.Changed.AddClassHandler<CompactRockerDial>((dial, _) => dial.RefreshBlinking());
    }

    public CompactRockerDial()
    {
        // Same cadence and phase as a slow-blinking IndustrialLamp.
        _blinkTimer = new SharedControlTimer(Dispatcher, phaseAligned: true) { Interval = TimeSpan.FromMilliseconds(650) };
        _blinkTimer.Tick += (_, _) => InvalidateVisual();
        AttachedToVisualTree += (_, _) => RefreshBlinking();
        DetachedFromVisualTree += (_, _) => _blinkTimer.Stop();
    }

    public bool IsOn { get => GetValue(IsOnProperty); set => SetValue(IsOnProperty, value); }
    public bool IsIndeterminate { get => GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    public bool IsFaulted { get => GetValue(IsFaultedProperty); set => SetValue(IsFaultedProperty, value); }
    public bool ShowRedWhenOff { get => GetValue(ShowRedWhenOffProperty); set => SetValue(ShowRedWhenOffProperty, value); }

    internal bool IsBlinking => _blinkTimer.IsEnabled;

    /// <summary>Fault, unknown and interlock take precedence over ON/OFF.</summary>
    internal CompactRockerLight Light =>
        IsFaulted ? CompactRockerLight.Red :
        IsIndeterminate || IsInterlocked ? CompactRockerLight.Yellow :
        IsOn ? CompactRockerLight.Green :
        ShowRedWhenOff ? CompactRockerLight.Red : CompactRockerLight.Unlit;

    private static ImmutableSolidColorBrush BrushOf(string color) => new(Color.Parse(color));

    private void RefreshBlinking() => _blinkTimer.IsEnabled = IsFaulted && this.IsAttachedToVisualTree();

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var plate = new Rect(Bounds.Size).Deflate(1);
        if (plate.Width < 40 || plate.Height < 60) return;
        context.DrawRectangle(Bezel, BezelPen, plate, 4, 4);
        var rocker = plate.Deflate(5);
        context.DrawRectangle(Recess, null, rocker.Inflate(1), 2, 2);

        var light = Light;
        var lit = light != CompactRockerLight.Unlit && (!IsFaulted || _blinkTimer.PhaseOn);
        var (active, inactive) = light switch
        {
            CompactRockerLight.Green => IndustrialLamp.GetPalette(IndustrialLampColor.Green),
            CompactRockerLight.Yellow => IndustrialLamp.GetPalette(IndustrialLampColor.Yellow),
            CompactRockerLight.Red => IndustrialLamp.GetPalette(IndustrialLampColor.Red),
            _ => (Color.Parse("#4B5154"), Color.Parse("#4B5154"))
        };
        var lens = lit ? active : inactive;
        var half = rocker.Height / 2;
        var top = new Rect(rocker.X, rocker.Y, rocker.Width, half);
        var bottom = new Rect(rocker.X, rocker.Y + half, rocker.Width, half);
        DrawHalf(context, top, lens, IsIndeterminate ? null : IsOn);
        DrawHalf(context, bottom, lens, IsIndeterminate ? null : !IsOn);
        context.DrawLine(SeamPen, top.BottomLeft, top.BottomRight);

        var symbol = new ImmutablePen(lit ? DarkInk : DimInk, 3);
        // Keep the I/O legends clear of the central marker.
        var topY = top.Y + half * .4;
        var bottomY = bottom.Y + half * .6;
        context.DrawLine(symbol, new Point(top.Center.X, topY - 7), new Point(top.Center.X, topY + 7));
        context.DrawEllipse(null, symbol, new Point(bottom.Center.X, bottomY), 6.5, 6.5);
        DrawMarker(context, rocker.Center);
    }

    // As on the full-size rocker, the active half is the brighter one.
    private static void DrawHalf(DrawingContext context, Rect rect, Color lens, bool? active)
    {
        context.DrawRectangle(new ImmutableSolidColorBrush(lens), null, rect);
        if (active == false)
            context.DrawRectangle(new ImmutableSolidColorBrush(Colors.Black, .45), null, rect);
        var edge = new ImmutablePen(new ImmutableSolidColorBrush(active == false ? Colors.Black : Colors.White,
            active is null ? .25 : .5), active is null ? 1 : 2);
        context.DrawRectangle(null, edge, rect.Deflate(3), 2, 2);
    }

    // Shape-coded marks keep the states distinct without color or blinking.
    private void DrawMarker(DrawingContext context, Point center)
    {
        if (!IsFaulted && !IsIndeterminate && !IsInterlocked) return;
        context.DrawEllipse(Badge, new ImmutablePen(Ink, 1), center, 10, 10);
        var pen = new ImmutablePen(Ink, 2.5);
        if (IsFaulted)
        {
            context.DrawLine(pen, center + new Point(0, -6), center + new Point(0, 1.5));
            context.DrawEllipse(Ink, null, center + new Point(0, 5), 1.5, 1.5);
        }
        else if (IsIndeterminate)
            context.DrawLine(pen, center + new Point(-4.5, 4.5), center + new Point(4.5, -4.5));
        else
        {
            // Padlock.
            context.DrawEllipse(null, new ImmutablePen(Ink, 1.5), center + new Point(0, -1.5), 3, 4);
            context.DrawRectangle(Ink, null, new Rect(center.X - 5, center.Y - 1, 10, 7), 1, 1);
        }
    }
}
