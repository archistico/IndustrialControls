using System.Globalization;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4G2CPidResourcesTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("it-IT")]
    [InlineData("de-DE")]
    public void NeutralResourcesPreserveTypedVocabulary(string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        string[] outcomes = ["NO REQUEST", "PENDING", "ACK ACCEPTED", "ACK REJECTED", "NOT SENT", "NOT CONFIRMED"];
        foreach (var outcome in Enum.GetValues<PidCommandOutcome>())
        {
            var text = PidReadoutStrings.Outcome(outcome, culture);
            Assert.Equal(outcomes[(int)outcome], text);
            Assert.True(StatusReadoutPresentation.Fits(text, 13));
        }
        foreach (var status in Enum.GetValues<PidRequestStatus>())
            Assert.Equal(status.ToString(), PidReadoutStrings.Attempt(status, culture));
        foreach (var mode in Enum.GetValues<PidOperatingMode>())
            Assert.Equal(mode.ToString(), PidReadoutStrings.Mode(mode, culture));
        Assert.Equal("Unknown", PidReadoutStrings.Mode(null, culture));
        Assert.Equal("MODE UNKNOWN", PidReadoutStrings.Summary(null, false, culture));
        Assert.Equal("FEEDBACK OK", PidReadoutStrings.Summary(PidOperatingMode.Automatic, true, culture));
        Assert.Equal("CHECK FEEDBACK", PidReadoutStrings.Summary(PidOperatingMode.Automatic, false, culture));
        Assert.Equal("LOCAL", PidReadoutStrings.Location(PidControlLocation.Local, culture));
        Assert.Equal("REMOTE", PidReadoutStrings.Location(PidControlLocation.Remote, culture));
        Assert.Equal("LOCATION UNKNOWN", PidReadoutStrings.Location((PidControlLocation)999, culture));
        Assert.Equal("INVALID", PidReadoutStrings.Reading((PidReadingState)999, culture));
        Assert.Equal("NO REQUEST", PidReadoutStrings.Outcome((PidCommandOutcome)999, culture));
        Assert.Equal("INVALID INPUT (DECIMAL . OR ,; NO GROUPING)", ReadoutStrings.Text("Pid.Attempt.InvalidInput", culture));
    }

    [Theory]
    [InlineData(PidReadingState.Valid, "GOOD")]
    [InlineData(PidReadingState.Uncertain, "UNCERTAIN")]
    [InlineData(PidReadingState.Unavailable, "NO DATA")]
    [InlineData(PidReadingState.InvalidQuality, "BAD QUALITY")]
    [InlineData(PidReadingState.NonFinite, "NON FINITE")]
    [InlineData(PidReadingState.InvalidScale, "INVALID SCALE")]
    [InlineData(PidReadingState.OutsideScale, "OUT OF SCALE")]
    public void ReadingStatusAndNumericCapacityRemainIndependent(PidReadingState state, string expected)
    {
        Assert.Equal(expected, PidReadoutStrings.Reading(state));
        Assert.True(StatusReadoutPresentation.Fits(expected, 13));
        var missing = new PidReadingView(new(null, SignalQuality.Uncertain), state, null, null);
        var frame = PidReadoutFrame.Create(missing, 6, 1);
        var combined = state == PidReadingState.Uncertain ? expected : expected + " / UNCERTAIN";
        Assert.Equal(combined, frame.Status);
        Assert.Equal(combined, frame.Diagnostic);
        Assert.Empty(frame.Number);
        Assert.False(frame.IsNormal);
        Assert.True(StatusReadoutPresentation.Fits(combined, 25));
        var numeric = missing with { DisplayValue = 12.5 };
        var visible = PidReadoutFrame.Create(numeric, 6, 1);
        Assert.Equal("12.5", visible.Number);
        Assert.Empty(visible.Diagnostic);
        var overflow = PidReadoutFrame.Create(numeric, 3, 1);
        Assert.Empty(overflow.Number);
        Assert.Equal("OVERFLOW", overflow.Diagnostic);
        Assert.Equal(combined + " / OVERFLOW", overflow.Status);
        Assert.False(overflow.IsNormal);
    }

    private static PidFaceplate Create(TimeProvider? clock = null) => new(clock ?? TimeProvider.System)
    {
        Title = "HOST / Ω {0}", IsCommandEnabled = true,
        Data = new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All)),
        Configuration = new(new(0, 100), new(0, 100), "HOST / °C {0}", "HOST / % {1}")
    };

    [Theory]
    [InlineData(PidCommandKind.Mode, "MODE REQUEST: Manual")]
    [InlineData(PidCommandKind.Setpoint, "SP REQUEST: 75.5 HOST / °C {0}")]
    [InlineData(PidCommandKind.Output, "OUT REQUEST: 55.5 HOST / % {1}")]
    public void PendingAndAckKeepObservedValuesAndOriginalRequestDetail(PidCommandKind kind, string detail)
    {
        var p = Create();
        if (kind == PidCommandKind.Output) p.Data = p.Data with { Mode = new(PidOperatingMode.Manual) };
        var original = p.Data;
        int calls = 0;
        p.CommandRequested += (_, _) => calls++;
        Assert.True(kind switch
        {
            PidCommandKind.Mode => p.TryRequestMode(PidOperatingMode.Manual),
            PidCommandKind.Setpoint => p.TryRequestSetpoint(75.5),
            _ => p.TryRequestOutput(55.5)
        });
        var request = p.CommandProgress.Request!;
        Assert.Equal("PENDING", p.RequestText);
        Assert.Equal(detail, p.RequestDetail);
        Assert.False(p.CanRequestManual || p.CanRequestAutomatic || p.CanRequestCascade || p.CanRequestSetpoint || p.CanRequestOutput);
        p.Configuration = p.Configuration with { ProcessUnit = "NEW", OutputUnit = "NEW" };
        Assert.Equal(detail, p.RequestDetail);
        Assert.False(p.ResolveRequest(Guid.Empty, true));
        Assert.True(p.ResolveRequest(request.Id, true));
        Assert.Equal("ACK ACCEPTED", p.RequestText);
        Assert.Equal(detail, p.RequestDetail);
        Assert.Same(original, p.Data);
        Assert.Same(request, p.CommandProgress.Request);
        Assert.Equal(1, calls);
        Assert.Equal(kind != PidCommandKind.Output, p.AutomaticOn);
        Assert.Equal("HOST / Ω {0} / RECORDED HISTORY", p.HistoryTitle);
        Assert.Contains("feedback independent of requests", AutomationProperties.GetHelpText(p) ?? "");
    }

    private sealed class ManualClock : TimeProvider
    {
        internal long Ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Ticks;
    }

    [Fact]
    public void TimeoutAndRefusedAttemptRemainDifferentFromRejectedAck()
    {
        var clock = new ManualClock(); var p = Create(clock);
        p.PendingTimeout = TimeSpan.FromSeconds(1);
        var original = p.Data; int calls = 0;
        p.CommandRequested += (_, _) => calls++;
        Assert.False(p.TryRequestSetpoint(101));
        Assert.Equal("OutsideLimits", p.AttemptText);
        Assert.Equal("NO REQUEST", p.RequestText);
        Assert.True(p.TryRequestSetpoint(75));
        Assert.Empty(p.AttemptText);
        var id = p.CommandProgress.Request!.Id;
        clock.Ticks = TimeSpan.FromSeconds(2).Ticks;
        Assert.True(p.CheckPendingTimeout());
        Assert.Equal("NOT CONFIRMED", p.RequestText);
        Assert.False(p.ResolveRequest(id, false));
        Assert.True(p.TryRequestSetpoint(76));
        Assert.True(p.ResolveRequest(p.CommandProgress.Request!.Id, false));
        Assert.Equal("ACK REJECTED", p.RequestText);
        Assert.Equal(2, calls);
        Assert.Same(original, p.Data);
    }

    [Fact]
    public void RevokedGrantDuringNotificationIsNotSent()
    {
        var p = Create(); int calls = 0;
        p.CommandRequested += (_, _) => calls++;
        p.PropertyChanged += (_, e) =>
        {
            if (e.Property == PidFaceplate.CommandProgressProperty && p.CommandProgress.Outcome == PidCommandOutcome.Pending)
                p.Data = p.Data with { Access = default };
        };
        Assert.False(p.TryRequestSetpoint(75));
        Assert.Equal(0, calls);
        Assert.Equal("NOT SENT", p.RequestText);
        Assert.Equal(PidCommandOutcome.NotDispatched, p.CommandProgress.Outcome);
        Assert.Equal(70d, p.Data.Setpoint.Value);
    }
}
