using System.Globalization;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Origin of a local operator commit; not acknowledgement by the plant.</summary>
public enum SliderCommitOrigin { Pointer, Keyboard, Automation, Explicit }

/// <summary>Effective local setpoint change made by an authorized operator action.</summary>
public sealed class SliderValueCommittedEventArgs(double previousValue, double value, SliderCommitOrigin origin) : EventArgs
{
    public double PreviousValue { get; } = previousValue;
    public double Value { get; } = value;
    public SliderCommitOrigin Origin { get; } = origin;
}

public sealed partial class IndustrialSlider
{
    public static readonly StyledProperty<bool> DeferOperatorCommitProperty =
        AvaloniaProperty.Register<IndustrialSlider, bool>(nameof(DeferOperatorCommit));
    public static readonly StyledProperty<double?> OperatorMinimumProperty =
        AvaloniaProperty.Register<IndustrialSlider, double?>(nameof(OperatorMinimum));
    public static readonly StyledProperty<double?> OperatorMaximumProperty =
        AvaloniaProperty.Register<IndustrialSlider, double?>(nameof(OperatorMaximum));
    public static readonly DirectProperty<IndustrialSlider, double> PreviewValueProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, double>(nameof(PreviewValue), c => c.PreviewValue);
    public static readonly DirectProperty<IndustrialSlider, bool> HasManagedInputProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, bool>(nameof(HasManagedInput), c => c.HasManagedInput);
    public static readonly DirectProperty<IndustrialSlider, bool> IsOperatorGestureActiveProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, bool>(nameof(IsOperatorGestureActive), c => c.IsOperatorGestureActive);
    public static readonly DirectProperty<IndustrialSlider, string> OperatorStatusTextProperty =
        AvaloniaProperty.RegisterDirect<IndustrialSlider, string>(nameof(OperatorStatusText), c => c.OperatorStatusText);

    private double _previewValue;
    private bool _managedInput, _operatorGestureActive, _operatorInputInitialized;
    private string _operatorStatusText = string.Empty;
    private SliderOperatorGesture? _gesture;
    private IPointer? _gesturePointer;
    private Key? _gestureKey, _blockedKey;
    private double _pointerOffset;
    private bool _committing;
    private double[]? _gestureTicks;
    private INotifyCollectionChanged? _gestureTickSource;

    private void BeginGesture()
    {
        _gesture = new(Value);
        if (!IsSnapToTickEnabled) return;
        _gestureTicks = Ticks?.ToArray() ?? Array.Empty<double>();
        _gestureTickSource = Ticks as INotifyCollectionChanged;
        if (_gestureTickSource is not null) _gestureTickSource.CollectionChanged += OnGestureTicksChanged;
    }

    private void OnGestureTicksChanged(object? sender, NotifyCollectionChangedEventArgs e) => CancelOperatorGesture();

    private bool GestureTicksUnchanged() => _gestureTicks is null ||
        _gestureTicks.SequenceEqual((IEnumerable<double>?)Ticks ?? Enumerable.Empty<double>());


    /// <summary>Stage native pointer/keyboard gestures until release. Limits also enable staged input.</summary>
    public bool DeferOperatorCommit { get => GetValue(DeferOperatorCommitProperty); set => SetValue(DeferOperatorCommitProperty, value); }
    public double? OperatorMinimum { get => GetValue(OperatorMinimumProperty); set => SetValue(OperatorMinimumProperty, value); }
    public double? OperatorMaximum { get => GetValue(OperatorMaximumProperty); set => SetValue(OperatorMaximumProperty, value); }
    public double PreviewValue => _previewValue;
    public bool HasManagedInput => _managedInput;
    public bool IsOperatorGestureActive => _operatorGestureActive;
    public string OperatorStatusText => _operatorStatusText;
    public event EventHandler<SliderValueCommittedEventArgs>? ValueCommitted;

    private SliderOperatorRange? OperatorRange => IndustrialSliderCommandModel.GetRange(Minimum, Maximum, OperatorMinimum, OperatorMaximum);
    private bool OperatorAuthorized => IsEffectivelyEnabled && !IsInterlocked && !IsReadOnly && OperatorRange is not null;

