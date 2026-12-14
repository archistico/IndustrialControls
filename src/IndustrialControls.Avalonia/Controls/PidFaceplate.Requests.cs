using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

public enum PidCommandKind { Mode, Setpoint, Output }
public enum PidCommandOutcome { Idle, Pending, Accepted, Rejected, NotDispatched, NotConfirmed }

/// <summary>Correlated host request. Observation and configuration are the exact inputs used for assessment.</summary>
public sealed class PidCommandRequest : EventArgs
{
    internal PidCommandRequest(PidCommandKind kind, PidOperatingMode? mode, double? value,
        PidSnapshot observation, PidFaceplateConfiguration configuration)
    {
        Id = Guid.NewGuid(); Kind = kind; TargetMode = mode; TargetValue = value;
        Observation = observation; Configuration = configuration;
    }
    public Guid Id { get; }
    public PidCommandKind Kind { get; }
    public PidOperatingMode? TargetMode { get; }
    public double? TargetValue { get; }
    public PidSnapshot Observation { get; }
    public PidFaceplateConfiguration Configuration { get; }
}

/// <summary>Acceptance is an explicit host acknowledgement, not evidence that feedback has changed.</summary>
public sealed record PidCommandProgress(PidCommandRequest? Request, PidCommandOutcome Outcome)
{
    public static PidCommandProgress Idle { get; } = new(null, PidCommandOutcome.Idle);
}

