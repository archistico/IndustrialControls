using System;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Annunciatore legacy compatto con memoria latched, riconoscimento e reset.
/// </summary>
public sealed class AlarmAnnunciator : TemplatedControl
{
    public static readonly DirectProperty<AlarmAnnunciator, AlarmSnapshot?> HostSnapshotProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, AlarmSnapshot?>(
            nameof(HostSnapshot), c => c.HostSnapshot, (c, value) => c.HostSnapshot = value);

    private AlarmSnapshot? _hostSnapshot;
    private bool _projectingSnapshot;
    private bool _localMemory;

    public event Action<AlarmActionRequest>? ActionRequested;

    /// <summary>Set to null to restore the autonomous control. Stale updates are ignored.</summary>
    public AlarmSnapshot? HostSnapshot
    {
        get => _hostSnapshot;
        set => TryApplySnapshot(value);
    }

    public bool TryApplySnapshot(AlarmSnapshot? snapshot)
    {
        Dispatcher.VerifyAccess();
        var old = _hostSnapshot;
        if (_projectingSnapshot || !AlarmHost.Accepts(old, snapshot)) return false;
        if (old is null) _localMemory = HasLatchedAlarm;
        _projectingSnapshot = true;
        try
        {
            _hostSnapshot = snapshot;
            // Project the snapshot without replacing independent local values or bindings.
            CoerceValue(TextProperty);
            CoerceValue(PriorityProperty);
            CoerceValue(IsActiveProperty);
            CoerceValue(IsAcknowledgedProperty);
            HasLatchedAlarm = snapshot?.HasLatchedAlarm ?? _localMemory;
        }
        finally { _projectingSnapshot = false; }

        if (snapshot is null && _previousIsActive != IsActive)
            OnConditionChanged();
        else if (snapshot is null)
            OnAcknowledgementOrLatchingChanged();
        else
            RefreshOperationalState();
        RaisePropertyChanged(HostSnapshotProperty, old, snapshot);
        return true;
    }

    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<AlarmAnnunciator, string>(
            nameof(Text),
            string.Empty,
            coerce: (owner, value) => ((AlarmAnnunciator)owner).HostSnapshot?.Message ?? value);

    public static readonly StyledProperty<AlarmPriority> PriorityProperty =
        AvaloniaProperty.Register<AlarmAnnunciator, AlarmPriority>(
            nameof(Priority),
            AlarmPriority.Warning,
            coerce: (owner, value) => ((AlarmAnnunciator)owner).HostSnapshot?.Priority ?? value);

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<AlarmAnnunciator, bool>(
            nameof(IsActive),
            coerce: (owner, value) => ((AlarmAnnunciator)owner).HostSnapshot?.IsActive ?? value);

    public static readonly StyledProperty<bool> IsAcknowledgedProperty =
        AvaloniaProperty.Register<AlarmAnnunciator, bool>(
            nameof(IsAcknowledged),
            coerce: (owner, value) => ((AlarmAnnunciator)owner).HostSnapshot?.IsAcknowledged ?? value);

    public static readonly StyledProperty<bool> IsLatchedProperty =
        AvaloniaProperty.Register<AlarmAnnunciator, bool>(
            nameof(IsLatched),
            true);

    public static readonly DirectProperty<AlarmAnnunciator, bool> HasLatchedAlarmProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, bool>(
            nameof(HasLatchedAlarm),
            control => control.HasLatchedAlarm);

    public static readonly DirectProperty<AlarmAnnunciator, bool> ShouldFlashProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, bool>(
            nameof(ShouldFlash),
            control => control.ShouldFlash);

    public static readonly DirectProperty<AlarmAnnunciator, AlarmIndicatorVisualState> VisualStateProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, AlarmIndicatorVisualState>(
            nameof(VisualState),
            control => control.VisualState);

    public static readonly DirectProperty<AlarmAnnunciator, Color> PriorityColorProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, Color>(
            nameof(PriorityColor),
            control => control.PriorityColor);

    public static readonly DirectProperty<AlarmAnnunciator, IBrush> PriorityBrushProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, IBrush>(
            nameof(PriorityBrush),
            control => control.PriorityBrush);

    public static readonly DirectProperty<AlarmAnnunciator, double> LampOpacityProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, double>(
            nameof(LampOpacity),
            control => control.LampOpacity);

