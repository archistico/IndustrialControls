using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Avalonia.Input;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Comando momentaneo sinistra-centro-destra con ritorno automatico al centro.
/// </summary>
public sealed class SpringReturnSwitch : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, string>(
            nameof(Title),
            string.Empty);

    public static readonly StyledProperty<string> LeftCaptionProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, string>(
            nameof(LeftCaption),
            "LOWER");

    public static readonly StyledProperty<string> CenterCaptionProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, string>(
            nameof(CenterCaption),
            "HOLD");

    public static readonly StyledProperty<string> RightCaptionProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, string>(
            nameof(RightCaption),
            "RAISE");

    public static readonly StyledProperty<bool> IsInterlockedProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, bool>(
            nameof(IsInterlocked));

    public static readonly StyledProperty<string> InterlockReasonProperty =
        AvaloniaProperty.Register<SpringReturnSwitch, string>(
            nameof(InterlockReason),
            "MOMENTARY COMMAND NOT PERMITTED");

    public static readonly DirectProperty<SpringReturnSwitch, SpringReturnPosition> PositionProperty =
        AvaloniaProperty.RegisterDirect<SpringReturnSwitch, SpringReturnPosition>(
            nameof(Position),
            control => control.Position);

    public static readonly DirectProperty<SpringReturnSwitch, int> PositionIndexProperty =
        AvaloniaProperty.RegisterDirect<SpringReturnSwitch, int>(
            nameof(PositionIndex),
            control => control.PositionIndex);

    public static readonly DirectProperty<SpringReturnSwitch, string> PositionLabelsProperty =
        AvaloniaProperty.RegisterDirect<SpringReturnSwitch, string>(
            nameof(PositionLabels),
            control => control.PositionLabels);

    public static readonly DirectProperty<SpringReturnSwitch, string> StateTextProperty =
        AvaloniaProperty.RegisterDirect<SpringReturnSwitch, string>(
            nameof(StateText),
            control => control.StateText);

    public static readonly DirectProperty<SpringReturnSwitch, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<SpringReturnSwitch, string>(
            nameof(StatusText),
            control => control.StatusText);

    private IPointer? _capturedPointer;
    private Key? _heldKey, _blockedKey;
    private SpringReturnPosition _position =
        SpringReturnPosition.Center;
    private int _positionIndex = 1;
    private string _positionLabels =
        "LOWER|HOLD|RAISE";
    private string _stateText = "HOLD";
    private string _statusText =
        "COMMAND AVAILABLE";

    static SpringReturnSwitch()
    {
        TitleProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.RefreshState());
        LeftCaptionProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.RefreshState());
        CenterCaptionProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.RefreshState());
        RightCaptionProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.RefreshState());
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.OnAvailabilityChanged());
        IsVisibleProperty.Changed.AddClassHandler<SpringReturnSwitch>((control, _) => { if (!control.IsVisible) control.Release(); });
        IsInterlockedProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.OnAvailabilityChanged());
        InterlockReasonProperty.Changed.AddClassHandler<SpringReturnSwitch>(
            (control, _) => control.RefreshState());
    }

    public SpringReturnSwitch()
    {
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.MomentaryNotPermitted");
        Focusable = true;
        RefreshState();
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string LeftCaption
    {
        get => GetValue(LeftCaptionProperty);
        set => SetValue(LeftCaptionProperty, value);
    }

    public string CenterCaption
    {
        get => GetValue(CenterCaptionProperty);
        set => SetValue(CenterCaptionProperty, value);
    }

    public string RightCaption
    {
        get => GetValue(RightCaptionProperty);
        set => SetValue(RightCaptionProperty, value);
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

    public SpringReturnPosition Position
    {
        get => _position;
        private set => SetAndRaise(
            PositionProperty,
            ref _position,
            value);
    }

    public int PositionIndex
    {
        get => _positionIndex;
        private set => SetAndRaise(
            PositionIndexProperty,
            ref _positionIndex,
            value);
    }

    public string PositionLabels
    {
        get => _positionLabels;
        private set => SetAndRaise(
            PositionLabelsProperty,
            ref _positionLabels,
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

    public string StatusText
    {
        get => _statusText;
        private set => SetAndRaise(
            StatusTextProperty,
            ref _statusText,
            value);
    }

    private bool CanPress => IsEffectivelyEnabled && !IsInterlocked;

    public bool PressLeft() => Press(SpringReturnPosition.Left);

    public bool PressRight() => Press(SpringReturnPosition.Right);

    private bool Press(SpringReturnPosition position)
    {
        if (!CanPress || _heldKey.HasValue || _capturedPointer is not null)
        {
            return false;
        }

        SetPosition(position);
        return true;
    }

    public void Release()
    {
        // Clear ownership first. Releasing capture can synchronously raise CaptureLost.
        var pointer = _capturedPointer;
        _capturedPointer = null;
        if (_heldKey.HasValue) _blockedKey = _heldKey;
        _heldKey = null;
        if (pointer?.Captured == this)
        {
            pointer.Capture(null);
        }

        SetPosition(SpringReturnPosition.Center);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is not (Key.Left or Key.Down or Key.Right or Key.Up))
        {
            base.OnKeyDown(e);
            return;
        }

        e.Handled = true;
        if (!CanPress || !IsEffectivelyVisible || _blockedKey == e.Key || e.KeyModifiers != KeyModifiers.None || Position != SpringReturnPosition.Center || _capturedPointer is not null)
        {
            return;
        }

        _heldKey = e.Key;
        SetPosition(e.Key is Key.Left or Key.Down
            ? SpringReturnPosition.Left
            : SpringReturnPosition.Right);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (_blockedKey == e.Key) { _blockedKey = null; e.Handled = true; return; }
        if (_heldKey == e.Key)
        {
            _heldKey = null;
            Release();
            e.Handled = true;
            return;
        }

        base.OnKeyUp(e);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        e.Handled = true;
        if (!CanPress || !IsEffectivelyVisible || Position != SpringReturnPosition.Center || _capturedPointer is not null ||
            !e.Pointer.IsPrimary || !e.Properties.IsLeftButtonPressed || e.Properties.IsRightButtonPressed || e.Properties.IsMiddleButtonPressed)
        {
            return;
        }

        Focus();
        if (!CanPress || !IsEffectivelyVisible || !IsFocused || Position != SpringReturnPosition.Center)
        {
            return;
        }

        _capturedPointer = e.Pointer;
        e.Pointer.Capture(this);
        if (e.Pointer.Captured != this || _capturedPointer != e.Pointer)
        {
            Release();
            return;
        }

        SetPosition(e.GetPosition(this).X < Bounds.Width / 2.0
            ? SpringReturnPosition.Left
            : SpringReturnPosition.Right);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (_capturedPointer == e.Pointer)
        {
            Release();
            e.Handled = true;
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_capturedPointer == e.Pointer)
        {
            Release();
        }
        base.OnPointerCaptureLost(e);
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        Release();
        base.OnLostFocus(e);
    }

    private WindowBase? _operatorWindow;
    private readonly List<Visual> _operatorAncestors = new();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _operatorWindow = TopLevel.GetTopLevel(this) as WindowBase;
        if (_operatorWindow is not null) _operatorWindow.Deactivated += OnOperatorWindowDeactivated;
        foreach (var ancestor in this.GetVisualAncestors())
        {
            _operatorAncestors.Add(ancestor);
            ancestor.PropertyChanged += OnOperatorAncestorChanged;
        }
    }

    private void OnOperatorWindowDeactivated(object? sender, EventArgs e) => Release();

    private void OnOperatorAncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == IsVisibleProperty && sender is Visual { IsVisible: false }) Release();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_operatorWindow is not null) _operatorWindow.Deactivated -= OnOperatorWindowDeactivated;
        _operatorWindow = null;
        foreach (var ancestor in _operatorAncestors) ancestor.PropertyChanged -= OnOperatorAncestorChanged;
        _operatorAncestors.Clear();
        Release();
        _blockedKey = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnAvailabilityChanged()
    {
        if (!CanPress)
        {
            Release();
        }
        else
        {
            RefreshState();
        }
    }

    private void SetPosition(
        SpringReturnPosition position)
    {
        Position = position;
        RefreshState();
    }

    private void RefreshState()
    {
        PositionLabels = string.Concat(
            LeftCaption,
            "|",
            CenterCaption,
            "|",
            RightCaption);

        PositionIndex = Position switch
        {
            SpringReturnPosition.Left => 0,
            SpringReturnPosition.Right => 2,
            _ => 1
        };

        StateText = Position switch
        {
            SpringReturnPosition.Left =>
                LeftCaption,
            SpringReturnPosition.Right =>
                RightCaption,
            _ =>
                CenterCaption
        };

        StatusText = IsInterlocked
            ? string.Concat(
                ReadoutStrings.Text("Operator.InterlockPrefix"),
                InterlockReason)
            : !IsEffectivelyEnabled ? ReadoutStrings.Text("Operator.Disabled")
            : Position == SpringReturnPosition.Center
                ? ReadoutStrings.Text("Operator.SpringReturnReady")
                : ReadoutStrings.Text("Operator.CommandHeld");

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
            string.Concat(
                "Position ",
                StateText,
                "; ",
                StatusText),
            "SpringReturnSwitch");
    }
}
