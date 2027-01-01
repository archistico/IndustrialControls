using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Pulsante industriale illuminato con comando momentaneo o bistabile.
/// </summary>
public sealed class IlluminatedPushButton : Button
{
    /// <summary>Side of the caption in the compact template.</summary>
    public static readonly StyledProperty<Dock> LabelPositionProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, Dock>(nameof(LabelPosition), Dock.Top,
            validate: value => value is Dock.Top or Dock.Bottom or Dock.Left or Dock.Right);

    /// <summary>Side of the compact caption. Defaults to Top.</summary>
    public Dock LabelPosition
    {
        get => GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    /// <summary>Outer size of the compact bezel in DIP, excluding the label.</summary>
    public static readonly StyledProperty<double> BezelSizeProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, double>(nameof(BezelSize), 56d,
            validate: value => double.IsFinite(value) && value >= 32);

    /// <summary>Compact bezel size in DIP. Minimum 32, default 56.</summary>
    public double BezelSize
    {
        get => GetValue(BezelSizeProperty);
        set => SetValue(BezelSizeProperty, value);
    }

    /// <summary>Whether the compact lamp also follows the mechanical state.</summary>
    public static readonly StyledProperty<bool> IlluminateOnPressProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, bool>(nameof(IlluminateOnPress), true);

    /// <summary>Set false to display only the host lamp signal in compact mode.</summary>
    public bool IlluminateOnPress
    {
        get => GetValue(IlluminateOnPressProperty);
        set => SetValue(IlluminateOnPressProperty, value);
    }

    /// <summary>Visual input for the compact lamp. Never writes to the host.</summary>
    public static readonly DirectProperty<IlluminatedPushButton, bool> CompactLightOnProperty =
        AvaloniaProperty.RegisterDirect<IlluminatedPushButton, bool>(nameof(CompactLightOn), x => x.CompactLightOn);

    private bool _compactLightOn;

    /// <summary>Host feedback combined with optional local press and latch indication.</summary>
    public bool CompactLightOn => _compactLightOn;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == IsPressedProperty || property == CanInvokeProperty || property == IsLampOnProperty ||
            property == IsLatchedProperty || property == ActionModeProperty || property == IlluminateOnPressProperty)
        {
            var down = (IsPressed && CanInvoke) || (ActionMode == IlluminatedPushButtonMode.Toggle && IsLatched);
            SetAndRaise(CompactLightOnProperty, ref _compactLightOn, IsLampOn || (IlluminateOnPress && down));
        }
    }

    private static readonly IBrush AvailableStatusBrush =
        new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));

    private static readonly IBrush InterlockedStatusBrush =
        new ImmutableSolidColorBrush(Color.Parse("#F2DD4B"));

    public static readonly StyledProperty<bool> IsLampOnProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, bool>(
            nameof(IsLampOn));

    public static readonly StyledProperty<IndustrialLampColor> LampColorProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, IndustrialLampColor>(
            nameof(LampColor),
            IndustrialLampColor.Green);

    public static readonly StyledProperty<IndustrialLampState> LampStateProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, IndustrialLampState>(
            nameof(LampState),
            IndustrialLampState.Normal);

    public static readonly StyledProperty<IlluminatedPushButtonMode> ActionModeProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, IlluminatedPushButtonMode>(
            nameof(ActionMode),
            IlluminatedPushButtonMode.Momentary);

    public static readonly StyledProperty<bool> IsLatchedProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, bool>(
            nameof(IsLatched));

    /// <summary>Explicit accessible name, independent of the visual Content.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, string?>(nameof(Title));

    public static readonly StyledProperty<string?> SecondaryCaptionProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, string?>(
            nameof(SecondaryCaption));

    public static readonly StyledProperty<IBrush?> CaptionForegroundProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, IBrush?>(
            nameof(CaptionForeground),
            Brushes.White);

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, bool>(
            nameof(IsInterlocked));

    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<IlluminatedPushButton, string>(
            nameof(InterlockReason),
            "COMMAND NOT PERMITTED");

    public static readonly DirectProperty<IlluminatedPushButton, bool> CanInvokeProperty =
        AvaloniaProperty.RegisterDirect<IlluminatedPushButton, bool>(
            nameof(CanInvoke),
            control => control.CanInvoke);

    public static readonly DirectProperty<IlluminatedPushButton, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<IlluminatedPushButton, string>(
            nameof(StatusText),
            control => control.StatusText);

    public static readonly DirectProperty<IlluminatedPushButton, IBrush> StatusBrushProperty =
        AvaloniaProperty.RegisterDirect<IlluminatedPushButton, IBrush>(
            nameof(StatusBrush),
            control => control.StatusBrush);

    private bool _canInvoke = true;
    private string _statusText =
        ReadoutStrings.Text("Operator.CommandAvailable");
    private IBrush _statusBrush =
        AvailableStatusBrush;

    static IlluminatedPushButton()
    {
        OperatorCommand.ObserveAvailability<IlluminatedPushButton>(control => control.RefreshInterlockState());
        IsInterlockedProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshInterlockState());

        InterlockReasonProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshInterlockState());

        ActionModeProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshMechanicalState());

        IsLatchedProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshMechanicalState());

        TitleProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshAutomationMetadata());

        ContentProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshAutomationMetadata());

        SecondaryCaptionProperty.Changed.AddClassHandler<IlluminatedPushButton>(
            (control, _) => control.RefreshAutomationMetadata());
    }

    public IlluminatedPushButton()
    {
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.CommandNotPermitted");
        Focusable = true;
        RefreshInterlockState();
        RefreshMechanicalState();
    }

    public bool IsLampOn
    {
        get => GetValue(IsLampOnProperty);
        set => SetValue(IsLampOnProperty, value);
    }

    public IndustrialLampColor LampColor
    {
        get => GetValue(LampColorProperty);
        set => SetValue(LampColorProperty, value);
    }

    public IndustrialLampState LampState
    {
        get => GetValue(LampStateProperty);
        set => SetValue(LampStateProperty, value);
    }

    public IlluminatedPushButtonMode ActionMode
    {
        get => GetValue(ActionModeProperty);
        set => SetValue(ActionModeProperty, value);
    }

    /// <summary>Mechanical toggle state; independent of the process lamp.</summary>
    public bool IsLatched
    {
        get => GetValue(IsLatchedProperty);
        set => SetValue(IsLatchedProperty, value);
    }

    /// <summary>Optional accessible title. Does not replace the displayed Content.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? SecondaryCaption
    {
        get => GetValue(SecondaryCaptionProperty);
        set => SetValue(SecondaryCaptionProperty, value);
    }

    public IBrush? CaptionForeground
    {
        get => GetValue(CaptionForegroundProperty);
        set => SetValue(CaptionForegroundProperty, value);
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

    public bool CanInvoke
    {
        get => _canInvoke;
        private set => SetAndRaise(
            CanInvokeProperty,
            ref _canInvoke,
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

    public IBrush StatusBrush
    {
        get => _statusBrush;
        private set => SetAndRaise(
            StatusBrushProperty,
            ref _statusBrush,
            value);
    }

    /// <summary>
    /// Attempts to invoke the button through the same path used by pointer
    /// and keyboard input.
    /// </summary>
    public bool TryInvoke()
    {
        RefreshInterlockState();
        if (!CanInvoke)
        {
            return false;
        }

        if (ActionMode ==
            IlluminatedPushButtonMode.Toggle)
        {
            SetCurrentValue(IsLatchedProperty, !IsLatched);
        }

        base.OnClick();
        return true;
    }

    protected override void OnClick() => TryInvoke();

    private void RefreshInterlockState()
    {
        CanInvoke = OperatorCommand.CanInvoke(this, IsInterlocked);

        StatusText = IsInterlocked
            ? string.Concat(
                ReadoutStrings.Text("Operator.InterlockPrefix"),
                InterlockReason)
            : ReadoutStrings.Text(CanInvoke ? "Operator.CommandAvailable" : "Operator.Disabled");

        StatusBrush = !CanInvoke
            ? InterlockedStatusBrush
            : AvailableStatusBrush;

        if (IsInterlocked)
        {
            PseudoClasses.Add(":interlocked");
        }
        else
        {
            PseudoClasses.Remove(":interlocked");
        }

        if (CanInvoke)
        {
            PseudoClasses.Remove(":command-unavailable");
        }
        else
        {
            PseudoClasses.Add(":command-unavailable");
        }

        RefreshAutomationMetadata();
    }

    private void RefreshMechanicalState()
    {
        if (ActionMode == IlluminatedPushButtonMode.Toggle && IsLatched)
        {
            PseudoClasses.Add(":latched");
        }
        else
        {
            PseudoClasses.Remove(":latched");
        }

        RefreshAutomationMetadata();
    }

    private void RefreshAutomationMetadata()
    {
        var name = !string.IsNullOrWhiteSpace(Title) ? Title : Content as string;
        var mechanicalStatus = ActionMode == IlluminatedPushButtonMode.Toggle
            ? "; " + ReadoutStrings.Text(IsLatched ? "Operator.MechanicalLatched" : "Operator.MechanicalReleased")
            : string.Empty;

        IndustrialAutomationMetadata.Apply(
            this,
            name,
            string.Concat(
                SecondaryCaption,
                string.IsNullOrWhiteSpace(
                    SecondaryCaption)
                    ? string.Empty
                    : "; ",
                StatusText,
                mechanicalStatus),
            "IlluminatedPushButton");
    }
}
