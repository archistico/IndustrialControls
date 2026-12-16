using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Indicatore di allarme retroilluminato con ACK, rientro e memoria latched.
/// </summary>
public sealed class BacklitAlarmIndicator : TemplatedControl
{
    public static readonly StyledProperty<bool> IsCompactProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, bool>(nameof(IsCompact), inherits: true);

    /// <summary>Use compact square alarm windows.</summary>
    public bool IsCompact
    {
        get => GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    public static readonly StyledProperty<string> AlarmIdProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, string>(
            nameof(AlarmId),
            string.Empty);

    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, string>(
            nameof(Text),
            string.Empty);

    public static readonly StyledProperty<string> SecondaryTextProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, string>(
            nameof(SecondaryText),
            string.Empty);

    public static readonly StyledProperty<AlarmPriority> PriorityProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, AlarmPriority>(
            nameof(Priority),
            AlarmPriority.Warning);

    public static readonly StyledProperty<bool> IsConditionActiveProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, bool>(
            nameof(IsConditionActive));

    public static readonly StyledProperty<bool> IsAcknowledgedProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, bool>(
            nameof(IsAcknowledged));

    public static readonly StyledProperty<bool> IsLatchedProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, bool>(
            nameof(IsLatched),
            true);

    public static readonly StyledProperty<int> FlashIntervalMillisecondsProperty =
        AvaloniaProperty.Register<BacklitAlarmIndicator, int>(
            nameof(FlashIntervalMilliseconds),
            450,
            validate: value => value is >= 100 and <= 5000);

    public static readonly DirectProperty<BacklitAlarmIndicator, bool> HasLatchedAlarmProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, bool>(
            nameof(HasLatchedAlarm),
            control => control.HasLatchedAlarm);

    public static readonly DirectProperty<BacklitAlarmIndicator, bool> ShouldFlashProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, bool>(
            nameof(ShouldFlash),
            control => control.ShouldFlash);

    public static readonly DirectProperty<BacklitAlarmIndicator, bool> IsIlluminatedProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, bool>(
            nameof(IsIlluminated),
            control => control.IsIlluminated);

    public static readonly DirectProperty<BacklitAlarmIndicator, double> EffectiveOpacityProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, double>(
            nameof(EffectiveOpacity),
            control => control.EffectiveOpacity);

    public static readonly DirectProperty<BacklitAlarmIndicator, string> StateTextProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, string>(
            nameof(StateText),
            control => control.StateText);

    public static readonly DirectProperty<BacklitAlarmIndicator, AlarmIndicatorVisualState> VisualStateProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, AlarmIndicatorVisualState>(
            nameof(VisualState),
            control => control.VisualState);

    public static readonly DirectProperty<BacklitAlarmIndicator, IBrush> DisplayBrushProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, IBrush>(
            nameof(DisplayBrush),
            control => control.DisplayBrush);

    public static readonly DirectProperty<BacklitAlarmIndicator, IBrush> DisplayForegroundBrushProperty =
        AvaloniaProperty.RegisterDirect<BacklitAlarmIndicator, IBrush>(
            nameof(DisplayForegroundBrush),
            control => control.DisplayForegroundBrush);

    private readonly SharedControlTimer _blinkTimer;

    private bool _hasLatchedAlarm;
    private bool _shouldFlash;
    private bool _isIlluminated;
    private bool _blinkPhase = true;
    private bool _previousConditionActive;
    private double _effectiveOpacity = 0.18;
    private string _stateText = "CLEAR";
    private AlarmIndicatorVisualState _visualState =
        AlarmIndicatorVisualState.Clear;
    private IBrush _displayBrush =
        new SolidColorBrush(
            Industrial90Palette.AlarmAmber);
    private IBrush _displayForegroundBrush =
        new SolidColorBrush(
            Color.Parse("#111315"));

    static BacklitAlarmIndicator()
    {
        AlarmIdProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.RefreshAutomationMetadata());

        TextProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.RefreshAutomationMetadata());

        SecondaryTextProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.RefreshAutomationMetadata());

        IsConditionActiveProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.OnConditionChanged());

        IsAcknowledgedProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.OnAcknowledgementOrLatchingChanged());

        IsLatchedProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.OnAcknowledgementOrLatchingChanged());

        PriorityProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.OnPriorityChanged());

        FlashIntervalMillisecondsProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.UpdateBlinkInterval());

        IsEnabledProperty.Changed.AddClassHandler<BacklitAlarmIndicator>(
            (control, _) => control.RefreshOperationalState());
    }

    public BacklitAlarmIndicator()
    {
        _blinkTimer = new SharedControlTimer(Dispatcher, phaseAligned: true);
        _blinkTimer.Tick += OnBlinkTimerTick;
        AttachedToVisualTree += (_, _) => { UpdateBlinkSchedule(ShouldFlash); RefreshAppearance(); };
        DetachedFromVisualTree += (_, _) => _blinkTimer.Stop();

        _previousConditionActive =
            IsConditionActive;

        UpdateBlinkInterval();
        RefreshOperationalState();
    }

    public string AlarmId
    {
        get => GetValue(AlarmIdProperty);
        set => SetValue(AlarmIdProperty, value);
    }

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string SecondaryText
    {
        get => GetValue(SecondaryTextProperty);
        set => SetValue(SecondaryTextProperty, value);
    }

    public AlarmPriority Priority
    {
        get => GetValue(PriorityProperty);
        set => SetValue(PriorityProperty, value);
    }

    public bool IsConditionActive
    {
        get => GetValue(IsConditionActiveProperty);
        set => SetValue(IsConditionActiveProperty, value);
    }

    public bool IsAcknowledged
    {
        get => GetValue(IsAcknowledgedProperty);
        set => SetValue(IsAcknowledgedProperty, value);
    }

    public bool IsLatched
    {
        get => GetValue(IsLatchedProperty);
        set => SetValue(IsLatchedProperty, value);
    }

    public int FlashIntervalMilliseconds
    {
        get => GetValue(FlashIntervalMillisecondsProperty);
        set => SetValue(
            FlashIntervalMillisecondsProperty,
            value);
    }

    public bool HasLatchedAlarm
    {
        get => _hasLatchedAlarm;
        private set => SetAndRaise(
            HasLatchedAlarmProperty,
            ref _hasLatchedAlarm,
            value);
    }

    public bool ShouldFlash
    {
        get => _shouldFlash;
        private set => SetAndRaise(
            ShouldFlashProperty,
            ref _shouldFlash,
            value);
    }

    public bool IsIlluminated
    {
        get => _isIlluminated;
        private set => SetAndRaise(
            IsIlluminatedProperty,
            ref _isIlluminated,
            value);
    }

    public double EffectiveOpacity
    {
        get => _effectiveOpacity;
        private set => SetAndRaise(
            EffectiveOpacityProperty,
            ref _effectiveOpacity,
            value);
    }

    public string StateText
    {
        get => _stateText;
        private set => SetAndRaise(
            StateTextProperty,
            ref _stateText,
            value);
    }

    public AlarmIndicatorVisualState VisualState
    {
        get => _visualState;
        private set => SetAndRaise(
            VisualStateProperty,
            ref _visualState,
            value);
    }

    public IBrush DisplayBrush
    {
        get => _displayBrush;
        private set => SetAndRaise(
            DisplayBrushProperty,
            ref _displayBrush,
            value);
    }

    public IBrush DisplayForegroundBrush
    {
        get => _displayForegroundBrush;
        private set => SetAndRaise(
            DisplayForegroundBrushProperty,
            ref _displayForegroundBrush,
            value);
    }

    /// <summary>Host/simulation operation: sets the process condition active.</summary>
    public void Activate() =>
        IsConditionActive = true;

    public bool Acknowledge()
    {
        if (!AlarmStateMachine.CanAcknowledge(IsConditionActive, HasLatchedAlarm, IsAcknowledged))
        {
            return false;
        }

        SetCurrentValue(IsAcknowledgedProperty, true);
        return true;
    }

    /// <summary>Host/simulation operation: reports the process condition returned; not operator reset.</summary>
    public void ClearCondition() =>
        IsConditionActive = false;

    public bool Reset()
    {
        if (!AlarmStateMachine.CanReset(IsConditionActive, HasLatchedAlarm, IsAcknowledged))
        {
            return false;
        }

        HasLatchedAlarm = false;
        IsAcknowledged = false;
        RefreshOperationalState();
        return true;
    }

    private void OnConditionChanged()
    {
        var isActive =
            IsConditionActive;

        var transition = AlarmStateMachine.ConditionChanged(_previousConditionActive, isActive, IsLatched);
        if (transition == AlarmStateMachine.MemoryTransition.Latch)
        {
            HasLatchedAlarm = true;
            IsAcknowledged = false;
        }
        else if (transition == AlarmStateMachine.MemoryTransition.Release)
        {
            HasLatchedAlarm = false;
            IsAcknowledged = false;
        }

        _previousConditionActive = isActive;
        RefreshOperationalState();
    }

    private void OnPriorityChanged()
    {
        RefreshVisualAppearance();
        RefreshAutomationMetadata();
    }

    private void OnAcknowledgementOrLatchingChanged()
    {
        // A returned alarm remains pending until ACK, even if latching is turned off.
        if (AlarmStateMachine.ShouldReleaseReturned(IsLatched, IsConditionActive, HasLatchedAlarm, IsAcknowledged))
        {
            HasLatchedAlarm = false;
            SetCurrentValue(IsAcknowledgedProperty, false);
            return;
        }

        RefreshOperationalState();
    }

    private void RefreshOperationalState()
    {
        VisualState = AlarmStateMachine.VisualState(IsEnabled, IsConditionActive, HasLatchedAlarm, IsAcknowledged);
        StateText = AlarmStateMachine.StateText(VisualState);
        UpdateBlinkSchedule(AlarmStateMachine.ShouldFlash(VisualState));

        RefreshVisualAppearance();
        RefreshAutomationMetadata();
    }

    private void UpdateBlinkSchedule(bool shouldFlash)
    {
        if (ShouldFlash != shouldFlash)
        {
            ShouldFlash = shouldFlash;
            _blinkPhase = true;
        }

        var wasRunning = _blinkTimer.IsEnabled;
        _blinkTimer.IsEnabled = ShouldFlash && this.IsAttachedToVisualTree();
        if (!wasRunning && _blinkTimer.IsEnabled) _blinkPhase = _blinkTimer.PhaseOn;
    }

    private void UpdateBlinkInterval()
    {
        _blinkTimer.Interval =
            TimeSpan.FromMilliseconds(
                FlashIntervalMilliseconds);
        if (_blinkTimer.IsEnabled) ApplyBlinkPhase(_blinkTimer.PhaseOn);
    }

    private void OnBlinkTimerTick(
        object? sender,
        EventArgs e)
    {
        ApplyBlinkPhase(_blinkTimer.PhaseOn);
    }

    internal void ApplyBlinkPhase(bool phaseOn)
    {
        _blinkPhase = phaseOn;
        RefreshAppearance();
    }

    private void RefreshVisualAppearance()
    {
        var activeColor = Priority switch
        {
            AlarmPriority.Advisory =>
                Industrial90Palette.Blue,
            AlarmPriority.Caution =>
                Industrial90Palette.Yellow,
            AlarmPriority.Critical =>
                Industrial90Palette.Red,
            _ =>
                Industrial90Palette.AlarmAmber
        };

        DisplayBrush =
            new SolidColorBrush(
                activeColor);

        RefreshAppearance();
    }

    private void RefreshAppearance()
    {
        EffectiveOpacity = VisualState switch
        {
            AlarmIndicatorVisualState.Clear =>
                0.18,
            AlarmIndicatorVisualState.Disabled =>
                0.10,
            AlarmIndicatorVisualState.AcknowledgedActive =>
                0.88,
            AlarmIndicatorVisualState.ReadyToReset =>
                0.52,
            _ when ShouldFlash &&
                !_blinkPhase =>
                    0.24,
            _ =>
                1.0
        };

        RefreshForeground();

        IsIlluminated =
            VisualState is not
                AlarmIndicatorVisualState.Clear and not
                AlarmIndicatorVisualState.Disabled &&
            (!ShouldFlash ||
             _blinkPhase);
    }

    // Industrial90 lens is composited over the opaque #262B2E backing.
    // Keep the preferred existing ink where readable; otherwise use contrasting ink.
    // Only the lens flashes: no text opacity or alarm state is changed here.
    private void RefreshForeground()
    {
        var lens = ((SolidColorBrush)DisplayBrush).Color;
        var backing = Color.Parse("#262B2E");
        var opacity = EffectiveOpacity;
        double Blend(byte lit, byte dark) => (lit * opacity + dark * (1 - opacity)) / 255.0;
        var background = Luminance(Blend(lens.R, backing.R),
            Blend(lens.G, backing.G), Blend(lens.B, backing.B));

        var preferred = VisualState switch
        {
            AlarmIndicatorVisualState.Clear or AlarmIndicatorVisualState.Disabled => Color.Parse("#D9D2BC"),
            _ when ShouldFlash && !_blinkPhase => Color.Parse("#D9D2BC"),
            _ when Priority == AlarmPriority.Critical => Color.Parse("#F7F7ED"),
            _ => Color.Parse("#111315")
        };
        double Contrast(Color color)
        {
            var ink = Luminance(color.R / 255.0, color.G / 255.0, color.B / 255.0);
            return (Math.Max(ink, background) + 0.05) / (Math.Min(ink, background) + 0.05);
        }

        var foreground = preferred;
        if (Contrast(foreground) < 4.5)
        {
            var dark = Color.Parse("#111315");
            var light = Color.Parse("#F7F7ED");
            foreground = Contrast(dark) >= Contrast(light) ? dark : light;
            if (Contrast(foreground) < 4.5)
                foreground = Contrast(Colors.Black) >= Contrast(Colors.White) ? Colors.Black : Colors.White;
        }

        if (DisplayForegroundBrush is not SolidColorBrush current || current.Color != foreground)
            DisplayForegroundBrush = new SolidColorBrush(foreground);
    }

    private static double Luminance(double red, double green, double blue)
    {
        static double Linear(double channel) => channel <= 0.04045
            ? channel / 12.92
            : Math.Pow((channel + 0.055) / 1.055, 2.4);
        return 0.2126 * Linear(red) + 0.7152 * Linear(green) + 0.0722 * Linear(blue);
    }

    private void RefreshAutomationMetadata()
    {
        IndustrialAutomationMetadata.Apply(
            this,
            Text,
            string.Concat(
                SecondaryText,
                "; ",
                StateText,
                VisualState == AlarmIndicatorVisualState.ReturnedUnacknowledged
                    ? "; " + ReadoutStrings.AlarmDescription(VisualState) : ""),
            string.IsNullOrWhiteSpace(AlarmId)
                ? "BacklitAlarm"
                : string.Concat(
                    "BacklitAlarm.",
                    AlarmId));

        IndustrialAutomationMetadata.SetLiveRegion(
            this,
            VisualState is
                AlarmIndicatorVisualState.NewAlarm or
                AlarmIndicatorVisualState.ReturnedUnacknowledged
                ? AutomationLiveSetting.Assertive
                : AutomationLiveSetting.Polite);
    }
}
