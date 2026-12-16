using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Origin of a request; not acknowledgement by the host.</summary>
public enum KnobRequestOrigin { Pointer, Keyboard, Wheel, Explicit }

/// <summary>Operator candidate and the acquired value on which it was based.</summary>
public sealed class KnobValueRequestedEventArgs(double previousValue, double value, KnobRequestOrigin origin) : EventArgs
{
    public double PreviousValue { get; } = previousValue;
    public double Value { get; } = value;
    public KnobRequestOrigin Origin { get; } = origin;
}

public sealed partial class IndustrialKnob
{
    public static readonly StyledProperty<bool> IsCommandEnabledProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(IsCommandEnabled));
    public static readonly StyledProperty<bool> RequireSetProperty = AvaloniaProperty.Register<IndustrialKnob, bool>(nameof(RequireSet));
    public static readonly StyledProperty<double> SmallChangeProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(SmallChange), 1, validate: v => double.IsFinite(v) && v > 0);
    public static readonly StyledProperty<double> LargeChangeProperty = AvaloniaProperty.Register<IndustrialKnob, double>(nameof(LargeChange), 10, validate: v => double.IsFinite(v) && v > 0);
    public static readonly DirectProperty<IndustrialKnob, IndustrialKnobPresentation> DialPresentationProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, IndustrialKnobPresentation>(nameof(DialPresentation), c => c.DialPresentation);
    public static readonly DirectProperty<IndustrialKnob, double?> PreviewValueProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, double?>(nameof(PreviewValue), c => c.PreviewValue);
    public static readonly DirectProperty<IndustrialKnob, bool> CanConfirmProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, bool>(nameof(CanConfirm), c => c.CanConfirm);
    public static readonly DirectProperty<IndustrialKnob, string> OperatorStatusTextProperty = AvaloniaProperty.RegisterDirect<IndustrialKnob, string>(nameof(OperatorStatusText), c => c.OperatorStatusText);

    public bool IsCommandEnabled { get => GetValue(IsCommandEnabledProperty); set => SetValue(IsCommandEnabledProperty, value); }
    public bool RequireSet { get => GetValue(RequireSetProperty); set => SetValue(RequireSetProperty, value); }
    public double SmallChange { get => GetValue(SmallChangeProperty); set => SetValue(SmallChangeProperty, value); }
    public double LargeChange { get => GetValue(LargeChangeProperty); set => SetValue(LargeChangeProperty, value); }
    public IndustrialKnobPresentation DialPresentation => _dialPresentation ?? Presentation;
    public double? PreviewValue => _previewValue;
    public bool CanConfirm => _canConfirm;
    public string OperatorStatusText => _operatorStatusText;
    public event EventHandler<KnobValueRequestedEventArgs>? ValueRequested;

    private IndustrialKnobPresentation _dialPresentation = null!;
    private bool _refreshingOperator, _refreshOperatorAgain, _refreshingContext;
    private double? _previewValue, _candidate;
    private bool _canConfirm, _inputInitialized, _emitting;
    private string _operatorStatusText = "READ ONLY";
    private int _contextDepth;
    private long _contextRevision;
    private IndustrialKnobDial? _dial;
    private Button? _setButton;
    private IPointer? _pointer;
    private Size _dragSize;
    private KnobRotationGesture? _rotation;
    private IndustrialKnobPresentation? _rotationFrame;
    private Key? _key, _blockedKey;

    private bool OperatorAvailable => IsCommandEnabled && IsEffectivelyEnabled && !IsInterlocked && ValueQuality == SignalQuality.Good && Presentation.Fraction.HasValue && AllowedRange.HasValue;
    private bool CanEdit => _inputInitialized && _contextDepth == 0 && !_emitting && !_refreshingOperator && OperatorAvailable;
    private bool IsEditing => _pointer is not null || _key.HasValue;

    private void OnKnobContextChanged()
    {
        if (!_inputInitialized) return;
        _contextRevision++;
        if (_refreshingContext) { ClearInteraction(); return; }
        _contextDepth++;
        _refreshingContext = true;
        try
        {
            ClearInteraction();
            long revision;
            do
            {
                revision = _contextRevision;
                RefreshPresentation();
            } while (revision != _contextRevision);
        }
        finally { _refreshingContext = false; _contextDepth--; }
    }

    private void RefreshOperatorPresentation()
    {
        if (_refreshingOperator) { _refreshOperatorAgain = true; return; }
        _refreshingOperator = true;
        try
        {
            do
            {
                _refreshOperatorAgain = false;
                PublishOperatorPresentation();
            } while (_refreshOperatorAgain);
        }
        finally { _refreshingOperator = false; }
    }

    private void PublishOperatorPresentation()
    {
        var preview = _candidate;
        // Presentation continues to represent the acquired value. Only the dial
        // and the explicitly labelled preview change during operator interaction.
        SetAndRaise(DialPresentationProperty, ref _dialPresentation,
            preview is double v ? Presentation.WithValue(v) : Presentation);
        SetAndRaise(PreviewValueProperty, ref _previewValue, preview);
        SetAndRaise(CanConfirmProperty, ref _canConfirm,
            OperatorAvailable && RequireSet && !IsEditing && preview is double requested && requested != Value && IsAllowedTarget(requested));
        var text = IsInterlocked ? ReadoutStrings.Text("Operator.InterlockedPrefix") + $"{InterlockReason}" : !IsCommandEnabled ? ReadoutStrings.Text("Operator.ReadOnly") : !IsEffectivelyEnabled ? ReadoutStrings.Text("Operator.Disabled") :
            AllowedRange is null ? ReadoutStrings.Text("Operator.InvalidLimits") : !OperatorAvailable ? ReadoutStrings.Text("Operator.CommandBlocked") : preview is double candidate ?
            ReadoutStrings.Text("Operator.PreviewPrefix") + $"{candidate.ToString("G", CultureInfo.InvariantCulture)} {Unit}" +
            (!IsAllowedTarget(candidate) ? ReadoutStrings.Text("Operator.OutsideSuffix") : IsEditing ? ReadoutStrings.Text("Operator.ReleaseSuffix") : RequireSet ? ReadoutStrings.Text("Operator.SetSuffix") : "") : ReadoutStrings.Text("Operator.CommandAvailable");
        SetAndRaise(OperatorStatusTextProperty, ref _operatorStatusText, text);
        SetAndRaise(LimitsTextProperty, ref _limitsText, DescribeLimits());
        if (OperatorAvailable) PseudoClasses.Add(":operator");
        else PseudoClasses.Remove(":operator");
        IndustrialAutomationMetadata.Apply(this, Title,
            $"Acquired {Value.ToString("G17", CultureInfo.InvariantCulture)} {Unit}; " +
            $"range {Minimum.ToString("G17", CultureInfo.InvariantCulture)} to {Maximum.ToString("G17", CultureInfo.InvariantCulture)}; {StatusText}; {OperatorStatusText}; {LimitsText}." +
            (ShowFeedback ? $" PV {FeedbackValue?.ToString("G17", CultureInfo.InvariantCulture) ?? "NO DATA"} {Unit}; {FeedbackStatusText}." : ""), "IndustrialKnob");
    }

    private void ClearInteraction()
    {
        var pointer = _pointer;
        _rotation?.Cancel();
        _rotation = null;
        _rotationFrame = null;
        _pointer = null;
        if (_key.HasValue) _blockedKey = _key;
        _key = null;
        _candidate = null;
        if (pointer is not null && pointer.Captured == this) pointer.Capture(null);
    }

    /// <summary>Discard a gesture or staged candidate without emitting a request.</summary>
    public void CancelOperatorEdit()
    {
        _contextRevision++;
        _contextDepth++;
        try { ClearInteraction(); RefreshOperatorPresentation(); }
        finally { _contextDepth--; }
    }

    /// <summary>Submit an exact candidate, or stage it if SET is required. Never writes Value.</summary>
    public bool TryRequestValue(double value)
    {
        if (!CanEdit || IsEditing || value == Value || !IsAllowedTarget(value)) return false;
        return StageOrEmit(value, KnobRequestOrigin.Explicit);
    }

    /// <summary>Confirm the staged candidate once. The host still owns Value.</summary>
    public bool TryConfirm()
    {
        if (!CanEdit || IsEditing || !RequireSet || _candidate is not double candidate) return false;
        return Emit(candidate, KnobRequestOrigin.Explicit);
    }

    private bool StageOrEmit(double candidate, KnobRequestOrigin origin)
    {
        if (!CanEdit) return false;
        if (!IsAllowedTarget(candidate)) { CancelOperatorEdit(); return false; }
        if (candidate == Value) { CancelOperatorEdit(); return false; }
        if (!RequireSet) return Emit(candidate, origin);
        var revision = _contextRevision;
        _candidate = candidate;
        RefreshOperatorPresentation();
        return revision == _contextRevision && CanEdit && _candidate == candidate;
    }

    private bool Emit(double candidate, KnobRequestOrigin origin)
    {
        if (!CanEdit || candidate == Value || !IsAllowedTarget(candidate)) return false;
        var revision = _contextRevision;
        var previous = Value;
        _emitting = true;
        try
        {
            ClearInteraction();
            RefreshOperatorPresentation();
            // Direct-property notifications can run arbitrary host code. Check
            // again after clearing the preview and releasing capture, before emission.
            if (revision != _contextRevision || _contextDepth != 0 || !OperatorAvailable ||
                Value != previous || !IsAllowedTarget(candidate) || ValueRequested is not { } handler)
                return false;
            handler(this, new KnobValueRequestedEventArgs(previous, candidate, origin));
            return true;
        }
        finally { _emitting = false; }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        CancelOperatorEdit();
        if (_setButton is not null) _setButton.Click -= OnSetClick;
        base.OnApplyTemplate(e);
        _dial = e.NameScope.Find("PART_Dial") as IndustrialKnobDial;
        _setButton = e.NameScope.Find("PART_Set") as Button;
        if (_setButton is not null) _setButton.Click += OnSetClick;
    }

    private void OnSetClick(object? sender, RoutedEventArgs e) { TryConfirm(); e.Handled = true; }

    private double? PointerAngle(PointerEventArgs e, bool requireKnob)
    {
        if (_dial is not { } dial) return null;
        var fit = Math.Min(dial.Bounds.Width, dial.Bounds.Height) / 260;
        if (!double.IsFinite(fit) || fit <= 0) return null;
        var point = e.GetPosition(dial);
        var x = (point.X - dial.Bounds.Width / 2) / fit;
        var y = (point.Y - dial.Bounds.Height / 2) / fit;
        // Only the shaft starts a gesture; outside the dial capture continues.
        if (requireKnob && (Math.Abs(x) > 58 || Math.Abs(y) > 58 || x * x + y * y > 58 * 58)) return null;
        return KnobGeometry.PointerAngle(x, y, 12);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || !CanEdit || !IsEffectivelyVisible || IsEditing || _dial is not { } dial ||
            e.Pointer.Type != PointerType.Mouse || !e.Pointer.IsPrimary || !e.Properties.IsLeftButtonPressed ||
            e.Properties.IsRightButtonPressed || e.Properties.IsMiddleButtonPressed ||
            PointerAngle(e, true) is not double angle) return;
        var revision = _contextRevision;
        Focus(NavigationMethod.Pointer);
        if (revision != _contextRevision || !CanEdit || !IsFocused || Presentation.Scale is not { } scale) return;
        var frame = Presentation;
        _rotationFrame = frame;
        _rotation = new KnobRotationGesture(scale, frame.Geometry, _candidate ?? Value, angle);
        _dragSize = dial.Bounds.Size;
        _pointer = e.Pointer;
        e.Handled = true;
        e.PreventGestureRecognition();
        e.Pointer.Capture(this);
        if (_pointer != e.Pointer || e.Pointer.Captured != this) { CancelOperatorEdit(); return; }
        RefreshOperatorPresentation();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_pointer != e.Pointer || _rotation is not { } rotation) return;
        e.Handled = true;
        if (!CanEdit || !IsEffectivelyVisible || e.Pointer.Captured != this || _dial?.Bounds.Size != _dragSize ||
            !e.Properties.IsLeftButtonPressed || e.Properties.IsRightButtonPressed || e.Properties.IsMiddleButtonPressed)
        { CancelOperatorEdit(); return; }
        rotation.Update(PointerAngle(e, false));
        _candidate = rotation.Preview == Value ? null : rotation.Preview;
        RefreshOperatorPresentation();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_pointer != e.Pointer || _rotation is not { } rotation || _rotationFrame is not { } frame) return;
        e.Handled = true;
        if (!CanEdit || !IsEffectivelyVisible || e.Pointer.Captured != this || _dial?.Bounds.Size != _dragSize ||
            e.InitialPressMouseButton != MouseButton.Left || e.Properties.IsRightButtonPressed || e.Properties.IsMiddleButtonPressed || frame.Scale is not { } scale || !ReferenceEquals(frame, Presentation))
        { CancelOperatorEdit(); return; }
        var revision = _contextRevision;
        rotation.Update(PointerAngle(e, false));
        var result = rotation.Finish(rotation.Initial, scale, frame.Geometry, true);
        var previousCandidate = _candidate;
        _rotation = null; _rotationFrame = null; _pointer = null;
        _contextDepth++;
        try { e.Pointer.Capture(null); }
        finally { _contextDepth--; }
        if (revision != _contextRevision || !CanEdit) return;
        if (result is double candidate) StageOrEmit(candidate, KnobRequestOrigin.Pointer);
        else if (RequireSet && rotation.Initial != Value && IsAllowedTarget(rotation.Initial))
        {
            _candidate = rotation.Initial;
            RefreshOperatorPresentation();
        }
        else if (previousCandidate.HasValue) CancelOperatorEdit();
        else RefreshOperatorPresentation();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_pointer == e.Pointer) CancelOperatorEdit();
        base.OnPointerCaptureLost(e);
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        CancelOperatorEdit();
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

    private void OnOperatorWindowDeactivated(object? sender, EventArgs e) => CancelOperatorEdit();

    private void OnOperatorAncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == IsVisibleProperty && sender is Visual { IsVisible: false }) CancelOperatorEdit();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_operatorWindow is not null) _operatorWindow.Deactivated -= OnOperatorWindowDeactivated;
        _operatorWindow = null;
        foreach (var ancestor in _operatorAncestors) ancestor.PropertyChanged -= OnOperatorAncestorChanged;
        _operatorAncestors.Clear();
        CancelOperatorEdit();
        _blockedKey = null;
        base.OnDetachedFromVisualTree(e);
    }

    private double? Step(int direction, bool coarse)
    {
        if (AllowedRange is not { } range) return null;
        var current = _candidate ?? Value;
        if (current < range.Minimum) return direction > 0 ? range.Minimum : null;
        if (current > range.Maximum) return direction < 0 ? range.Maximum : null;
        var next = Presentation.Scale?.Step(current, direction, coarse ? LargeChange : SmallChange, coarse);
        return next is double v ? Math.Clamp(v, range.Minimum, range.Maximum) : null;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (e.Handled || !CanEdit || !IsEffectivelyVisible || !IsFocused || IsEditing || e.Delta.Y == 0 ||
            !double.IsFinite(e.Delta.Y) || e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Shift))
        { base.OnPointerWheelChanged(e); return; }
        e.Handled = true;
        if (Step(e.Delta.Y > 0 ? 1 : -1, e.KeyModifiers == KeyModifiers.Shift) is double value)
            StageOrEmit(value, KnobRequestOrigin.Wheel);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled) return;
        if (_blockedKey == e.Key) { e.Handled = true; return; }
        if (e.Key == Key.Escape && (_candidate.HasValue || IsEditing)) { e.Handled = true; CancelOperatorEdit(); return; }
        if (e.Key == Key.Enter && RequireSet && IsEffectivelyVisible && CanEdit && !IsEditing && e.KeyModifiers == KeyModifiers.None)
        { e.Handled = true; TryConfirm(); return; }
        if (e.Key is not (Key.Up or Key.Down or Key.Left or Key.Right or Key.PageUp or Key.PageDown or Key.Home or Key.End) ||
            !IsCommandEnabled) { base.OnKeyDown(e); return; }
        e.Handled = true;
        if (!CanEdit || !IsEffectivelyVisible || _pointer is not null || _key.HasValue && _key != e.Key ||
            e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Shift)) return;
        _key = e.Key;
        var direction = e.Key is Key.Up or Key.Right or Key.PageUp ? 1 : -1;
        var coarse = e.Key is Key.PageUp or Key.PageDown || e.KeyModifiers == KeyModifiers.Shift;
        var candidate = e.Key == Key.Home ? AllowedRange?.Minimum : e.Key == Key.End ? AllowedRange?.Maximum : Step(direction, coarse);
        _candidate = candidate == Value ? null : candidate;
        RefreshOperatorPresentation();
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (_blockedKey == e.Key) { _blockedKey = null; e.Handled = true; return; }
        if (_key != e.Key) { base.OnKeyUp(e); return; }
        e.Handled = true;
        _key = null;
        if (_candidate is double candidate && CanEdit && IsEffectivelyVisible) StageOrEmit(candidate, KnobRequestOrigin.Keyboard);
        else CancelOperatorEdit();
    }
}
