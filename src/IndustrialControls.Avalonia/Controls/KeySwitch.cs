using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Maintained two/three-position key selector. Sends host requests; never changes the observed position or key presence.</summary>
public sealed class KeySwitch : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<KeySwitch, string>(nameof(Title), string.Empty);
    public static readonly StyledProperty<KeySwitchConfiguration?> ConfigurationProperty = AvaloniaProperty.Register<KeySwitch, KeySwitchConfiguration?>(nameof(Configuration), KeySwitchConfiguration.Default);
    public static readonly StyledProperty<KeySwitchObservation> ObservationProperty = AvaloniaProperty.Register<KeySwitch, KeySwitchObservation>(nameof(Observation), KeySwitchObservation.Empty);
    public static readonly StyledProperty<bool> IsAuthorizedProperty = AvaloniaProperty.Register<KeySwitch, bool>(nameof(IsAuthorized));
    public static readonly StyledProperty<bool> IsInterlockedProperty = AvaloniaProperty.Register<KeySwitch, bool>(nameof(IsInterlocked));
    public static readonly StyledProperty<string> InterlockReasonProperty = AvaloniaProperty.Register<KeySwitch, string>(nameof(InterlockReason), string.Empty);
    public static readonly StyledProperty<int> AllowedPositionsMaskProperty = AvaloniaProperty.Register<KeySwitch, int>(nameof(AllowedPositionsMask), validate: value => value >= 0);
    public static readonly StyledProperty<bool> IsKeyRemovalAuthorizedProperty = AvaloniaProperty.Register<KeySwitch, bool>(nameof(IsKeyRemovalAuthorized));
    public static readonly StyledProperty<ICommand?> RequestCommandProperty = AvaloniaProperty.Register<KeySwitch, ICommand?>(nameof(RequestCommand));
    public static readonly StyledProperty<object?> RequestContextProperty = AvaloniaProperty.Register<KeySwitch, object?>(nameof(RequestContext));
    public static readonly DirectProperty<KeySwitch, string?> SelectedLabelProperty = AvaloniaProperty.RegisterDirect<KeySwitch, string?>(nameof(SelectedLabel), c => c.SelectedLabel);
    public static readonly DirectProperty<KeySwitch, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<KeySwitch, string>(nameof(StatusText), c => c.StatusText);
    public static readonly DirectProperty<KeySwitch, bool> CanRemoveKeyProperty = AvaloniaProperty.RegisterDirect<KeySwitch, bool>(nameof(CanRemoveKey), c => c.CanRemoveKey);
    public static readonly DirectProperty<KeySwitch, int> AvailablePositionsMaskProperty = AvaloniaProperty.RegisterDirect<KeySwitch, int>(nameof(AvailablePositionsMask), c => c.AvailablePositionsMask);

    internal const int RemoveTarget = -1;
    private readonly KeySwitchModel _model = new();
    private readonly List<Visual> _ancestors = [];
    private KeySwitchFace? _face;
    private WindowBase? _window;
    private ICommand? _subscribed;
    private EventHandler? _commandHandler;
    private bool _initialized, _attached, _processing, _publishing, _publishAgain;
    private string? _selectedLabel;
    private string _statusText = "";
    private bool _canRemove;
    private int _availableMask;
    private IPointer? _pointer;
    private int? _pointerTarget, _keyTarget;
    private long _pointerRevision, _keyRevision;
    private Key? _heldKey;
    private bool _keyRemovalFocus;

    public KeySwitch()
    {
        Focusable = true;
        AddHandler(PointerPressedEvent, PointerDownWithin, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, PointerUpWithin, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, KeyDownWithin, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, KeyUpWithin, RoutingStrategies.Tunnel);
        _initialized = true;
        Publish();
    }

    /// <summary>Visible host-supplied title and default automation name.</summary>
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Immutable two- or three-position configuration; null indicates invalid configuration.</summary>
    public KeySwitchConfiguration? Configuration { get => GetValue(ConfigurationProperty); set => SetValue(ConfigurationProperty, value); }
    /// <summary>Host-owned observation; operator input never sets this property.</summary>
    public KeySwitchObservation Observation { get => GetValue(ObservationProperty); set => SetValue(ObservationProperty, value); }
    /// <summary>Host permission for requests; defaults to false. Not an authentication mechanism.</summary>
    public bool IsAuthorized { get => GetValue(IsAuthorizedProperty); set => SetValue(IsAuthorizedProperty, value); }
    /// <summary>Host veto for requests; does not change the observed key position.</summary>
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    /// <summary>Host diagnostic reason shown when interlocked.</summary>
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }
    /// <summary>Nonnegative bitmask of permitted destination indices; default denies all.</summary>
    public int AllowedPositionsMask { get => GetValue(AllowedPositionsMaskProperty); set => SetValue(AllowedPositionsMaskProperty, value); }
    /// <summary>Additional host permission for requesting removal from a removable position.</summary>
    public bool IsKeyRemovalAuthorized { get => GetValue(IsKeyRemovalAuthorizedProperty); set => SetValue(IsKeyRemovalAuthorizedProperty, value); }
    /// <summary>Receives a KeySwitchRequest; command success is not a process acknowledgement.</summary>
    public ICommand? RequestCommand { get => GetValue(RequestCommandProperty); set => SetValue(RequestCommandProperty, value); }
    /// <summary>Host context captured in each request; refresh availability after unnotified mutable changes.</summary>
    public object? RequestContext { get => GetValue(RequestContextProperty); set => SetValue(RequestContextProperty, value); }
    /// <summary>Observed label when the position and its quality are valid; otherwise null.</summary>
    public string? SelectedLabel => _selectedLabel;
    /// <summary>Current diagnostic text, not an acknowledgement of a process request.</summary>
    public string StatusText => _statusText;
    /// <summary>Advisory availability of a removal request, subject to a fresh host check.</summary>
    public bool CanRemoveKey => _canRemove;
    /// <summary>Advisory mask of currently available destinations, excluding the observed position.</summary>
    public int AvailablePositionsMask => _availableMask;

    /// <summary>Invalidates an in-progress gesture and rechecks host availability, including mutable context changes not signalled by bindings.</summary>
    public void RefreshRequestAvailability()
    {
        Dispatcher.VerifyAccess();
        Update(force: true);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseFace();
        base.OnApplyTemplate(e);
        _face = e.NameScope.Find("PART_Face") as KeySwitchFace;
        _face?.SetOwner(_attached ? this : null);
        Update(force: true);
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
        Update(force: true);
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
        Update(force: true);
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_initialized) return;
        var property = change.Property;
        if (property == TemplateProperty)
        {
            ReleaseFace(); Update(force: true);
        }
        else if (property == RequestCommandProperty)
        {
            // Invalidate before invoking custom command event accessors.
            SyncContext(force: true); SubscribeCommand(); Update();
        }
        else if (property == ConfigurationProperty || property == ObservationProperty || property == TitleProperty ||
            property == IsAuthorizedProperty || property == IsInterlockedProperty || property == AllowedPositionsMaskProperty ||
            property == IsKeyRemovalAuthorizedProperty || property == RequestContextProperty || property == IsVisibleProperty ||
            property == IsEffectivelyEnabledProperty || property == IsEnabledProperty || property == InterlockReasonProperty)
            Update(force: true);
        else if (property == IsKeyboardFocusWithinProperty && !IsKeyboardFocusWithin)
        {
            ResetGestures(); Update(force: true);
        }
    }

    private void AncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsVisibleProperty || change.Property == IsEnabledProperty) Update(force: true);
    }
    private void WindowDeactivated(object? sender, EventArgs e) { ResetGestures(); Update(force: true); }

    private void SubscribeCommand()
    {
        if (_attached && ReferenceEquals(RequestCommand, _subscribed)) return;
        UnsubscribeCommand();
        if (!_attached || RequestCommand is not { } command) return;
        EventHandler handler = (_, _) =>
        {
            Dispatcher.VerifyAccess();
            if (_attached && ReferenceEquals(command, _subscribed)) Update(force: true);
        };
        _subscribed = command; _commandHandler = handler;
        command.CanExecuteChanged += handler;
    }

    private void UnsubscribeCommand()
    {
        var command = _subscribed; var handler = _commandHandler;
        _subscribed = null; _commandHandler = null;
        if (command is not null && handler is not null) command.CanExecuteChanged -= handler;
    }

    private void SyncContext(bool force = false)
    {
        var visible = IsVisible && _ancestors.All(a => a.IsVisible);
        var enabled = IsEnabled && IsEffectivelyEnabled && _ancestors.OfType<InputElement>().All(a => a.IsEnabled);
        var revision = _model.Revision;
        _model.UpdateContext(new(Configuration, Observation, _attached && _face?.HasParts == true,
            visible, enabled, IsAuthorized, IsInterlocked, AllowedPositionsMask, IsKeyRemovalAuthorized,
            RequestCommand, RequestContext, Title ?? string.Empty), force);
        if (revision != _model.Revision) InvalidateGesture();
    }

    // Nested host notifications invalidate the model synchronously but never
    // reenter CanExecute or Execute. A stale availability snapshot fails closed.
    private void Update(bool force = false)
    {
        SyncContext(force);
        if (_processing) return;
        _processing = true;
        try { _model.RefreshAvailability(); }
        finally { _processing = false; Publish(); }
    }

    private void Publish()
    {
        if (_publishing) { _publishAgain = true; return; }
        _publishing = true;
        try
        {
            do
            {
                _publishAgain = false;
                var label = _model.SelectedLabel;
                var status = _model.Status;
                var text = ReadoutStrings.KeySwitch(status);
                var canRemove = _model.CanRemoveKey;
                var mask = _model.AvailablePositionsMask;
                SetAndRaise(SelectedLabelProperty, ref _selectedLabel, label);
                SetAndRaise(StatusTextProperty, ref _statusText, text);
                SetAndRaise(CanRemoveKeyProperty, ref _canRemove, canRemove);
                SetAndRaise(AvailablePositionsMaskProperty, ref _availableMask, mask);
                _face?.Present(Title ?? "", Configuration, Observation, status, canRemove, InterlockReason ?? "");
                IndustrialAutomationMetadata.Apply(this, Title, (label ?? ReadoutStrings.KeySwitch(KeySwitchStatus.NoData)) + "; " + text +
                    (IsInterlocked ? "; " + InterlockReason : ""), "KeySwitch");
            } while (_publishAgain);
        }
        finally { _publishing = false; }
    }

    private void ReleaseFace()
    {
        _face?.SetOwner(null); _face = null; ResetGestures(); _model.Invalidate();
    }
    internal void FaceTemplateChanged(KeySwitchFace face)
    {
        if (ReferenceEquals(face, _face)) Update(force: true);
    }

    private bool CanTarget(int target) => target == RemoveTarget ? _model.CanRemoveKey : _model.CanSelect(target);
    private int? HitTarget(Point point) => _face is { } face && this.TranslatePoint(point, face) is Point local ? face.HitTarget(local) : null;

    private void Request(int target, long revision)
    {
        if (_processing || _publishing || !_attached) return;
        _processing = true;
        try
        {
            SyncContext();
            _model.TryRequest(target == RemoveTarget ? KeySwitchRequestKind.RemoveKey : KeySwitchRequestKind.SelectPosition,
                target == RemoveTarget ? null : target, revision);
            // Separate availability evaluation after the attempt; never retry the request.
            _model.RefreshAvailability();
        }
        finally { _processing = false; Publish(); }
    }

    // Native Button automation activation (pointer and keyboard are consumed by
    // the group tunnel handlers, so these paths cannot produce a second click).
    internal void InvokeRemove(KeySwitchFace face)
    {
        Dispatcher.VerifyAccess();
        if (ReferenceEquals(_face, face) && _pointer is null && !_heldKey.HasValue && CanTarget(RemoveTarget))
            Request(RemoveTarget, _model.Revision);
    }

    private void PointerDownWithin(object? sender, PointerPressedEventArgs e)
    {
        if (_pointer is not null || _heldKey.HasValue) { e.Handled = true; return; }
        if (e.Pointer.Type == PointerType.Mouse && !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var target = HitTarget(e.GetPosition(this));
        if (!target.HasValue) return;
        e.Handled = true;
        if (_processing || _publishing || !CanTarget(target.Value)) return;
        var revision = _model.Revision;
        var focused = target == RemoveTarget ? _face?.FocusRemoval() == true : Focus();
        if (!focused || !IsKeyboardFocusWithin || revision != _model.Revision ||
            target != HitTarget(e.GetPosition(this)) || !CanTarget(target.Value)) return;
        _pointerTarget = target; _pointerRevision = _model.Revision; _pointer = e.Pointer;
        e.Pointer.Capture(this);
        if (!ReferenceEquals(e.Pointer.Captured, this)) InvalidateGesture();
    }

    private void PointerUpWithin(object? sender, PointerReleasedEventArgs e)
    {
        if (_pointer is null) return;
        e.Handled = true;
        if (!ReferenceEquals(_pointer, e.Pointer) || (e.Pointer.Type == PointerType.Mouse && e.InitialPressMouseButton != MouseButton.Left)) return;
        var target = _pointerTarget; var revision = _pointerRevision;
        var valid = target.HasValue && target == HitTarget(e.GetPosition(this)) && IsKeyboardFocusWithin && ReferenceEquals(e.Pointer.Captured, this);
        InvalidateGesture();
        if (valid) Request(target!.Value, revision);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_pointer is not null) { InvalidateGesture(); Update(force: true); }
        base.OnPointerCaptureLost(e);
    }

    private void KeyDownWithin(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { InvalidateGesture(); Update(force: true); e.Handled = true; return; }
        if (e.Key is not (Key.Left or Key.Right or Key.Up or Key.Down or Key.Enter or Key.Space)) return;
        e.Handled = true;
        if (_heldKey.HasValue || _pointer is not null || e.KeyModifiers != KeyModifiers.None) return;
        _heldKey = e.Key;
        _keyRemovalFocus = _face?.RemoveFocused == true;
        int? target = null;
        if (_keyRemovalFocus && e.Key is (Key.Enter or Key.Space)) target = RemoveTarget;
        else if (IsFocused && _model.ConfirmedPosition is int index)
        {
            if (e.Key is Key.Left or Key.Up) target = index - 1;
            if (e.Key is Key.Right or Key.Down) target = index + 1;
            // -1 is reserved for removal and must never be reached via adjacency.
            if (target is < 0) target = null;
        }
        _keyTarget = target.HasValue && CanTarget(target.Value) ? target : null;
        _keyRevision = _model.Revision;
    }

    private void KeyUpWithin(object? sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Left or Key.Right or Key.Up or Key.Down or Key.Enter or Key.Space)) return;
        e.Handled = true;
        if (_heldKey != e.Key) return;
        var target = _keyTarget; var revision = _keyRevision;
        var focused = _keyRemovalFocus ? _face?.RemoveFocused == true : IsFocused;
        _heldKey = null; _keyTarget = null;
        if (focused && target.HasValue && e.KeyModifiers == KeyModifiers.None) Request(target.Value, revision);
    }

    private void InvalidateGesture()
    {
        _keyTarget = null; _pointerTarget = null;
        var pointer = _pointer; _pointer = null;
        if (pointer is not null && ReferenceEquals(pointer.Captured, this)) pointer.Capture(null);
    }
    private void ResetGestures() { InvalidateGesture(); _heldKey = null; }
}
