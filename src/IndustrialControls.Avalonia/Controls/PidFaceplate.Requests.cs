using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace IndustrialControls.Avalonia.Controls;

public enum PidCommandKind { Mode, Setpoint, Output }
public enum PidCommandOutcome { Idle, Pending, Accepted, Rejected, NotDispatched }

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
    private EventHandler<PidCommandRequest>? _commandRequested;
    private Button? _manual, _automatic, _cascade, _setpoint, _output;
    private TextBox? _setpointEntry, _outputEntry;

    public bool IsCommandEnabled { get => GetValue(IsCommandEnabledProperty); set => SetValue(IsCommandEnabledProperty, value); }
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
            _emitted = true;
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

    /// <summary>Resolve only the dispatched pending ID; does not write Data. Call on the UI thread.</summary>
    public bool ResolveRequest(Guid id, bool accepted)
    {
        var progress = CommandProgress;
        if (!_emitted || progress.Outcome != PidCommandOutcome.Pending || progress.Request is not { } request || request.Id != id)
            return false;
        _resolving = true;
        _emitted = false;
        try { Publish(new(request, accepted ? PidCommandOutcome.Accepted : PidCommandOutcome.Rejected)); return true; }
        finally { _resolving = false; Refresh(); }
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
            PidCommandOutcome.Rejected => "ACK REJECTED", PidCommandOutcome.NotDispatched => "NOT SENT", _ => "NO REQUEST"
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
            PidCommandOutcome.Pending => LedDisplayColor.Amber,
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
    private void SubmitEntry(TextBox? entry, bool setpoint)
    {
        if (!CanStart) return;
        if (!double.TryParse(entry?.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
        { SetAttempt("INVALID INPUT (USE DECIMAL POINT)"); return; }
        if (setpoint ? TryRequestSetpoint(value) : TryRequestOutput(value))
            if (entry is not null) entry.Text = "";
    }
}