    public static readonly DirectProperty<AlarmAnnunciator, string> StateTextProperty =
        AvaloniaProperty.RegisterDirect<AlarmAnnunciator, string>(
            nameof(StateText),
            control => control.StateText);

    private readonly SharedControlTimer _blinkTimer;

    private bool _hasLatchedAlarm;
    private bool _shouldFlash;
    private bool _previousIsActive;
    private bool _blinkPhase = true;
    private AlarmIndicatorVisualState _visualState =
        AlarmIndicatorVisualState.Clear;
    private Color _priorityColor = AlarmPalette.For(AlarmPriority.Warning).Color;
    private IBrush _priorityBrush = AlarmPalette.For(AlarmPriority.Warning);
    private double _lampOpacity = 0.16;
    private string _stateText = "CLEAR";

    static AlarmAnnunciator()
    {
        TextProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.RefreshAutomationMetadata());

        PriorityProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.RefreshPriority());

        IsActiveProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.OnConditionChanged());

        IsAcknowledgedProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.OnAcknowledgementOrLatchingChanged());

        IsLatchedProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.OnAcknowledgementOrLatchingChanged());

        IsEnabledProperty.Changed.AddClassHandler<AlarmAnnunciator>(
            (control, _) => control.RefreshOperationalState());
    }

    public AlarmAnnunciator()
    {
        _blinkTimer = new SharedControlTimer(Dispatcher, phaseAligned: true)
        {
            Interval = TimeSpan.FromMilliseconds(450)
        };

        _blinkTimer.Tick += OnBlinkTimerTick;
        AttachedToVisualTree += (_, _) => { UpdateBlinkSchedule(ShouldFlash); RefreshLampOpacity(); };
        DetachedFromVisualTree += (_, _) => _blinkTimer.Stop();
        _previousIsActive = IsActive;

        RefreshPriority();
        RefreshOperationalState();
    }

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public AlarmPriority Priority
    {
        get => GetValue(PriorityProperty);
        set => SetValue(PriorityProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public bool IsAcknowledged
    {
        get => GetValue(IsAcknowledgedProperty);
        set => SetValue(IsAcknowledgedProperty, value);
    }

    public bool IsLatched
    {
        get => GetValue(IsLatchedProperty);
        set => SetValue(IsLatchedProperty, value);
    }

    public bool HasLatchedAlarm
    {
        get => _hasLatchedAlarm;
        private set => SetAndRaise(
            HasLatchedAlarmProperty,
            ref _hasLatchedAlarm,
            value);
    }

    public bool ShouldFlash
    {
        get => _shouldFlash;
        private set => SetAndRaise(
            ShouldFlashProperty,
            ref _shouldFlash,
            value);
    }

    public AlarmIndicatorVisualState VisualState
    {
        get => _visualState;
        private set => SetAndRaise(
            VisualStateProperty,
            ref _visualState,
            value);
    }

    /// <summary>
    /// Dispatcher-independent logical priority color.
    /// </summary>
    public Color PriorityColor
    {
        get => _priorityColor;
        private set => SetAndRaise(
            PriorityColorProperty,
            ref _priorityColor,
            value);
    }

    public IBrush PriorityBrush
    {
        get => _priorityBrush;
        private set => SetAndRaise(
            PriorityBrushProperty,
            ref _priorityBrush,
            value);
    }

    public double LampOpacity
    {
        get => _lampOpacity;
        private set => SetAndRaise(
            LampOpacityProperty,
            ref _lampOpacity,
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

    /// <summary>Host/simulation operation: activates or rearms the alarm.</summary>
    public void Activate()
    {
        if (HostSnapshot is not null) return;
        HasLatchedAlarm = true;
        IsAcknowledged = false;

        if (!IsActive)
        {
            IsActive = true;
        }
        else
        {
            RefreshOperationalState();
        }
    }

    public void Acknowledge() => TryAcknowledge();

    public bool TryAcknowledge()
    {
        if (HostSnapshot is { } snapshot)
            return IsEffectivelyEnabled && AlarmHost.Request(snapshot, AlarmAction.Acknowledge, ActionRequested);

        if (!AlarmStateMachine.CanAcknowledge(IsActive, HasLatchedAlarm, IsAcknowledged))
        {
            return false;
        }

        SetCurrentValue(IsAcknowledgedProperty, true);
        return true;
    }

    /// <summary>Host/simulation operation: reports the process condition returned; not operator reset.</summary>
    public void Clear()
    {
        if (HostSnapshot is null) IsActive = false;
    }

    public void Reset() => TryReset();

    public bool TryReset()
    {
        if (HostSnapshot is { } snapshot)
            return IsEffectivelyEnabled && AlarmHost.Request(snapshot, AlarmAction.Reset, ActionRequested);

        if (!AlarmStateMachine.CanReset(IsActive, HasLatchedAlarm, IsAcknowledged))
        {
            return false;
        }

        HasLatchedAlarm = false;
        IsAcknowledged = false;
        RefreshOperationalState();
        return true;
    }

    private void OnConditionChanged()
    {
        if (_projectingSnapshot || HostSnapshot is not null) return;
        var isActive = IsActive;

        var transition = AlarmStateMachine.ConditionChanged(_previousIsActive, isActive, IsLatched);
        if (transition == AlarmStateMachine.MemoryTransition.Latch)
        {
            HasLatchedAlarm = true;

            if (IsAcknowledged)
            {
                IsAcknowledged = false;
            }
        }
        else if (transition == AlarmStateMachine.MemoryTransition.Release)
        {
            HasLatchedAlarm = false;

            if (IsAcknowledged)
            {
                IsAcknowledged = false;
            }
        }

        _previousIsActive = isActive;
        RefreshOperationalState();
    }

    private void RefreshPriority()
    {
        var brush = AlarmPalette.For(Priority);
        PriorityColor = brush.Color;
        PriorityBrush = brush;

        RefreshAutomationMetadata();
    }

    private void OnAcknowledgementOrLatchingChanged()
    {
        if (_projectingSnapshot || HostSnapshot is not null) return;
        // A returned alarm remains pending until ACK, even if latching is turned off.
        if (AlarmStateMachine.ShouldReleaseReturned(IsLatched, IsActive, HasLatchedAlarm, IsAcknowledged))
        {
            HasLatchedAlarm = false;
            SetCurrentValue(IsAcknowledgedProperty, false);
            return;
        }

        RefreshOperationalState();
    }

    private void RefreshOperationalState()
    {
        VisualState = AlarmStateMachine.VisualState(IsEnabled, IsActive, HasLatchedAlarm, IsAcknowledged);
        StateText = AlarmStateMachine.StateText(VisualState);
        UpdateBlinkSchedule(AlarmStateMachine.ShouldFlash(VisualState));

        RefreshLampOpacity();
        RefreshAutomationMetadata();
    }

    private void UpdateBlinkSchedule(bool shouldFlash)
    {
        if (ShouldFlash != shouldFlash)
        {
            ShouldFlash = shouldFlash;
            _blinkPhase = true;
        }

        var wasRunning = _blinkTimer.IsEnabled;
        _blinkTimer.IsEnabled = ShouldFlash && this.IsAttachedToVisualTree();
        if (!wasRunning && _blinkTimer.IsEnabled) _blinkPhase = _blinkTimer.PhaseOn;
    }

    private void OnBlinkTimerTick(
        object? sender,
        EventArgs e)
    {
        ApplyBlinkPhase(_blinkTimer.PhaseOn);
    }

    internal void ApplyBlinkPhase(bool phaseOn)
    {
        _blinkPhase = phaseOn;
        RefreshLampOpacity();
    }

    private void RefreshLampOpacity()
    {
        LampOpacity = VisualState switch
        {
            AlarmIndicatorVisualState.Clear =>
                0.16,
            AlarmIndicatorVisualState.Disabled =>
                0.08,
            AlarmIndicatorVisualState.AcknowledgedActive =>
                0.88,
            AlarmIndicatorVisualState.ReadyToReset =>
                0.34,
            _ when ShouldFlash && !_blinkPhase =>
                0.20,
            _ =>
                1.0
        };
    }

    private void RefreshAutomationMetadata()
    {
        IndustrialAutomationMetadata.Apply(
            this,
            Text,
            string.Concat(
                StateText,
                "; priority ",
                Priority,
                VisualState == AlarmIndicatorVisualState.ReturnedUnacknowledged
                    ? "; " + ReadoutStrings.AlarmDescription(VisualState) : ""),
            "LegacyAlarmAnnunciator");
    }
}
