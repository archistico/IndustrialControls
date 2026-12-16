using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Two distinct local confirmations before invoking a host command. Not a process acknowledgement or safety interlock.</summary>
public sealed class CommandConfirmButton : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<CommandConfirmButton, string>(nameof(Title), string.Empty);
    public static readonly StyledProperty<ICommand?> CommandProperty = AvaloniaProperty.Register<CommandConfirmButton, ICommand?>(nameof(Command));
    public static readonly StyledProperty<object?> CommandParameterProperty = AvaloniaProperty.Register<CommandConfirmButton, object?>(nameof(CommandParameter));
    public static readonly StyledProperty<bool> IsAuthorizedProperty = AvaloniaProperty.Register<CommandConfirmButton, bool>(nameof(IsAuthorized));
    public static readonly StyledProperty<bool> IsInterlockedProperty = AvaloniaProperty.Register<CommandConfirmButton, bool>(nameof(IsInterlocked));
    public static readonly StyledProperty<string> InterlockReasonProperty = AvaloniaProperty.Register<CommandConfirmButton, string>(nameof(InterlockReason), string.Empty);
    public static readonly StyledProperty<TimeSpan> ConfirmationTimeoutProperty = AvaloniaProperty.Register<CommandConfirmButton, TimeSpan>(nameof(ConfirmationTimeout), TimeSpan.FromSeconds(10), validate: CommandConfirmModel.IsValidTimeout);
    public static readonly DirectProperty<CommandConfirmButton, CommandConfirmState> StateProperty = AvaloniaProperty.RegisterDirect<CommandConfirmButton, CommandConfirmState>(nameof(State), c => c.State);
    public static readonly DirectProperty<CommandConfirmButton, bool> CanArmProperty = AvaloniaProperty.RegisterDirect<CommandConfirmButton, bool>(nameof(CanArm), c => c.CanArm);
    public static readonly DirectProperty<CommandConfirmButton, bool> CanExecuteConfirmationProperty = AvaloniaProperty.RegisterDirect<CommandConfirmButton, bool>(nameof(CanExecuteConfirmation), c => c.CanExecuteConfirmation);
    public static readonly DirectProperty<CommandConfirmButton, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<CommandConfirmButton, string>(nameof(StatusText), c => c.StatusText);

    private readonly CommandConfirmModel _model;
    private readonly SharedControlTimer _timer;
    private readonly List<Visual> _ancestors = [];
    private CommandConfirmFace? _face;
    private WindowBase? _window;
    private ICommand? _subscribed;
    private EventHandler? _commandHandler;
    private bool _initialized, _attached, _handling, _publishing, _publishAgain;
    private CommandConfirmState _state;
    private bool _canArm, _canExecute;
    private string _statusText = "";
    private IPointer? _pointer;
    private Button? _pointerPart, _keyPart;
    private Key? _heldKey;

    public CommandConfirmButton() : this(TimeProvider.System) { }

    internal CommandConfirmButton(TimeProvider clock, SharedDispatcherClock? scheduler = null)
    {
        _model = new CommandConfirmModel(clock);
        _timer = new SharedControlTimer(Dispatcher, manualClock: scheduler) { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += (_, _) => Run(() => { SyncContext(); _model.Tick(); });
        Focusable = true;
        AddHandler(KeyDownEvent, KeyDownWithin, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, KeyUpWithin, RoutingStrategies.Tunnel);
        AddHandler(PointerPressedEvent, PointerDownWithin, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, PointerUpWithin, RoutingStrategies.Tunnel);
        _initialized = true;
        Publish();
    }

    /// <summary>Caption of the local request. Changing it cancels confirmation.</summary>
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Host request command. Availability and invocation are checked independently of feedback.</summary>
    public ICommand? Command { get => GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    /// <summary>Request identity or immutable argument; changing it cancels confirmation.</summary>
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    /// <summary>Explicit authorization supplied by the host; defaults to false.</summary>
    public bool IsAuthorized { get => GetValue(IsAuthorizedProperty); set => SetValue(IsAuthorizedProperty, value); }
    /// <summary>Host veto. Setting it cancels local confirmation.</summary>
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    /// <summary>Human-readable host veto reason; does not itself authorize a request.</summary>
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }
    /// <summary>Monotonic confirmation window, from 1 to 60 seconds; default 10 seconds.</summary>
    public TimeSpan ConfirmationTimeout { get => GetValue(ConfirmationTimeoutProperty); set => SetValue(ConfirmationTimeoutProperty, value); }
    /// <summary>Current local confirmation state, not a plant acknowledgement.</summary>
    public CommandConfirmState State => _state;
    /// <summary>Whether the local arm action is available.</summary>
    public bool CanArm => _canArm;
    /// <summary>Whether a distinct execute action is currently available.</summary>
    public bool CanExecuteConfirmation => _canExecute;
    /// <summary>Current local status caption, including the host veto if present.</summary>
    public string StatusText => _statusText;

    /// <summary>Annuls only the local confirmation, never a request already delivered to the host.</summary>
    public void CancelConfirmation()
    {
        Dispatcher.VerifyAccess();
        Run(() => { _model.Cancel(); InvalidateGesture(); });
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseFace();
        base.OnApplyTemplate(e);
        _face = e.NameScope.Find("PART_Face") as CommandConfirmFace;
        _face?.SetOwner(_attached ? this : null);
        Run(() => SyncContext(identityChanged: true));
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        foreach (var ancestor in this.GetVisualAncestors())
        {
            _ancestors.Add(ancestor);
            ancestor.PropertyChanged += AncestorChanged;
        }
        _window = TopLevel.GetTopLevel(this) as WindowBase;
        if (_window is not null) _window.Deactivated += WindowDeactivated;
        _face?.SetOwner(this);
        SubscribeCommand();
        Run(() => SyncContext(identityChanged: true));
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        UnsubscribeCommand();
        if (_window is not null) _window.Deactivated -= WindowDeactivated;
        _window = null;
        foreach (var ancestor in _ancestors) ancestor.PropertyChanged -= AncestorChanged;
        _ancestors.Clear();
        _face?.SetOwner(null);
        ResetGestures();
        _timer.Stop();
        Run(() => SyncContext(identityChanged: true));
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_initialized) return;
        var property = change.Property;
        if (property == TemplateProperty)
        {
            ReleaseFace();
            Run(() => SyncContext(identityChanged: true));
        }
        else if (property == CommandProperty || property == CommandParameterProperty || property == TitleProperty || property == ConfirmationTimeoutProperty)
        {
            if (property == CommandProperty) SubscribeCommand();
            Run(() => SyncContext(identityChanged: true));
        }
        else if (property == IsAuthorizedProperty || property == IsInterlockedProperty || property == IsVisibleProperty || property == IsEffectivelyEnabledProperty)
            Run(() => SyncContext());
        else if (property == InterlockReasonProperty) PublishIfIdle();
        else if (property == IsKeyboardFocusWithinProperty && !IsKeyboardFocusWithin)
        {
            ResetGestures();
            CancelConfirmation();
        }
    }

    private void AncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsVisibleProperty || change.Property == IsEnabledProperty)
            Run(() => SyncContext());
    }

    private void WindowDeactivated(object? sender, EventArgs e)
    {
        ResetGestures();
        CancelConfirmation();
    }

    private void SubscribeCommand()
    {
        if (_attached && ReferenceEquals(Command, _subscribed)) return;
        UnsubscribeCommand();
        if (!_attached || Command is not { } command) return;
        EventHandler handler = (_, _) =>
        {
            Dispatcher.VerifyAccess();
            if (!_attached || !ReferenceEquals(command, _subscribed)) return;
            Run(() => { SyncContext(); _model.RefreshAvailability(); if (_model.State == CommandConfirmState.Unavailable) InvalidateGesture(); });
        };
        _subscribed = command;
        _commandHandler = handler;
        command.CanExecuteChanged += handler;
    }

    private void UnsubscribeCommand()
    {
        var command = _subscribed;
        var handler = _commandHandler;
        _subscribed = null; _commandHandler = null;
        if (command is not null && handler is not null) command.CanExecuteChanged -= handler;
    }

    private void SyncContext(bool identityChanged = false)
    {
        // Read the complete visibility chain, including ancestor changes that
        // can precede Avalonia's effective-visibility notification.
        var visible = IsVisible && _ancestors.All(a => a.IsVisible);
        var enabled = IsEffectivelyEnabled && IsEnabled && _ancestors.OfType<InputElement>().All(a => a.IsEnabled);
        var context = new CommandConfirmContext(_attached && _face is not null, visible, enabled,
            IsAuthorized, IsInterlocked, Command, CommandParameter, Title ?? string.Empty, ConfirmationTimeout);
        if (identityChanged || !context.PermitsRequest) InvalidateGesture();
        _model.UpdateContext(context, identityChanged);
    }

    // Nested host notifications must still invalidate the model immediately,
    // but intermediate UI publication is deferred to the outer operation.
    private void Run(Action operation)
    {
        var outer = !_handling;
        _handling = true;
        try { operation(); }
        finally
        {
            if (outer) { _handling = false; Publish(); }
        }
    }

    private void PublishIfIdle() { if (!_handling) Publish(); }

    private void Publish()
    {
        if (_publishing) { _publishAgain = true; return; }
        _publishing = true;
        try
        {
            do
            {
                _publishAgain = false;
                var state = _model.State;
                var arm = _model.CanArm;
                var execute = _model.CanExecuteConfirmation;
                var blocked = IsInterlocked;
                SetAndRaise(StateProperty, ref _state, state);
                SetAndRaise(CanArmProperty, ref _canArm, arm);
                SetAndRaise(CanExecuteConfirmationProperty, ref _canExecute, execute);
                SetAndRaise(StatusTextProperty, ref _statusText, ReadoutStrings.Confirmation(state, blocked));
                if (_face is { } face)
                {
                    face.Title = Title ?? string.Empty;
                    face.InterlockReason = InterlockReason ?? string.Empty;
                    face.IsBlocked = blocked;
                    face.PreviewState = state;
                }
                _timer.IsEnabled = _attached && state == CommandConfirmState.Armed;
                IndustrialAutomationMetadata.Apply(this, Title, StatusText + (blocked ? "; " + InterlockReason : ""), "CommandConfirmButton");
                // Changes from metadata/binding subscribers can be synchronous.
            } while (_publishAgain || _state != _model.State || _canArm != _model.CanArm || _canExecute != _model.CanExecuteConfirmation);
        }
        finally { _publishing = false; }
    }

    private void ReleaseFace()
    {
        _face?.SetOwner(null);
        _face = null;
        ResetGestures();
        _model.Cancel();
    }

    internal void FaceTemplateChanging(CommandConfirmFace face)
    {
        if (ReferenceEquals(_face, face)) { ResetGestures(); CancelConfirmation(); }
    }

    internal void InvokePart(CommandConfirmFace face, Button part)
    {
        Dispatcher.VerifyAccess();
        if (_handling || _publishing || !_attached || !ReferenceEquals(_face, face) || !face.Owns(part) ||
            !part.IsEffectivelyEnabled || _pointer is not null || _heldKey.HasValue) return;
        Run(() =>
        {
            SyncContext(); _model.Tick();
            if (part.Name == "PART_Cancel") { _model.Cancel(); return; }
            // Park focus on the group before disabling the active child. Never
            // move focus to EXECUTE automatically or activate a default button.
            if (part.Name == "PART_Arm" && _model.CanArm)
            {
                if ((!IsFocused && !Focus()) || !IsKeyboardFocusWithin) return;
                SyncContext(); _model.TryArm();
            }
            else if (part.Name == "PART_Execute" && _model.CanExecuteConfirmation)
            {
                if (!IsKeyboardFocusWithin) { _model.Cancel(); return; }
                if (!IsFocused && !Focus()) { _model.Cancel(); return; }
                SyncContext(); _model.TryExecute(Publish);
            }
        });
    }

    private void KeyDownWithin(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { e.Handled = true; CancelConfirmation(); return; }
        if (e.Key is not (Key.Enter or Key.Space)) return;
        e.Handled = true;
        if (_heldKey.HasValue || _pointer is not null || e.KeyModifiers != KeyModifiers.None) return;
        _heldKey = e.Key;
        _keyPart = _face?.FindPart(e.Source);
        if (_keyPart?.IsEffectivelyEnabled != true) _keyPart = null;
    }

    private void KeyUpWithin(object? sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Space)) return;
        e.Handled = true;
        if (_heldKey != e.Key) return;
        var part = _keyPart;
        _heldKey = null; _keyPart = null;
        if (part is not null && part.IsFocused && _face is { } face) InvokePart(face, part);
    }

    private void PointerDownWithin(object? sender, PointerPressedEventArgs e)
    {
        if (_pointer is not null || _heldKey.HasValue) { e.Handled = true; return; }
        var part = _face?.FindPart(e.Source);
        if (part is null || !part.IsEffectivelyEnabled ||
            (e.Pointer.Type == PointerType.Mouse && !e.GetCurrentPoint(part).Properties.IsLeftButtonPressed)) return;
        _pointer = e.Pointer; _pointerPart = part;
    }

    private void PointerUpWithin(object? sender, PointerReleasedEventArgs e)
    {
        if (_pointer is null) return;
        if (!ReferenceEquals(_pointer, e.Pointer) ||
            (e.Pointer.Type == PointerType.Mouse && e.InitialPressMouseButton != MouseButton.Left)) { e.Handled = true; return; }
        // Normal release must not be interpreted as abnormal capture loss.
        _pointer = null; _pointerPart = null;
    }

    internal void PartCaptureLost(Button part)
    {
        if (!ReferenceEquals(part, _pointerPart)) return;
        ResetGestures(); CancelConfirmation();
    }

    private void InvalidateGesture()
    {
        _keyPart = null;
        var pointer = _pointer;
        var part = _pointerPart;
        _pointer = null; _pointerPart = null;
        if (pointer is not null && part is not null && ReferenceEquals(pointer.Captured, part)) pointer.Capture(null);
    }

    private void ResetGestures()
    {
        InvalidateGesture();
        _heldKey = null;
    }
}
