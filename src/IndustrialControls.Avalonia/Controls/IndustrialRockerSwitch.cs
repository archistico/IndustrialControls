using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Interruttore ON/OFF a bilanciere con simbologia I/O e interlock.
/// </summary>
public sealed class IndustrialRockerSwitch : ToggleButton
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, string>(
            nameof(Title),
            string.Empty);

    public static readonly StyledProperty<string> OnCaptionProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, string>(
            nameof(OnCaption),
            "ON");

    public static readonly StyledProperty<string> OffCaptionProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, string>(
            nameof(OffCaption),
            "OFF");

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, bool>(
            nameof(IsInterlocked));

    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, string>(
            nameof(InterlockReason),
            "SWITCHING NOT PERMITTED");

    public static readonly StyledProperty<bool> IsFaultedProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, bool>(nameof(IsFaulted));

    public static readonly StyledProperty<string> FaultReasonProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, string>(nameof(FaultReason), string.Empty);

    public static readonly StyledProperty<bool> ShowRedWhenOffProperty =
        AvaloniaProperty.Register<IndustrialRockerSwitch, bool>(nameof(ShowRedWhenOff));

    public static readonly DirectProperty<IndustrialRockerSwitch, bool> IsOnProperty =
        AvaloniaProperty.RegisterDirect<IndustrialRockerSwitch, bool>(
            nameof(IsOn),
            control => control.IsOn);

    public static readonly DirectProperty<IndustrialRockerSwitch, bool> IsIndeterminateProperty =
        AvaloniaProperty.RegisterDirect<IndustrialRockerSwitch, bool>(
            nameof(IsIndeterminate), control => control.IsIndeterminate);

    public static readonly DirectProperty<IndustrialRockerSwitch, string> StateTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialRockerSwitch, string>(
            nameof(StateText),
            control => control.StateText);

    public static readonly DirectProperty<IndustrialRockerSwitch, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialRockerSwitch, string>(
            nameof(StatusText),
            control => control.StatusText);

    private bool _isOn;
    private bool _isIndeterminate;
    private string _stateText = "OFF";
    private string _statusText = "SWITCHING AVAILABLE";

    static IndustrialRockerSwitch()
    {
        OperatorCommand.ObserveAvailability<IndustrialRockerSwitch>(control => control.RefreshState());
        TitleProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        IsCheckedProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        OnCaptionProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        OffCaptionProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        IsInterlockedProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        InterlockReasonProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        IsFaultedProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
        FaultReasonProperty.Changed.AddClassHandler<IndustrialRockerSwitch>(
            (control, _) => control.RefreshState());
    }

    public IndustrialRockerSwitch()
    {
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.SwitchingNotPermitted");
        Focusable = true;
        RefreshState();
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string OnCaption
    {
        get => GetValue(OnCaptionProperty);
        set => SetValue(OnCaptionProperty, value);
    }

    public string OffCaption
    {
        get => GetValue(OffCaptionProperty);
        set => SetValue(OffCaptionProperty, value);
    }

    public bool IsInterlocked
    {
        get => GetValue(IsInterlockedProperty);
        set => SetValue(IsInterlockedProperty, value);
    }

    public string InterlockReason
    {
        get => GetValue(InterlockReasonProperty);
        set => SetValue(InterlockReasonProperty, value);
    }

    /// <summary>Host-reported equipment fault. It does not block commands: set IsInterlocked for that.</summary>
    public bool IsFaulted
    {
        get => GetValue(IsFaultedProperty);
        set => SetValue(IsFaultedProperty, value);
    }

    public string FaultReason
    {
        get => GetValue(FaultReasonProperty);
        set => SetValue(FaultReasonProperty, value);
    }

    /// <summary>Compact style only: a known OFF state lights steady red instead of staying unlit.</summary>
    public bool ShowRedWhenOff
    {
        get => GetValue(ShowRedWhenOffProperty);
        set => SetValue(ShowRedWhenOffProperty, value);
    }

    public bool IsOn
    {
        get => _isOn;
        private set => SetAndRaise(
            IsOnProperty,
            ref _isOn,
            value);
    }

    /// <summary>True when IsChecked is null; IsOn alone cannot distinguish OFF from unknown.</summary>
    public bool IsIndeterminate
    {
        get => _isIndeterminate;
        private set => SetAndRaise(IsIndeterminateProperty, ref _isIndeterminate, value);
    }

    public string StateText
    {
        get => _stateText;
        private set => SetAndRaise(
            StateTextProperty,
            ref _stateText,
            value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetAndRaise(
            StatusTextProperty,
            ref _statusText,
            value);
    }

    /// <summary>Requests a normal click, including the inherited state cycle and routed command.
    /// A true result means accepted for invocation, not confirmed by the process.</summary>
    public bool TryToggle() =>
        IndustrialBistableSwitchBehavior.TryToggle(
            this,
            IsInterlocked,
            OnClick);

    protected override void OnClick()
    {
        if (!OperatorCommand.CanInvoke(this, IsInterlocked))
        {
            return;
        }

        base.OnClick();
    }

    private void RefreshState()
    {
        var state =
            IndustrialBistableSwitchBehavior.Evaluate(
                IsChecked,
                OnCaption,
                OffCaption,
                IsInterlocked,
                InterlockReason,
                OperatorCommand.CanInvoke(this, IsInterlocked));

        if (IsFaulted)
        {
            var fault = ReadoutStrings.Text("Operator.Fault");
            if (!string.IsNullOrWhiteSpace(FaultReason)) fault += " — " + FaultReason;
            // An interlock still explains why the switch does not respond.
            state = state with { StatusText = IsInterlocked ? fault + " / " + state.StatusText : fault };
        }

        IsOn = state.IsOn;
        IsIndeterminate = state.IsIndeterminate;
        StateText = state.StateText;
        StatusText = state.StatusText;

        if (IsInterlocked)
        {
            PseudoClasses.Add(":interlocked");
        }
        else
        {
            PseudoClasses.Remove(":interlocked");
        }

        PseudoClasses.Set(":faulted", IsFaulted);

        IndustrialAutomationMetadata.Apply(
            this,
            Title,
            IndustrialBistableSwitchBehavior
                .BuildAutomationHelp(state),
            "IndustrialRockerSwitch");
    }
}
