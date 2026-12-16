using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Spia industriale con stato acceso, colore funzionale e lampeggio opzionale.
/// </summary>
public sealed class IndustrialLamp : TemplatedControl
{
    private readonly SharedControlTimer _blinkTimer;
    private bool _blinkPhase = true;

    public static readonly StyledProperty<bool> IsOnProperty =
        AvaloniaProperty.Register<IndustrialLamp, bool>(nameof(IsOn));

    public static readonly StyledProperty<IndustrialLampColor> LampColorProperty =
        AvaloniaProperty.Register<IndustrialLamp, IndustrialLampColor>(
            nameof(LampColor),
            IndustrialLampColor.Red);

    public static readonly StyledProperty<IndustrialLampShape> ShapeProperty =
        AvaloniaProperty.Register<IndustrialLamp, IndustrialLampShape>(
            nameof(Shape),
            IndustrialLampShape.Round);

    public static readonly StyledProperty<IndustrialLampState> StateProperty =
        AvaloniaProperty.Register<IndustrialLamp, IndustrialLampState>(
            nameof(State),
            IndustrialLampState.Normal);

    public static readonly StyledProperty<double> GlowIntensityProperty =
        AvaloniaProperty.Register<IndustrialLamp, double>(
            nameof(GlowIntensity),
            0.85,
            validate: value => value is >= 0 and <= 1);

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<IndustrialLamp, string?>(nameof(Label));

    public static readonly StyledProperty<bool> ShowLabelProperty =
        AvaloniaProperty.Register<IndustrialLamp, bool>(nameof(ShowLabel), true);

    public static readonly DirectProperty<IndustrialLamp, IBrush> ActiveBrushProperty =
        AvaloniaProperty.RegisterDirect<IndustrialLamp, IBrush>(
            nameof(ActiveBrush),
            control => control.ActiveBrush);

    public static readonly DirectProperty<IndustrialLamp, IBrush> InactiveBrushProperty =
        AvaloniaProperty.RegisterDirect<IndustrialLamp, IBrush>(
            nameof(InactiveBrush),
            control => control.InactiveBrush);

    public static readonly DirectProperty<IndustrialLamp, double> EffectiveOpacityProperty =
        AvaloniaProperty.RegisterDirect<IndustrialLamp, double>(
            nameof(EffectiveOpacity),
            control => control.EffectiveOpacity);

    public static readonly DirectProperty<IndustrialLamp, CornerRadius> LampCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<IndustrialLamp, CornerRadius>(
            nameof(LampCornerRadius),
            control => control.LampCornerRadius);

    private IBrush _activeBrush = Brushes.Red;
    private IBrush _inactiveBrush = new SolidColorBrush(Color.Parse("#351717"));
    private double _effectiveOpacity = 0.28;
    private CornerRadius _lampCornerRadius = new(999);

    static IndustrialLamp()
    {
        IsOnProperty.Changed.AddClassHandler<IndustrialLamp>((control, _) => control.RefreshVisualState());
        LampColorProperty.Changed.AddClassHandler<IndustrialLamp>((control, _) => control.RefreshVisualState());
        ShapeProperty.Changed.AddClassHandler<IndustrialLamp>((control, _) => control.RefreshVisualState());
        StateProperty.Changed.AddClassHandler<IndustrialLamp>((control, _) => control.RefreshBlinking());
        GlowIntensityProperty.Changed.AddClassHandler<IndustrialLamp>((control, _) => control.RefreshVisualState());
    }

    public IndustrialLamp()
    {
        _blinkTimer = new SharedControlTimer(Dispatcher, phaseAligned: true)
        {
            Interval = TimeSpan.FromMilliseconds(650)
        };
        _blinkTimer.Tick += OnBlinkTimerTick;
        AttachedToVisualTree += (_, _) => RefreshBlinking();
        DetachedFromVisualTree += (_, _) => _blinkTimer.Stop();
        RefreshVisualState();
    }

    public bool IsOn
    {
        get => GetValue(IsOnProperty);
        set => SetValue(IsOnProperty, value);
    }

    public IndustrialLampColor LampColor
    {
        get => GetValue(LampColorProperty);
        set => SetValue(LampColorProperty, value);
    }