    private void InitializeOperatorInput()
    {
        AddHandler(PointerPressedEvent, OnOperatorPressed, RoutingStrategies.Tunnel);
        AddHandler(PointerMovedEvent, OnOperatorMoved, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnOperatorReleased, RoutingStrategies.Tunnel);
        _operatorInputInitialized = true;
        RefreshOperatorInput();
    }

    private void RefreshOperatorInput()
    {
        var managed = DeferOperatorCommit || OperatorMinimum.HasValue || OperatorMaximum.HasValue;
        SetAndRaise(HasManagedInputProperty, ref _managedInput, managed);
        if (managed) PseudoClasses.Add(":managed-input");
        else PseudoClasses.Remove(":managed-input");
        SetAndRaise(PreviewValueProperty, ref _previewValue, _gesture?.Preview ?? Value);
        SetAndRaise(IsOperatorGestureActiveProperty, ref _operatorGestureActive, _gesture is not null);
        var range = OperatorRange;
        var authorized = OperatorAuthorized;
        InterlockText = IsInterlocked ? "INTERLOCK — " + InterlockReason
            : IsReadOnly ? "READ ONLY"
            : !IsEffectivelyEnabled ? "DISABLED"
            : authorized ? "COMMAND AVAILABLE"
            : managed ? "COMMAND BLOCKED" : "INVALID SCALE";
        string F(double v) => v.ToString("F" + DecimalPlaces, CultureInfo.InvariantCulture);
        var status = !managed ? string.Empty : range is null ? "INVALID OPERATOR LIMITS" :
            authorized && _gesture is not null ? $"PENDING {F(_gesture.Preview)} · RELEASE TO COMMIT" :
            !range.Value.Contains(Value) ? $"OUTSIDE OPERATOR LIMITS · {F(range.Value.Minimum)} – {F(range.Value.Maximum)}" :
            $"OPERATOR LIMITS {F(range.Value.Minimum)} – {F(range.Value.Maximum)}" +
                (authorized ? " · RELEASE TO COMMIT" : string.Empty);
        SetAndRaise(OperatorStatusTextProperty, ref _operatorStatusText, status);
        RefreshAutomationMetadata();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_operatorInputInitialized) return;
        var p = change.Property;
        if (p == ValueProperty || p == MinimumProperty || p == MaximumProperty ||
            p == OperatorMinimumProperty || p == OperatorMaximumProperty || p == DeferOperatorCommitProperty ||
            p == IsInterlockedProperty || p == IsReadOnlyProperty || p == IsEffectivelyEnabledProperty ||
            p == OrientationProperty || p == IsDirectionReversedProperty || p == TickFrequencyProperty ||
            p == TicksProperty || p == IsSnapToTickEnabledProperty || p == SmallChangeProperty || p == LargeChangeProperty)
        {
            CancelOperatorGesture();
            RefreshOperatorInput();
        }
        else if (p == DecimalPlacesProperty || p == InterlockReasonProperty) RefreshOperatorInput();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        CancelOperatorGesture();
        base.OnApplyTemplate(e);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelOperatorGesture();
        _blockedKey = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>Cancel a pending gesture without changing Value or raising ValueCommitted.</summary>
    public void CancelOperatorGesture()
    {
        if (_gesture is null) return;
        _gesture.Cancel();
        ClearGesture(blockKey: true);
    }

    private void ClearGesture(bool blockKey)
    {
        var pointer = _gesturePointer;
        if (blockKey && _gestureKey is { } key) _blockedKey = key;
        if (_gestureTickSource is not null) _gestureTickSource.CollectionChanged -= OnGestureTicksChanged;
        _gestureTickSource = null;
        _gestureTicks = null;
        _gesture = null;
        _gesturePointer = null;
        _gestureKey = null;
        if (pointer is not null && pointer.Captured == this) pointer.Capture(null);
        RefreshOperatorInput();
    }