public sealed partial class PidFaceplate
{
    public static readonly StyledProperty<bool> IsCommandEnabledProperty = AvaloniaProperty.Register<PidFaceplate, bool>(nameof(IsCommandEnabled));
    public static readonly StyledProperty<TimeSpan> PendingTimeoutProperty = AvaloniaProperty.Register<PidFaceplate, TimeSpan>(nameof(PendingTimeout), TimeSpan.Zero, validate: v => v >= TimeSpan.Zero);
    public static readonly DirectProperty<PidFaceplate, PidCommandProgress> CommandProgressProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, PidCommandProgress>(nameof(CommandProgress), c => c.CommandProgress);
    public static readonly DirectProperty<PidFaceplate, string> RequestTextProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(RequestText), c => c.RequestText);
    public static readonly DirectProperty<PidFaceplate, bool> ShowRequestStatusProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(ShowRequestStatus), c => c.ShowRequestStatus);
    public static readonly DirectProperty<PidFaceplate, string> RequestDetailProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(RequestDetail), c => c.RequestDetail);
    public static readonly DirectProperty<PidFaceplate, string> AttemptTextProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, string>(nameof(AttemptText), c => c.AttemptText);
    public static readonly DirectProperty<PidFaceplate, LedDisplayColor> RequestColorProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, LedDisplayColor>(nameof(RequestColor), c => c.RequestColor);
    public static readonly DirectProperty<PidFaceplate, bool> CanRequestManualProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CanRequestManual), c => c.CanRequestManual);
    public static readonly DirectProperty<PidFaceplate, bool> CanRequestAutomaticProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CanRequestAutomatic), c => c.CanRequestAutomatic);
    public static readonly DirectProperty<PidFaceplate, bool> CanRequestCascadeProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CanRequestCascade), c => c.CanRequestCascade);
    public static readonly DirectProperty<PidFaceplate, bool> CanRequestSetpointProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CanRequestSetpoint), c => c.CanRequestSetpoint);
    public static readonly DirectProperty<PidFaceplate, bool> CanRequestOutputProperty = AvaloniaProperty.RegisterDirect<PidFaceplate, bool>(nameof(CanRequestOutput), c => c.CanRequestOutput);

    private PidCommandProgress _commandProgress = PidCommandProgress.Idle;
    private string _requestText = "NO REQUEST", _attemptText = "", _requestDetail = "";
    private LedDisplayColor _requestColor = LedDisplayColor.Green;
    private bool _canRequestManual, _canRequestAutomatic, _canRequestCascade, _canRequestSetpoint, _canRequestOutput;
    private bool _dispatching, _emitted, _resolving, _showRequestStatus;
    private readonly TimeProvider _requestClock;
    private SharedControlTimer? _pendingTimer;
    private bool _requestAttached;
    private long _emittedAt;
    private TimeSpan _activeTimeout;
    private EventHandler<PidCommandRequest>? _commandRequested;
    private Button? _manual, _automatic, _cascade, _setpoint, _output;
    private TextBox? _setpointEntry, _outputEntry;

    public bool IsCommandEnabled { get => GetValue(IsCommandEnabledProperty); set => SetValue(IsCommandEnabledProperty, value); }
    /// <summary>Optional local acknowledgement deadline, captured at emission. Zero disables it.</summary>
    public TimeSpan PendingTimeout { get => GetValue(PendingTimeoutProperty); set => SetValue(PendingTimeoutProperty, value); }
    public PidCommandProgress CommandProgress => _commandProgress;
    public string RequestText => _requestText;
    public bool ShowRequestStatus => _showRequestStatus;
    public string RequestDetail => _requestDetail;
    public string AttemptText => _attemptText;
    public LedDisplayColor RequestColor => _requestColor;
    public bool CanRequestManual => _canRequestManual;
    public bool CanRequestAutomatic => _canRequestAutomatic;
    public bool CanRequestCascade => _canRequestCascade;
    public bool CanRequestSetpoint => _canRequestSetpoint;
    public bool CanRequestOutput => _canRequestOutput;

    /// <summary>Attach one host request handler. A grant is not a substitute for host-side validation.</summary>
    public event EventHandler<PidCommandRequest>? CommandRequested
    {
        add { _commandRequested += value; Refresh(); }
        remove { _commandRequested -= value; Refresh(); }
    }

    private bool IsReady => IsCommandEnabled && IsEffectivelyEnabled && _commandRequested is not null;
    private bool CanStart => IsReady && !_dispatching && !_resolving && !_refreshing && CommandProgress.Outcome != PidCommandOutcome.Pending;

    public bool TryRequestMode(PidOperatingMode mode) => Dispatch(PidCommandKind.Mode, mode, null);
    public bool TryRequestSetpoint(double target) => Dispatch(PidCommandKind.Setpoint, null, target);
    public bool TryRequestOutput(double target) => Dispatch(PidCommandKind.Output, null, target);

    private static PidRequestStatus Assess(PidCommandRequest request, PidSnapshot data, PidFaceplateConfiguration configuration) => request.Kind switch
    {
        PidCommandKind.Mode => PidFaceplateModel.AssessMode(data, request.TargetMode!.Value),
        PidCommandKind.Setpoint => PidFaceplateModel.AssessSetpoint(data, configuration, request.TargetValue!.Value),
        PidCommandKind.Output => PidFaceplateModel.AssessOutput(data, configuration, request.TargetValue!.Value),
        _ => PidRequestStatus.InvalidTarget
    };

    private bool Dispatch(PidCommandKind kind, PidOperatingMode? mode, double? target)
    {
        if (!_dispatching && !_resolving && !_refreshing) CheckPendingTimeout();
        if (!CanStart) return false;
        var handler = _commandRequested!;
        var request = new PidCommandRequest(kind, mode, target, Data, Configuration);
        _dispatching = true;
        _emitted = false;
        try
        {
            var status = Assess(request, Data, Configuration);
            if (status != PidRequestStatus.Allowed) { SetAttempt(status.ToString()); return false; }
            SetAttempt("");
            Publish(new(request, PidCommandOutcome.Pending));
            // Notification subscribers may change feedback, authorization, configuration or event subscription.
            if (!IsReady || _commandRequested != handler || !ReferenceEquals(Data, request.Observation) ||
                !ReferenceEquals(Configuration, request.Configuration) || Assess(request, Data, Configuration) != PidRequestStatus.Allowed)
            {
                Publish(new(request, PidCommandOutcome.NotDispatched));
                return false;
            }
            _emittedAt = _requestClock.GetTimestamp();
            _activeTimeout = PendingTimeout;
            _emitted = true;
            SyncPendingTimer();
            handler(this, request);
            return true;
        }
        finally
        {
            // If notification failed before dispatch, do not leave a phantom pending request.
            try
            {
                if (!_emitted && CommandProgress.Outcome == PidCommandOutcome.Pending)
                    Publish(new(request, PidCommandOutcome.NotDispatched));
            }
            finally { _dispatching = false; Refresh(); }
        }
    }

    /// <summary>Resolve only the dispatched pending ID before its optional deadline; does not write Data. Call on the UI thread.</summary>
    public bool ResolveRequest(Guid id, bool accepted)
    {
        if (!IsPendingId(id) || CheckPendingTimeout()) return false;
        return FinishPendingRequest(id, accepted ? PidCommandOutcome.Accepted : PidCommandOutcome.Rejected);
    }

    /// <summary>Stop waiting locally for the dispatched pending ID. Does not cancel transport or imply PLC rejection. Call on the UI thread.</summary>
    public bool CancelPendingRequest(Guid id) => FinishPendingRequest(id, PidCommandOutcome.NotConfirmed);

    private bool IsPendingId(Guid id) => _emitted && CommandProgress.Outcome == PidCommandOutcome.Pending &&
        CommandProgress.Request?.Id == id;

    private bool FinishPendingRequest(Guid id, PidCommandOutcome outcome)
    {
        if (!IsPendingId(id)) return false;
        var request = CommandProgress.Request!;
        _resolving = true;
        _emitted = false;
        _activeTimeout = TimeSpan.Zero;
        SyncPendingTimer();
        try { Publish(new(request, outcome)); return true; }
        finally { _resolving = false; Refresh(); }
    }

    // Monotonic elapsed time, not wall-clock time or a count of dispatcher ticks.
    internal bool CheckPendingTimeout()
    {
        if (!_emitted || _activeTimeout == TimeSpan.Zero ||
            CommandProgress is not { Outcome: PidCommandOutcome.Pending, Request: { } request } ||
            _requestClock.GetElapsedTime(_emittedAt) < _activeTimeout) return false;
        return FinishPendingRequest(request.Id, PidCommandOutcome.NotConfirmed);
    }

    private void SyncPendingTimer()
    {
        if (!_requestAttached || !_emitted || _activeTimeout == TimeSpan.Zero)
        {
            _pendingTimer?.Stop();
            return;
        }
        if (_pendingTimer is null)
        {
            _pendingTimer = new SharedControlTimer(Dispatcher);
            _pendingTimer.Tick += (_, _) => CheckPendingTimeout();
        }
        _pendingTimer.Interval = TimeSpan.FromMilliseconds(Math.Clamp(_activeTimeout.TotalMilliseconds, 1, 1000));
        _pendingTimer.Start();
    }

    internal bool IsPendingTimerRunning => _pendingTimer?.IsEnabled == true;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _requestAttached = true;
        CheckPendingTimeout();
        SyncPendingTimer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _requestAttached = false;
        SyncPendingTimer();
        base.OnDetachedFromVisualTree(e);
    }

    private void Publish(PidCommandProgress progress)
    {
        SetAndRaise(CommandProgressProperty, ref _commandProgress, progress);
        Refresh();
    }

    private void SetAttempt(string text)
    {
        SetAndRaise(AttemptTextProperty, ref _attemptText, text);
        Refresh();
    }

    private void RefreshRequests()
    {
        var ready = IsReady && !_dispatching && !_resolving && CommandProgress.Outcome != PidCommandOutcome.Pending;
        var data = Data;
        var config = Configuration;
        bool ModeAllowed(PidOperatingMode mode) => ready && PidFaceplateModel.AssessMode(data, mode) == PidRequestStatus.Allowed;
        bool NumericAllowed(bool sp)
        {
            if (!ready || PidFaceplateModel.GetOperatorRange(sp ? config.ProcessScale : config.OutputScale,
                sp ? config.SetpointLimits : config.OutputLimits) is not { } range) return false;
            var value = sp ? data.Setpoint.Value : data.Output.Value;
            var candidate = value == range.Minimum ? range.Maximum : range.Minimum;
            return (sp ? PidFaceplateModel.AssessSetpoint(data, config, candidate) : PidFaceplateModel.AssessOutput(data, config, candidate)) == PidRequestStatus.Allowed;
        }
        SetAndRaise(CanRequestManualProperty, ref _canRequestManual, ModeAllowed(PidOperatingMode.Manual));
        SetAndRaise(CanRequestAutomaticProperty, ref _canRequestAutomatic, ModeAllowed(PidOperatingMode.Automatic));
        SetAndRaise(CanRequestCascadeProperty, ref _canRequestCascade, ModeAllowed(PidOperatingMode.Cascade));
        SetAndRaise(CanRequestSetpointProperty, ref _canRequestSetpoint, NumericAllowed(true));
        SetAndRaise(CanRequestOutputProperty, ref _canRequestOutput, NumericAllowed(false));
        var progress = CommandProgress;
        SetAndRaise(ShowRequestStatusProperty, ref _showRequestStatus, IsCommandEnabled || progress.Outcome != PidCommandOutcome.Idle);
        var status = progress.Outcome switch
        {
            PidCommandOutcome.Pending => "PENDING", PidCommandOutcome.Accepted => "ACK ACCEPTED",
            PidCommandOutcome.Rejected => "ACK REJECTED", PidCommandOutcome.NotDispatched => "NOT SENT",
            PidCommandOutcome.NotConfirmed => "NOT CONFIRMED", _ => "NO REQUEST"
        };
        SetAndRaise(RequestTextProperty, ref _requestText, status);
        var detail = progress.Request is { } req ? req.Kind switch
        {
            PidCommandKind.Mode => $"MODE REQUEST: {req.TargetMode}",
            PidCommandKind.Setpoint => $"SP REQUEST: {req.TargetValue?.ToString("G", CultureInfo.InvariantCulture)} {req.Configuration.ProcessUnit}",
            _ => $"OUT REQUEST: {req.TargetValue?.ToString("G", CultureInfo.InvariantCulture)} {req.Configuration.OutputUnit}"
        } : "";
        SetAndRaise(RequestDetailProperty, ref _requestDetail, detail);
        SetAndRaise(RequestColorProperty, ref _requestColor, progress.Outcome switch
        {
            PidCommandOutcome.Pending or PidCommandOutcome.NotConfirmed => LedDisplayColor.Amber,
            PidCommandOutcome.Rejected or PidCommandOutcome.NotDispatched => LedDisplayColor.Red,
            _ => LedDisplayColor.Green
        });
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_manual is not null) _manual.Click -= ManualClicked;
        if (_automatic is not null) _automatic.Click -= AutomaticClicked;
        if (_cascade is not null) _cascade.Click -= CascadeClicked;
        if (_setpoint is not null) _setpoint.Click -= SetpointClicked;
        if (_output is not null) _output.Click -= OutputClicked;
        base.OnApplyTemplate(e);
        _manual = e.NameScope.Find("PART_RequestManual") as Button;
        _automatic = e.NameScope.Find("PART_RequestAutomatic") as Button;
        _cascade = e.NameScope.Find("PART_RequestCascade") as Button;
        _setpoint = e.NameScope.Find("PART_RequestSetpoint") as Button;
        _output = e.NameScope.Find("PART_RequestOutput") as Button;
        _setpointEntry = e.NameScope.Find("PART_SetpointEntry") as TextBox;
        _outputEntry = e.NameScope.Find("PART_OutputEntry") as TextBox;
        if (_manual is not null) _manual.Click += ManualClicked;
        if (_automatic is not null) _automatic.Click += AutomaticClicked;
        if (_cascade is not null) _cascade.Click += CascadeClicked;
        if (_setpoint is not null) _setpoint.Click += SetpointClicked;
        if (_output is not null) _output.Click += OutputClicked;
    }
    private void ManualClicked(object? sender, RoutedEventArgs e) { TryRequestMode(PidOperatingMode.Manual); e.Handled = true; }
    private void AutomaticClicked(object? sender, RoutedEventArgs e) { TryRequestMode(PidOperatingMode.Automatic); e.Handled = true; }
    private void CascadeClicked(object? sender, RoutedEventArgs e) { TryRequestMode(PidOperatingMode.Cascade); e.Handled = true; }
    private void SetpointClicked(object? sender, RoutedEventArgs e) { SubmitEntry(_setpointEntry, true); e.Handled = true; }
    private void OutputClicked(object? sender, RoutedEventArgs e) { SubmitEntry(_outputEntry, false); e.Handled = true; }
    /// <summary>Parse a finite operator target with either decimal separator, never grouping.</summary>
    internal static bool TryParseTarget(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var token = text.Trim();
        var separators = 0;
        foreach (var ch in token)
        {
            if (ch is '.' or ',')
            {
                if (++separators > 1) return false;
            }
            else if (!char.IsAsciiDigit(ch) && ch is not ('+' or '-' or 'e' or 'E'))
                return false;
        }
        // Both separators always mean decimal, independent of UI culture. Never allow thousands.
        if (!double.TryParse(token.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out var parsed) || !double.IsFinite(parsed)) return false;
        value = parsed;
        return true;
    }

    private void SubmitEntry(TextBox? entry, bool setpoint)
    {
        if (!CanStart) return;
        if (!TryParseTarget(entry?.Text, out var value))
        { SetAttempt("INVALID INPUT (DECIMAL . OR ,; NO GROUPING)"); return; }
        if (setpoint ? TryRequestSetpoint(value) : TryRequestOutput(value))
            if (entry is not null) entry.Text = "";
    }
}
