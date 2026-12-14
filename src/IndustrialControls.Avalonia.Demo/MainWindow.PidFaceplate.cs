using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializePidFaceplates()
    {
        var configuration = new PidFaceplateConfiguration(new(-50, 150), new(0, 100), "°C", "%", new(10, 90));
        var normal = new PidSnapshot(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic),
            new(true, true, PidAllowedModes.All), PidControlLocation.Remote);
        foreach (var faceplate in new[] { PidAutomatic, PidManual, PidCascade, PidAnomalies })
            faceplate.Configuration = configuration;
        PidAutomatic.Data = normal;
        // Immutable recorded history, deliberately independent of current feedback and requests.
        var history = new AnalysisChartData(new AnalysisChannelSource[]
        {
            new("PV", "PV", "°C", Enumerable.Range(0, 601).Select(i =>
                new MicrosecondSignalSample(i * 100_000L, 70 - 25 * Math.Exp(-i / 100.0) + 2 * Math.Sin(i / 12.0),
                    i is >= 250 and < 280 ? SignalQuality.Bad : i is >= 400 and < 430 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray(), 200_000),
            new("SP", "SP", "°C", Enumerable.Range(0, 601).Select(i =>
                new MicrosecondSignalSample(i * 100_000L, i < 120 ? 55 : 70)).ToArray()),
            new("OUT", "OUT", "%", Enumerable.Range(0, 601).Select(i =>
                new MicrosecondSignalSample(i * 100_000L, 43 + 22 * Math.Exp(-i / 160.0))).ToArray())
        });
        PidAutomatic.HistoryData = history;
        PidAutomatic.HistoryWindow = new(0, 60_000_000);
        bool blocked = false;
        PermissiveSnapshot Conditions(bool isBlocked) => new(new PermissiveCondition[]
        {
            new("REMOTE", "REMOTE ENABLE", PermissivePhase.Running, true),
            new("READY", "PROCESS READY", PermissivePhase.Running, !isBlocked),
            new("TEMP", "BEARING TEMPERATURE", PermissivePhase.Running, null, IsRequired: false)
        });
        PidAutomatic.PermissiveData = Conditions(blocked);
        PidHostConditions.Click += (_, _) => { blocked = !blocked; PidAutomatic.PermissiveData = Conditions(blocked); };
        PidHostHistory.Click += (_, _) => PidAutomatic.ShowHistory = !PidAutomatic.ShowHistory;

        PidManual.Data = normal with { Mode = new(PidOperatingMode.Manual), Location = PidControlLocation.Local, Output = new(0) };
        PidCascade.Data = normal with { Mode = new(PidOperatingMode.Cascade), Setpoint = new(80) };
        PidAnomalies.Data = normal with { ProcessValue = new(180, SignalQuality.Uncertain), Setpoint = new(null),
            Output = new(42.8, SignalQuality.Bad), Mode = new(PidOperatingMode.Automatic, SignalQuality.Uncertain) };
        PidHostMode.Click += (_, _) => PidAutomatic.Data = PidAutomatic.Data with
        {
            Mode = new(PidAutomatic.Data.Mode.EffectiveMode == PidOperatingMode.Automatic ? PidOperatingMode.Manual : PidOperatingMode.Automatic)
        };
        PidHostQuality.Click += (_, _) => PidAutomatic.Data = PidAutomatic.Data with
        {
            ProcessValue = new(65.2, PidAutomatic.Data.ProcessValue.Quality == SignalQuality.Good ? SignalQuality.Uncertain : SignalQuality.Good)
        };
        PidAutomatic.CommandRequested += (_, _) => { }; // Demo host receives request; explicit buttons resolve it.
        PidHostGrant.Click += (_, _) => PidAutomatic.Data = PidAutomatic.Data with
        { Access = PidAutomatic.Data.Access.AllowedModes == PidAllowedModes.None ? new(true, true, PidAllowedModes.All) : default };
        PidHostReject.Click += (_, _) =>
        {
            if (PidAutomatic.CommandProgress.Request is { } request)
                PidAutomatic.ResolveRequest(request.Id, false);
        };
        PidHostCancel.Click += (_, _) =>
        {
            if (PidAutomatic.CommandProgress.Request is { } request)
                PidAutomatic.CancelPendingRequest(request.Id);
        };
        PidHostTimeout.Click += (_, _) =>
        {
            PidAutomatic.PendingTimeout = PidAutomatic.PendingTimeout == TimeSpan.Zero ? TimeSpan.FromSeconds(5) : TimeSpan.Zero;
            PidHostTimeout.Content = PidAutomatic.PendingTimeout == TimeSpan.Zero
                ? "NEXT REQUEST TIMEOUT: OFF" : "NEXT REQUEST TIMEOUT: 5 S";
        };
        PidHostAccept.Click += (_, _) => Accept(true);
        PidHostAckOnly.Click += (_, _) => Accept(false);
        void Accept(bool updateFeedback)
        {
            if (PidAutomatic.CommandProgress is not { Outcome: PidCommandOutcome.Pending, Request: { } request }) return;
            var data = PidAutomatic.Data;
            var config = PidAutomatic.Configuration;
            var assessment = request.Kind switch
            {
                PidCommandKind.Mode => PidFaceplateModel.AssessMode(data, request.TargetMode!.Value),
                PidCommandKind.Setpoint => PidFaceplateModel.AssessSetpoint(data, config, request.TargetValue!.Value),
                _ => PidFaceplateModel.AssessOutput(data, config, request.TargetValue!.Value)
            };
            if (!ReferenceEquals(data, request.Observation) || !ReferenceEquals(config, request.Configuration) || assessment != PidRequestStatus.Allowed)
            { PidAutomatic.ResolveRequest(request.Id, false); return; }
            if (updateFeedback) PidAutomatic.Data = request.Kind switch
            {
                PidCommandKind.Mode => data with { Mode = new(request.TargetMode) },
                PidCommandKind.Setpoint => data with { Setpoint = new(request.TargetValue) },
                _ => data with { Output = new(request.TargetValue) }
            };
            PidAutomatic.ResolveRequest(request.Id, true);
        }
    }
}