    private void UpdateGesture(double requested)
    {
        if (_gesture is not { } gesture || !OperatorAuthorized || OperatorRange is not { } range) return;
        if (!GestureTicksUnchanged()) { CancelOperatorGesture(); return; }
        var snapped = IndustrialSliderCommandModel.Snap(requested, Minimum, Maximum, IsSnapToTickEnabled, TickFrequency, Ticks);
        gesture.Update(IndustrialSliderCommandModel.Constrain(gesture.Preview, snapped, range));
        RefreshOperatorInput();
    }

    private void FinishGesture(SliderCommitOrigin origin)
    {
        if (_gesture is not { } gesture) return;
        var ticks = _gestureTicks;
        var candidate = gesture.Finish(Value, OperatorRange, OperatorAuthorized && GestureTicksUnchanged());
        var initial = gesture.Initial;
        ClearGesture(blockKey: false);
        if (candidate.HasValue && Value == initial &&
            (ticks is null || IsSnapToTickEnabled && ticks.SequenceEqual((IEnumerable<double>?)Ticks ?? Enumerable.Empty<double>())))
            Commit(candidate.Value, origin);
    }

    /// <summary>Commit an exact local operator request. Rejects invalid/out-of-range values and no-op requests.</summary>
    public bool TryCommitOperatorValue(double requested)
    {
        CancelOperatorGesture();
        return Commit(requested, SliderCommitOrigin.Explicit);
    }

    private bool Commit(double requested, SliderCommitOrigin origin)
    {
        if (_committing || !OperatorAuthorized || OperatorRange is not { } range || !range.Contains(requested) || requested == Value) return false;
        var previous = Value;
        _committing = true;
        try
        {
            SetCurrentValue(ValueProperty, requested);
            // A synchronous binding callback may supersede this request or revoke authorization.
            if (Value != requested || !OperatorAuthorized || OperatorRange is not { } actual || !actual.Contains(Value)) return false;
            ValueCommitted?.Invoke(this, new SliderValueCommittedEventArgs(previous, Value, origin));
            return true;
        }
        finally { _committing = false; }
    }

    private bool OnTrack(PointerEventArgs e)
    {
        if (Track is not { } track || e.Source is not Visual source) return false;
        return source == track || source.GetVisualAncestors().Contains(track);
    }

    private bool TryPointerValue(PointerEventArgs e, out double requested)
    {
        requested = 0;
        if (Track is not { } track || track.Thumb is not { } thumb) return false;
        var vertical = Orientation == global::Avalonia.Layout.Orientation.Vertical;
        var point = e.GetPosition(track);
        var value = IndustrialSliderCommandModel.FromAxis((vertical ? point.Y : point.X) - _pointerOffset,
            vertical ? track.Bounds.Height : track.Bounds.Width,
            vertical ? thumb.Bounds.Height : thumb.Bounds.Width, Minimum, Maximum, vertical, IsDirectionReversed);
        if (!value.HasValue) return false;
        requested = value.Value;
        return true;
    }

