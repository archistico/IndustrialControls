using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Maintained-position lever or rocker; guard and lamp are independent of selection.</summary>
public sealed class IndustrialSwitch : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<IndustrialSwitch, string>(nameof(Title), "INDUSTRIAL SWITCH");
    public static readonly StyledProperty<IndustrialSwitchKind> KindProperty = AvaloniaProperty.Register<IndustrialSwitch, IndustrialSwitchKind>(nameof(Kind), IndustrialSwitchKind.Lever, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<int> PositionCountProperty = AvaloniaProperty.Register<IndustrialSwitch, int>(nameof(PositionCount), 2, validate: v => v is 2 or 3);
    public static readonly StyledProperty<IndustrialSwitchPosition> PositionProperty = AvaloniaProperty.Register<IndustrialSwitch, IndustrialSwitchPosition>(nameof(Position), IndustrialSwitchPosition.Off, defaultBindingMode: BindingMode.TwoWay, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<IndustrialSwitch, Orientation>(nameof(Orientation), Orientation.Vertical, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<string> OffCaptionProperty = AvaloniaProperty.Register<IndustrialSwitch, string>(nameof(OffCaption), "OFF");
    public static readonly StyledProperty<string> CenterCaptionProperty = AvaloniaProperty.Register<IndustrialSwitch, string>(nameof(CenterCaption), "CENTER");
    public static readonly StyledProperty<string> OnCaptionProperty = AvaloniaProperty.Register<IndustrialSwitch, string>(nameof(OnCaption), "ON");
    public static readonly StyledProperty<bool> HasGuardProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(HasGuard), false);
    public static readonly StyledProperty<bool> IsGuardOpenProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(IsGuardOpen), false, defaultBindingMode: BindingMode.TwoWay);
    public static readonly StyledProperty<bool> IsInterlockedProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(IsInterlocked), false);
    public static readonly StyledProperty<string> InterlockReasonProperty = AvaloniaProperty.Register<IndustrialSwitch, string>(nameof(InterlockReason), "SWITCHING NOT PERMITTED");
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(IsReadOnly), false);
    public static readonly StyledProperty<bool> ShowLampProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(ShowLamp), false);
    public static readonly StyledProperty<bool> IsLampOnProperty = AvaloniaProperty.Register<IndustrialSwitch, bool>(nameof(IsLampOn), false);
    public static readonly StyledProperty<IndustrialLampColor> LampColorProperty = AvaloniaProperty.Register<IndustrialSwitch, IndustrialLampColor>(nameof(LampColor), IndustrialLampColor.Green, validate: v => Enum.IsDefined(v));
    public static readonly DirectProperty<IndustrialSwitch, bool> CanSelectPositionProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, bool>(nameof(CanSelectPosition), c => c.CanSelectPosition);
    private bool _canSelectPosition = false;
    public static readonly DirectProperty<IndustrialSwitch, bool> CanMoveGuardProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, bool>(nameof(CanMoveGuard), c => c.CanMoveGuard);
    private bool _canMoveGuard = false;
    public static readonly DirectProperty<IndustrialSwitch, bool> HasCenterPositionProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, bool>(nameof(HasCenterPosition), c => c.HasCenterPosition);
    private bool _hasCenterPosition = false;
    public static readonly DirectProperty<IndustrialSwitch, bool> IsPositionValidProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, bool>(nameof(IsPositionValid), c => c.IsPositionValid);
    private bool _isPositionValid = true;
    public static readonly DirectProperty<IndustrialSwitch, string> StateTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, string>(nameof(StateText), c => c.StateText);
    private string _stateText = "OFF";
    public static readonly DirectProperty<IndustrialSwitch, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, string>(nameof(StatusText), c => c.StatusText);
    private string _statusText = "SWITCHING AVAILABLE";
    public static readonly DirectProperty<IndustrialSwitch, string> GuardTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, string>(nameof(GuardText), c => c.GuardText);
    private string _guardText = "OPEN GUARD";
    public static readonly DirectProperty<IndustrialSwitch, string> LampTextProperty = AvaloniaProperty.RegisterDirect<IndustrialSwitch, string>(nameof(LampText), c => c.LampText);
    private string _lampText = "FEEDBACK OFF";
    private Button? _off, _center, _on, _guard;

    static IndustrialSwitch()
    {
        TitleProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        KindProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        PositionCountProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        PositionProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        OrientationProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        OffCaptionProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        CenterCaptionProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        OnCaptionProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        HasGuardProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        IsGuardOpenProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        IsInterlockedProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        InterlockReasonProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        IsReadOnlyProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        ShowLampProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        IsLampOnProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        LampColorProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<IndustrialSwitch>((c, _) => c.Refresh());
    }

    public IndustrialSwitch()
    {
        Focusable = true;
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.SwitchingNotPermitted");
        Refresh();
    }

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public IndustrialSwitchKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public int PositionCount { get => GetValue(PositionCountProperty); set => SetValue(PositionCountProperty, value); }
    public IndustrialSwitchPosition Position { get => GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public string OffCaption { get => GetValue(OffCaptionProperty); set => SetValue(OffCaptionProperty, value); }
    public string CenterCaption { get => GetValue(CenterCaptionProperty); set => SetValue(CenterCaptionProperty, value); }
    public string OnCaption { get => GetValue(OnCaptionProperty); set => SetValue(OnCaptionProperty, value); }
    public bool HasGuard { get => GetValue(HasGuardProperty); set => SetValue(HasGuardProperty, value); }
    public bool IsGuardOpen { get => GetValue(IsGuardOpenProperty); set => SetValue(IsGuardOpenProperty, value); }
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public bool ShowLamp { get => GetValue(ShowLampProperty); set => SetValue(ShowLampProperty, value); }
    public bool IsLampOn { get => GetValue(IsLampOnProperty); set => SetValue(IsLampOnProperty, value); }
    public IndustrialLampColor LampColor { get => GetValue(LampColorProperty); set => SetValue(LampColorProperty, value); }
    public bool CanSelectPosition { get => _canSelectPosition; private set => SetAndRaise(CanSelectPositionProperty, ref _canSelectPosition, value); }
    public bool CanMoveGuard { get => _canMoveGuard; private set => SetAndRaise(CanMoveGuardProperty, ref _canMoveGuard, value); }
    public bool HasCenterPosition { get => _hasCenterPosition; private set => SetAndRaise(HasCenterPositionProperty, ref _hasCenterPosition, value); }
    public bool IsPositionValid { get => _isPositionValid; private set => SetAndRaise(IsPositionValidProperty, ref _isPositionValid, value); }
    public string StateText { get => _stateText; private set => SetAndRaise(StateTextProperty, ref _stateText, value); }
    public string StatusText { get => _statusText; private set => SetAndRaise(StatusTextProperty, ref _statusText, value); }
    public string GuardText { get => _guardText; private set => SetAndRaise(GuardTextProperty, ref _guardText, value); }

    public string LampText { get => _lampText; private set => SetAndRaise(LampTextProperty, ref _lampText, value); }

    /// <summary>Raised only for a changed selection through the guarded operator API.</summary>
    public event EventHandler<IndustrialSwitchSelectionEventArgs>? SelectionCommitted;

    private bool _committing;

    /// <summary>Attempts an operator selection. Same-position requests are no-ops.</summary>
    public bool TrySelect(IndustrialSwitchPosition position)
    {
        if (_committing || !IndustrialSwitchModel.CanSelect(IsEffectivelyEnabled, IsReadOnly, IsInterlocked, HasGuard, IsGuardOpen)
            || !IndustrialSwitchModel.IsValid(position, PositionCount) || position == Position)
            return false;
        var previous = Position;
        _committing = true;
        try
        {
            SetCurrentValue(PositionProperty, position);
            if (Position != position || !IndustrialSwitchModel.IsValid(position, PositionCount) ||
                !IndustrialSwitchModel.CanSelect(IsEffectivelyEnabled, IsReadOnly, IsInterlocked, HasGuard, IsGuardOpen)) return false;
            SelectionCommitted?.Invoke(this, new IndustrialSwitchSelectionEventArgs(previous, position));
            return true;
        }
        finally { _committing = false; }
    }

    public bool TrySelectNext() => TrySelect(IndustrialSwitchModel.Step(Position, PositionCount, true));
    public bool TrySelectPrevious() => TrySelect(IndustrialSwitchModel.Step(Position, PositionCount, false));

    /// <summary>Moves only the guard. Interlock prevents selection, not inspection of the guard.</summary>
    public bool TrySetGuardOpen(bool open)
    {
        if (!IndustrialSwitchModel.CanMoveGuard(IsEffectivelyEnabled, IsReadOnly, HasGuard) || open == IsGuardOpen)
            return false;
        SetCurrentValue(IsGuardOpenProperty, open);
        return IsGuardOpen == open;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_off is not null) _off.Click -= OnOff;
        if (_center is not null) _center.Click -= OnCenter;
        if (_on is not null) _on.Click -= OnOn;
        if (_guard is not null) _guard.Click -= OnGuard;
        base.OnApplyTemplate(e);
        _off = e.NameScope.Find("PART_Off") as Button;
        _center = e.NameScope.Find("PART_Center") as Button;
        _on = e.NameScope.Find("PART_On") as Button;
        _guard = e.NameScope.Find("PART_Guard") as Button;
        if (_off is not null) _off.Click += OnOff;
        if (_center is not null) _center.Click += OnCenter;
        if (_on is not null) _on.Click += OnOn;
        if (_guard is not null) _guard.Click += OnGuard;
    }
    private void OnOff(object? sender, RoutedEventArgs e) { TrySelect(IndustrialSwitchPosition.Off); e.Handled = true; }
    private void OnCenter(object? sender, RoutedEventArgs e) { TrySelect(IndustrialSwitchPosition.Center); e.Handled = true; }
    private void OnOn(object? sender, RoutedEventArgs e) { TrySelect(IndustrialSwitchPosition.On); e.Handled = true; }
    private void OnGuard(object? sender, RoutedEventArgs e) { TrySetGuardOpen(!IsGuardOpen); e.Handled = true; }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Native buttons own Space/Enter and their own focus; do not double-dispatch.
        if (!IsFocused || e.KeyModifiers != KeyModifiers.None) { base.OnKeyDown(e); return; }
        switch (e.Key)
        {
            case Key.Left: case Key.Down: TrySelectPrevious(); break;
            case Key.Right: case Key.Up: TrySelectNext(); break;
            case Key.Home: TrySelect(IndustrialSwitchPosition.Off); break;
            case Key.End: TrySelect(IndustrialSwitchPosition.On); break;
            default: base.OnKeyDown(e); return;
        }
        e.Handled = true;
    }

    private void Refresh()
    {
        HasCenterPosition = PositionCount == 3;
        IsPositionValid = IndustrialSwitchModel.IsValid(Position, PositionCount);
        CanSelectPosition = IndustrialSwitchModel.CanSelect(IsEffectivelyEnabled, IsReadOnly, IsInterlocked, HasGuard, IsGuardOpen);
        CanMoveGuard = IndustrialSwitchModel.CanMoveGuard(IsEffectivelyEnabled, IsReadOnly, HasGuard);
        StateText = !IsPositionValid ? ReadoutStrings.Text("Operator.InvalidPosition") : Position switch
        {
            IndustrialSwitchPosition.Off => OffCaption ?? "OFF",
            IndustrialSwitchPosition.Center => CenterCaption ?? "CENTER",
            _ => OnCaption ?? "ON"
        };
        StatusText = !IsEffectivelyEnabled ? ReadoutStrings.Text("Operator.Disabled") : IsReadOnly ? ReadoutStrings.Text("Operator.ReadOnly") :
            IsInterlocked ? ReadoutStrings.Text("Operator.InterlockPrefix") + InterlockReason : HasGuard && !IsGuardOpen ? ReadoutStrings.Text("Operator.GuardClosed") : ReadoutStrings.Text("Operator.SwitchingAvailable");
        GuardText = IsGuardOpen ? ReadoutStrings.Text("Operator.CloseGuard") : ReadoutStrings.Text("Operator.OpenGuard");
        LampText = IsLampOn ? ReadoutStrings.Text("Operator.FeedbackOn") : ReadoutStrings.Text("Operator.FeedbackOff");
        IndustrialAutomationMetadata.Apply(this, Title,
            $"Position {StateText}; {StatusText}" + (HasGuard ? (IsGuardOpen ? "; Guard open" : "; Guard closed") : "") +
            (ShowLamp ? (IsLampOn ? "; Lamp on" : "; Lamp off") : ""), "IndustrialSwitch");
    }
}
