using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Indicatore compatto di permissivi e interlock operativi.
/// </summary>
public sealed class InterlockIndicator : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<InterlockIndicator, string>(
            nameof(Title), "CONTROL PERMISSIVES");

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<InterlockIndicator, bool>(nameof(IsInterlocked));

    public static readonly StyledProperty<string> ReasonProperty =
        AvaloniaProperty.Register<InterlockIndicator, string>(
            nameof(Reason), string.Empty);

    public static readonly StyledProperty<int> SatisfiedPermissiveCountProperty =
        AvaloniaProperty.Register<InterlockIndicator, int>(
            nameof(SatisfiedPermissiveCount), -1, validate: value => value >= -1);

    public static readonly StyledProperty<int> RequiredPermissiveCountProperty =
        AvaloniaProperty.Register<InterlockIndicator, int>(
            nameof(RequiredPermissiveCount), -1, validate: value => value >= -1);

    /// <summary>Disponibilità esplicita dell'host; null usa i conteggi ricevuti (legacy).</summary>
    public static readonly StyledProperty<bool?> IsAvailableProperty =
        AvaloniaProperty.Register<InterlockIndicator, bool?>(nameof(IsAvailable));

    public static readonly DirectProperty<InterlockIndicator, string> DisplayReasonProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, string>(
            nameof(DisplayReason), control => control.DisplayReason);

    public static readonly DirectProperty<InterlockIndicator, IndustrialLampState> LampStateProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, IndustrialLampState>(
            nameof(LampState), control => control.LampState);

    public static readonly DirectProperty<InterlockIndicator, bool> IsPermittedProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, bool>(
            nameof(IsPermitted), control => control.IsPermitted);

    public static readonly DirectProperty<InterlockIndicator, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, string>(
            nameof(StatusText), control => control.StatusText);

    public static readonly DirectProperty<InterlockIndicator, string> CountTextProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, string>(
            nameof(CountText), control => control.CountText);

    public static readonly DirectProperty<InterlockIndicator, IBrush> StatusBrushProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, IBrush>(
            nameof(StatusBrush), control => control.StatusBrush);

    public static readonly DirectProperty<InterlockIndicator, IndustrialLampColor> LampColorProperty =
        AvaloniaProperty.RegisterDirect<InterlockIndicator, IndustrialLampColor>(
            nameof(LampColor), control => control.LampColor);

    private bool _isPermitted;
    private string _statusText = "UNKNOWN";
    private string _countText = "— / —";
    private IBrush _statusBrush = new SolidColorBrush(Industrial90Palette.UnavailableGray);
    private IndustrialLampColor _lampColor = IndustrialLampColor.White;
    private IndustrialLampState _lampState = IndustrialLampState.Unavailable;
    private string _displayReason = "DATA UNAVAILABLE";

    static InterlockIndicator()
    {
        TitleProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
        IsInterlockedProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
        IsAvailableProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
        ReasonProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
        SatisfiedPermissiveCountProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
        RequiredPermissiveCountProperty.Changed.AddClassHandler<InterlockIndicator>(
            (control, _) => control.RefreshState());
    }

    public InterlockIndicator() => RefreshState();

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsInterlocked
    {
        get => GetValue(IsInterlockedProperty);
        set => SetValue(IsInterlockedProperty, value);
    }

    public string Reason
    {
        get => GetValue(ReasonProperty);
        set => SetValue(ReasonProperty, value);
    }

    public int SatisfiedPermissiveCount
    {
        get => GetValue(SatisfiedPermissiveCountProperty);
        set => SetValue(SatisfiedPermissiveCountProperty, value);
    }

    public int RequiredPermissiveCount
    {
        get => GetValue(RequiredPermissiveCountProperty);
        set => SetValue(RequiredPermissiveCountProperty, value);
    }

    /// <summary>
    /// False invalidates cached data; true confirms availability (counts must still be valid).
    /// Null preserves legacy inference from two supplied counts; zero required needs explicit true.
    /// </summary>
    public bool? IsAvailable
    {
        get => GetValue(IsAvailableProperty);
        set => SetValue(IsAvailableProperty, value);
    }

    /// <summary>Reason shown to the operator; never overwrites the host's Reason.</summary>
    public string DisplayReason
    {
        get => _displayReason;
        private set => SetAndRaise(DisplayReasonProperty, ref _displayReason, value);
    }

    /// <summary>Optical state of the status lamp.</summary>
    public IndustrialLampState LampState
    {
        get => _lampState;
        private set => SetAndRaise(LampStateProperty, ref _lampState, value);
    }

    public bool IsPermitted
    {
        get => _isPermitted;
        private set => SetAndRaise(IsPermittedProperty, ref _isPermitted, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetAndRaise(StatusTextProperty, ref _statusText, value);
    }

    public string CountText
    {
        get => _countText;
        private set => SetAndRaise(CountTextProperty, ref _countText, value);
    }

    public IBrush StatusBrush
    {
        get => _statusBrush;
        private set => SetAndRaise(StatusBrushProperty, ref _statusBrush, value);
    }

    public IndustrialLampColor LampColor
    {
        get => _lampColor;
        private set => SetAndRaise(LampColorProperty, ref _lampColor, value);
    }

    private void RefreshState()
    {
        var satisfied = SatisfiedPermissiveCount;
        var required = RequiredPermissiveCount;
        var missing = satisfied < 0 || required < 0;
        var invalid = !missing && satisfied > required;
        var available = IsAvailable != false && !missing && !invalid &&
                        (required > 0 || IsAvailable == true);

        IsPermitted = available && !IsInterlocked && satisfied == required;
        var state = !available ? InterlockReadoutState.Unknown : IsPermitted ? InterlockReadoutState.Permitted : InterlockReadoutState.Interlocked;
        StatusText = ReadoutStrings.Text("Interlock.State." + state);
        CountText = available ? string.Concat(satisfied, " / ", required) : ReadoutStrings.Text("Interlock.Count.Missing");
        DisplayReason = !available
            ? ReadoutStrings.Text(IsAvailable != false && invalid ? "Interlock.Reason.Invalid" : "Interlock.Reason.Unavailable")
            : IsPermitted ? ReadoutStrings.Text("Interlock.Reason.Permitted") : Reason ?? string.Empty;
        StatusBrush = new SolidColorBrush(
            !available ? Industrial90Palette.UnavailableGray : IsPermitted ? Industrial90Palette.Green : Industrial90Palette.Red);
        LampColor = !available ? IndustrialLampColor.White :
            IsPermitted ? IndustrialLampColor.Green : IndustrialLampColor.Red;
        LampState = available ? IndustrialLampState.Normal : IndustrialLampState.Unavailable;

        IndustrialAutomationMetadata.Apply(
            this,
            Title,
            string.Concat(StatusText, "; ", CountText, "; ", DisplayReason),
            "InterlockIndicator");
    }
}
