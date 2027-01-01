using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Interruttore industriale bistabile con stato ON/OFF e interlock.
/// </summary>
public sealed class IndustrialToggleSwitch : ToggleButton
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<IndustrialToggleSwitch, string>(
            nameof(Title),
            string.Empty);

    public static readonly StyledProperty<string> OnCaptionProperty =
        AvaloniaProperty.Register<IndustrialToggleSwitch, string>(
            nameof(OnCaption),
            "ON");

    public static readonly StyledProperty<string> OffCaptionProperty =
        AvaloniaProperty.Register<IndustrialToggleSwitch, string>(
            nameof(OffCaption),
            "OFF");

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<IndustrialToggleSwitch, bool>(
            nameof(IsInterlocked));

    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<IndustrialToggleSwitch, string>(
            nameof(InterlockReason),
            "SWITCHING NOT PERMITTED");

    public static readonly DirectProperty<IndustrialToggleSwitch, bool> IsOnProperty =
        AvaloniaProperty.RegisterDirect<IndustrialToggleSwitch, bool>(
            nameof(IsOn),
            control => control.IsOn);

    public static readonly DirectProperty<IndustrialToggleSwitch, bool> IsIndeterminateProperty =
        AvaloniaProperty.RegisterDirect<IndustrialToggleSwitch, bool>(
            nameof(IsIndeterminate), control => control.IsIndeterminate);

    public static readonly DirectProperty<IndustrialToggleSwitch, string> StateTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialToggleSwitch, string>(
            nameof(StateText),
            control => control.StateText);

    public static readonly DirectProperty<IndustrialToggleSwitch, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialToggleSwitch, string>(
            nameof(StatusText),
            control => control.StatusText);

    private bool _isOn;
    private bool _isIndeterminate;
    private string _stateText = "OFF";
    private string _statusText = "SWITCHING AVAILABLE";

    static IndustrialToggleSwitch()
    {
        OperatorCommand.ObserveAvailability<IndustrialToggleSwitch>(control => control.RefreshState());
        TitleProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
        IsCheckedProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
        OnCaptionProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
        OffCaptionProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
        IsInterlockedProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
        InterlockReasonProperty.Changed.AddClassHandler<IndustrialToggleSwitch>(
            (control, _) => control.RefreshState());
    }

    public IndustrialToggleSwitch()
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

        IndustrialAutomationMetadata.Apply(
            this,
            Title,
            IndustrialBistableSwitchBehavior
                .BuildAutomationHelp(state),
            "IndustrialToggleSwitch");
    }
}
