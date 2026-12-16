using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Shared visual face; standalone capture fixtures remain inert. Only an attached owner handles actions.</summary>
internal sealed class CommandConfirmFace : TemplatedControl
{
    private static readonly IBrush White = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));
    private static readonly IBrush Amber = new ImmutableSolidColorBrush(Industrial90Palette.AlarmAmber);
    // Face border/padding: 2 * (4 + 6); status window: 2 * (1 + 4).
    private const double MatrixHorizontalChrome = 30;
    private const int MatrixMaximumCells = 11;
    private const int MatrixCharacterSpacing = 0;

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<CommandConfirmFace, string>(nameof(Title), string.Empty);
    public static readonly StyledProperty<CommandConfirmState> PreviewStateProperty =
        AvaloniaProperty.Register<CommandConfirmFace, CommandConfirmState>(nameof(PreviewState), CommandConfirmState.Unavailable,
            validate: value => Enum.IsDefined(value));
    public static readonly StyledProperty<bool> IsBlockedProperty =
        AvaloniaProperty.Register<CommandConfirmFace, bool>(nameof(IsBlocked));
    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<CommandConfirmFace, string>(nameof(InterlockReason), string.Empty);

    public static readonly DirectProperty<CommandConfirmFace, bool> CanArmProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(CanArm), face => face.CanArm);
    public static readonly DirectProperty<CommandConfirmFace, bool> CanExecuteConfirmationProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(CanExecuteConfirmation), face => face.CanExecuteConfirmation);
    public static readonly DirectProperty<CommandConfirmFace, bool> CanCancelProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(CanCancel), face => face.CanCancel);
    public static readonly DirectProperty<CommandConfirmFace, bool> ArmLampOnProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(ArmLampOn), face => face.ArmLampOn);
    public static readonly DirectProperty<CommandConfirmFace, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, string>(nameof(StatusText), face => face.StatusText);
    public static readonly DirectProperty<CommandConfirmFace, string> ReasonTextProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, string>(nameof(ReasonText), face => face.ReasonText);
    public static readonly DirectProperty<CommandConfirmFace, IBrush> StatusBrushProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, IBrush>(nameof(StatusBrush), face => face.StatusBrush);
    public static readonly DirectProperty<CommandConfirmFace, bool> UseMatrixProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(UseMatrix), face => face.UseMatrix);
    public static readonly DirectProperty<CommandConfirmFace, bool> UseTextProperty =
        AvaloniaProperty.RegisterDirect<CommandConfirmFace, bool>(nameof(UseText), face => face.UseText);

    private bool _canArm = false;
    private bool _canExecuteConfirmation = false;
    private bool _canCancel = false;
    private bool _armLampOn = false;
    private string _statusText = "";
    private string _reasonText = "";
    private IBrush _statusBrush = Muted;
    private bool _useMatrix = false;
    private bool _useText = true;

    static CommandConfirmFace()
    {
        TitleProperty.Changed.AddClassHandler<CommandConfirmFace>((face, _) => face.RefreshPartNames());
        PreviewStateProperty.Changed.AddClassHandler<CommandConfirmFace>((face, _) => face.Refresh());
        IsBlockedProperty.Changed.AddClassHandler<CommandConfirmFace>((face, _) => face.Refresh());
        InterlockReasonProperty.Changed.AddClassHandler<CommandConfirmFace>((face, _) => face.Refresh());
        BoundsProperty.Changed.AddClassHandler<CommandConfirmFace>((face, _) => face.RefreshWidth());
    }

    public CommandConfirmFace()
    {
        IsHitTestVisible = false;
        Focusable = false;
        Refresh();
    }

    private CommandConfirmButton? _owner;
    private readonly List<Button> _parts = [];

    internal void SetOwner(CommandConfirmButton? owner)
    {
        _owner = owner;
        IsHitTestVisible = owner is not null;
        foreach (var part in _parts) ConfigurePart(part);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _owner?.FaceTemplateChanging(this);
        foreach (var part in _parts)
        {
            part.Click -= PartClicked;
            part.PointerCaptureLost -= CaptureLost;
            part.Focusable = false;
            part.IsHitTestVisible = false;
        }
        _parts.Clear();
        base.OnApplyTemplate(e);
        foreach (var name in new[] { "PART_Arm", "PART_Execute", "PART_Cancel" })
        {
            if (e.NameScope.Find(name) is Button part)
            {
                _parts.Add(part);
                ConfigurePart(part);
                part.Click += PartClicked;
                part.PointerCaptureLost += CaptureLost;
            }
        }
    }

    private void ConfigurePart(Button part)
    {
        part.Focusable = _owner is not null;
        part.IsHitTestVisible = _owner is not null;
        part.IsDefault = false;
        part.IsCancel = false;
        part.Command = null;
        part.ClickMode = ClickMode.Release;
        SetPartName(part);
    }

    private void RefreshPartNames()
    {
        foreach (var part in _parts) SetPartName(part);
    }

    private void SetPartName(Button part)
    {
        var action = part.Name switch { "PART_Arm" => "ARM", "PART_Execute" => "EXECUTE", _ => "CANCEL" };
        var title = _owner is not null && !string.IsNullOrWhiteSpace(Title) ? Title + " — " + action : action;
        if (part is IlluminatedPushButton illuminated) illuminated.Title = title;
        else IndustrialAutomationMetadata.Apply(part, title, null, "CommandConfirmAction");
    }

    internal bool Owns(Button part) => _parts.Contains(part);
    internal Button? FindPart(object? source) => source is Visual visual ?
        _parts.FirstOrDefault(part => ReferenceEquals(part, visual) || visual.GetVisualAncestors().Contains(part)) : null;

    private void PartClicked(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is Button part) _owner?.InvokePart(this, part);
    }

    private void CaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (sender is Button part) _owner?.PartCaptureLost(part);
    }

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public CommandConfirmState PreviewState { get => GetValue(PreviewStateProperty); set => SetValue(PreviewStateProperty, value); }
    public bool IsBlocked { get => GetValue(IsBlockedProperty); set => SetValue(IsBlockedProperty, value); }
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }

    public bool CanArm { get => _canArm; private set => SetAndRaise(CanArmProperty, ref _canArm, value); }
    public bool CanExecuteConfirmation { get => _canExecuteConfirmation; private set => SetAndRaise(CanExecuteConfirmationProperty, ref _canExecuteConfirmation, value); }
    public bool CanCancel { get => _canCancel; private set => SetAndRaise(CanCancelProperty, ref _canCancel, value); }
    public bool ArmLampOn { get => _armLampOn; private set => SetAndRaise(ArmLampOnProperty, ref _armLampOn, value); }
    public string StatusText { get => _statusText; private set => SetAndRaise(StatusTextProperty, ref _statusText, value); }
    public string ReasonText { get => _reasonText; private set => SetAndRaise(ReasonTextProperty, ref _reasonText, value); }
    public IBrush StatusBrush { get => _statusBrush; private set => SetAndRaise(StatusBrushProperty, ref _statusBrush, value); }
    public bool UseMatrix { get => _useMatrix; private set => SetAndRaise(UseMatrixProperty, ref _useMatrix, value); }
    public bool UseText { get => _useText; private set => SetAndRaise(UseTextProperty, ref _useText, value); }

    private void Refresh()
    {
        // A veto takes precedence, including an inconsistent preview fixture.
        var state = IsBlocked ? CommandConfirmState.Unavailable : PreviewState;
        CanArm = state == CommandConfirmState.Ready;
        CanExecuteConfirmation = state == CommandConfirmState.Armed;
        CanCancel = CanExecuteConfirmation;
        ArmLampOn = CanExecuteConfirmation;
        StatusText = ReadoutStrings.Confirmation(state, IsBlocked);
        StatusBrush = IsBlocked || state == CommandConfirmState.Armed ? Amber :
            state == CommandConfirmState.Unavailable ? Muted : White;
        ReasonText = IsBlocked ? InterlockReason ?? string.Empty : string.Empty;
        RefreshWidth();
    }

    private void RefreshWidth()
    {
        // The window retains its fixed height in both modes. Check the actual
        // state's required width, not the longest state's width: short words
        // fit the standard pitch even on the minimum-width face.
        var width = Math.Max(0, Bounds.Width - MatrixHorizontalChrome);
        var requiredWidth = LedMatrixLayout.ContentColumns(StatusText.Length, 7, MatrixCharacterSpacing) * LedMatrixLayout.NominalPitch;
        UseMatrix = StatusText.Length > 0 && StatusReadoutPresentation.Fits(StatusText, MatrixMaximumCells)
            && requiredWidth <= width;
        UseText = !UseMatrix;
    }
}