    public IndustrialLampShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    public IndustrialLampState State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public double GlowIntensity
    {
        get => GetValue(GlowIntensityProperty);
        set => SetValue(GlowIntensityProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public bool ShowLabel
    {
        get => GetValue(ShowLabelProperty);
        set => SetValue(ShowLabelProperty, value);
    }

    public IBrush ActiveBrush
    {
        get => _activeBrush;
        private set => SetAndRaise(ActiveBrushProperty, ref _activeBrush, value);
    }

    public IBrush InactiveBrush
    {
        get => _inactiveBrush;
        private set => SetAndRaise(InactiveBrushProperty, ref _inactiveBrush, value);
    }

    public double EffectiveOpacity
    {
        get => _effectiveOpacity;
        private set => SetAndRaise(EffectiveOpacityProperty, ref _effectiveOpacity, value);
    }

    public CornerRadius LampCornerRadius
    {
        get => _lampCornerRadius;
        private set => SetAndRaise(LampCornerRadiusProperty, ref _lampCornerRadius, value);
    }

    private void RefreshBlinking()
    {
        _blinkTimer.Stop();
        _blinkPhase = true;

        if (State is IndustrialLampState.BlinkingSlow or IndustrialLampState.BlinkingFast)
        {
            _blinkTimer.Interval = State == IndustrialLampState.BlinkingFast
                ? TimeSpan.FromMilliseconds(220)
                : TimeSpan.FromMilliseconds(650);
            _blinkTimer.IsEnabled = this.IsAttachedToVisualTree();
            if (_blinkTimer.IsEnabled) _blinkPhase = _blinkTimer.PhaseOn;
        }

        RefreshVisualState();
    }

    private void OnBlinkTimerTick(object? sender, EventArgs e)
    {
        _blinkPhase = _blinkTimer.PhaseOn;
        RefreshVisualState();
    }

    private void RefreshVisualState()
    {
        var palette = GetPalette(LampColor);
        ActiveBrush = new SolidColorBrush(palette.Active);
        InactiveBrush = new SolidColorBrush(palette.Inactive);
        LampCornerRadius = Shape switch
        {
            IndustrialLampShape.Round => new CornerRadius(999),
            IndustrialLampShape.Capsule => new CornerRadius(999),
            IndustrialLampShape.Square => new CornerRadius(2),
            _ => new CornerRadius(3)
        };

        var visibleOn = IsOn;
        if (State is IndustrialLampState.BlinkingSlow or IndustrialLampState.BlinkingFast)
        {
            visibleOn &= _blinkPhase;
        }

        // A fault/unavailable lens is dimmed independently of the last process bit.
        // The template adds a permanent, shape-coded mark, not a blinking ON lens.
        PseudoClasses.Set(":fault", State == IndustrialLampState.Fault);
        PseudoClasses.Set(":unavailable", State == IndustrialLampState.Unavailable);

        // Preserve the approved appearance at the nominal glow (0.85) and above.
        // Below it, separate the ON and OFF luminances without clamping GlowIntensity.
        const double nominalGlow = 0.85;
        var lowGlowFraction = Math.Min(GlowIntensity / nominalGlow, 1.0);
        var onOpacity = GlowIntensity < nominalGlow
            ? 0.65 + (0.45 + nominalGlow * 0.55 - 0.65) * lowGlowFraction
            : 0.45 + GlowIntensity * 0.55;
        var offOpacity = GlowIntensity < nominalGlow
            ? 0.05 + (0.28 - 0.05) * lowGlowFraction
            : 0.28;

        EffectiveOpacity = State switch
        {
            IndustrialLampState.Unavailable or IndustrialLampState.Fault => 0.12,
            _ when visibleOn => onOpacity,
            _ => offOpacity
        };
    }

    internal static (Color Active, Color Inactive) GetPalette(IndustrialLampColor color)
    {
        return color switch
        {
            IndustrialLampColor.Amber => (Color.Parse("#FFB238"), Color.Parse("#3A2914")),
            IndustrialLampColor.Yellow => (Color.Parse("#F2DD4B"), Color.Parse("#373313")),
            IndustrialLampColor.Green => (Color.Parse("#58D46C"), Color.Parse("#16351C")),
            IndustrialLampColor.Blue => (Color.Parse("#57A8E8"), Color.Parse("#172D3D")),
            IndustrialLampColor.White => (Color.Parse("#F1F1DF"), Color.Parse("#34342F")),
            _ => (Color.Parse("#F14C4C"), Color.Parse("#3A1717"))
        };
    }
}