    private void OnOperatorPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!HasManagedInput || !OnTrack(e)) return;
        e.Handled = true;
        if (!e.Properties.IsLeftButtonPressed || !e.Pointer.IsPrimary || !OperatorAuthorized || _gesture is not null ||
            Track is not { } track || track.Thumb is not { } thumb) return;
        Focus(NavigationMethod.Pointer);
        if (!OperatorAuthorized) return;
        var point = e.GetPosition(thumb);
        var vertical = Orientation == global::Avalonia.Layout.Orientation.Vertical;
        // Preserve the grab offset when pressing the thumb; clicks on the track jump to the requested point.
        var onThumb = e.Source is Visual source && (source == thumb || source.GetVisualAncestors().Contains(thumb));
        _pointerOffset = onThumb ? (vertical ? point.Y - thumb.Bounds.Height / 2 : point.X - thumb.Bounds.Width / 2) : 0;
        if (!TryPointerValue(e, out var requested)) return;
        BeginGesture();
        _gesturePointer = e.Pointer;
        e.PreventGestureRecognition();
        e.Pointer.Capture(this);
        if (e.Pointer.Captured != this) { CancelOperatorGesture(); return; }
        if (!onThumb) UpdateGesture(requested);
        else RefreshOperatorInput();
    }

    private void OnOperatorMoved(object? sender, PointerEventArgs e)
    {
        if (_gesturePointer != e.Pointer)
        {
            if (HasManagedInput && IsDragging) e.Handled = true;
            return;
        }
        e.Handled = true;
        if (!OperatorAuthorized || e.Pointer.Captured != this || !e.Properties.IsLeftButtonPressed ||
            e.Properties.IsRightButtonPressed || e.Properties.IsMiddleButtonPressed) { CancelOperatorGesture(); return; }
        if (TryPointerValue(e, out var requested)) UpdateGesture(requested);
    }

    private void OnOperatorReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_gesturePointer != e.Pointer) return;
        e.Handled = true;
        if (e.Pointer.Captured != this || (e.Pointer.Type == PointerType.Mouse && e.InitialPressMouseButton != MouseButton.Left)) { CancelOperatorGesture(); return; }
        FinishGesture(SliderCommitOrigin.Pointer);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_gesturePointer == e.Pointer) CancelOperatorGesture();
        base.OnPointerCaptureLost(e);
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        CancelOperatorGesture();
        _blockedKey = null;
        base.OnLostFocus(e);
    }

    private static bool IsCommandKey(Key key) => key is Key.Up or Key.Down or Key.Left or Key.Right or Key.PageUp or Key.PageDown or Key.Home or Key.End;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_blockedKey == e.Key) { e.Handled = true; return; }
        if (!HasManagedInput) { base.OnKeyDown(e); return; }
        if (e.Handled) return;
        if (e.Key == Key.Escape && _gesture is not null) { CancelOperatorGesture(); e.Handled = true; return; }
        if (!IsCommandKey(e.Key)) { base.OnKeyDown(e); return; }
        e.Handled = true;
        if (e.KeyModifiers != KeyModifiers.None || !OperatorAuthorized || _gesturePointer is not null || _blockedKey == e.Key) return;
        if (_gestureKey.HasValue && _gestureKey != e.Key) return;
        if (_gesture is null) BeginGesture();
        _gestureKey = e.Key;
        var direction = IsDirectionReversed ? -1 : 1;
        var current = _gesture!.Preview;
        var requested = e.Key switch
        {
            Key.Home => Minimum,
            Key.End => Maximum,
            Key.Up or Key.Right => current + direction * SmallChange,
            Key.Down or Key.Left => current - direction * SmallChange,
            Key.PageUp => current + direction * LargeChange,
            _ => current - direction * LargeChange
        };
        if (requested != current)
        {
            if (e.Key is not (Key.Home or Key.End))
                requested = IndustrialSliderCommandModel.Step(current, requested, Minimum, Maximum, IsSnapToTickEnabled, TickFrequency, Ticks);
            UpdateGesture(requested);
        }
        else RefreshOperatorInput();
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (_blockedKey == e.Key) { _blockedKey = null; e.Handled = true; return; }
        if (_gestureKey == e.Key) { e.Handled = true; FinishGesture(SliderCommitOrigin.Keyboard); return; }
        base.OnKeyUp(e);
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new IndustrialSliderAutomationPeer(this);

    private sealed class IndustrialSliderAutomationPeer : SliderAutomationPeer, IRangeValueProvider
    {
        public IndustrialSliderAutomationPeer(IndustrialSlider owner) : base(owner) { }
        private IndustrialSlider SliderOwner => (IndustrialSlider)Owner;
        public override bool IsReadOnly => !SliderOwner.OperatorAuthorized;
        void IRangeValueProvider.SetValue(double value)
        {
            if (IsReadOnly) throw new InvalidOperationException("Operator input is not permitted.");
            var owner = SliderOwner;
            if (!owner.HasManagedInput) { owner.SetCurrentValue(ValueProperty, value); return; }
            if (owner.OperatorRange is not { } range || !range.Contains(value)) throw new ArgumentOutOfRangeException(nameof(value));
            owner.CancelOperatorGesture();
            owner.Commit(value, SliderCommitOrigin.Automation);
        }
    }
}
