using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10PidFaceplateRequestTests
{
    private static PidFaceplate Create() => new()
    {
        IsCommandEnabled = true,
        Data = new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All)),
        Configuration = new(new(0, 100), new(0, 100), "°C", "%", new(10, 90))
    };

    [Fact]
    public void OptInAndHandlerAreRequired()
    {
        var p = Create();
        Assert.False(p.CanRequestSetpoint);
        Assert.False(p.TryRequestSetpoint(75));
        p.CommandRequested += (_, _) => { };
        p.IsCommandEnabled = false;
        Assert.False(p.TryRequestSetpoint(75));
        p.IsCommandEnabled = true;
        p.IsEnabled = false;
        Assert.False(p.TryRequestSetpoint(75));
        Assert.Equal(PidCommandOutcome.Idle, p.CommandProgress.Outcome);
    }

    [Fact]
    public void PendingModeDoesNotChangeLampAndBlocksAllRequests()
    {
        var p = Create(); var data = p.Data;
        PidCommandRequest? captured = null;
        p.CommandRequested += (_, e) => captured = e;
        Assert.True(p.TryRequestMode(PidOperatingMode.Manual));
        Assert.NotNull(captured);
        Assert.Same(data, captured.Observation);
        Assert.Same(p.Configuration, captured.Configuration);
        Assert.True(p.AutomaticOn);
        Assert.False(p.ManualOn);
        Assert.False(p.CanRequestSetpoint || p.CanRequestManual || p.CanRequestOutput || p.CanRequestCascade);
        Assert.False(p.TryRequestSetpoint(75));
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.True(p.ResolveRequest(captured.Id, true));
        Assert.True(p.AutomaticOn);
        Assert.Equal(PidCommandOutcome.Accepted, p.CommandProgress.Outcome);
        p.Data = data with { Mode = new(PidOperatingMode.Manual) };
        Assert.True(p.ManualOn);
        Assert.True(p.CanRequestOutput);
    }

    [Fact]
    public void MatchingFeedbackNeverAcknowledgesAndRejectionDoesNotChangeValue()
    {
        var p = Create(); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75));
        var id = p.CommandProgress.Request!.Id;
        p.Data = p.Data with { Setpoint = new(75) };
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.True(p.ResolveRequest(id, false));
        Assert.Equal(75d, p.Data.Setpoint.Value);
        Assert.Equal(PidCommandOutcome.Rejected, p.CommandProgress.Outcome);
    }

    [Fact]
    public void StaleAndDuplicateAcknowledgementsAreRejected()
    {
        var p = Create(); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestSetpoint(75));
        var first = p.CommandProgress.Request!.Id;
        Assert.False(p.ResolveRequest(Guid.NewGuid(), true));
        Assert.True(p.ResolveRequest(first, false));
        Assert.False(p.ResolveRequest(first, true));
        Assert.True(p.TryRequestSetpoint(76));
        var second = p.CommandProgress.Request!.Id;
        Assert.NotEqual(first, second);
        Assert.False(p.ResolveRequest(first, true));
        Assert.True(p.ResolveRequest(second, true));
        Assert.Equal(70d, p.Data.Setpoint.Value);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(91)]
    [InlineData(70)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidOrNoOpTargetNeverDispatches(double value)
    {
        var p = Create(); var calls = 0;
        p.CommandRequested += (_, _) => calls++;
        Assert.False(p.TryRequestSetpoint(value));
        Assert.Equal(0, calls);
        Assert.Equal(PidCommandOutcome.Idle, p.CommandProgress.Outcome);
    }

    [Fact]
    public void ActualModeAndQualityGateNumericRequests()
    {
        var p = Create(); p.CommandRequested += (_, _) => { };
        Assert.False(p.TryRequestOutput(55));
        p.Data = p.Data with { Mode = new(PidOperatingMode.Cascade) };
        Assert.False(p.TryRequestSetpoint(75));
        Assert.False(p.TryRequestOutput(55));
        p.Data = p.Data with { Mode = new(PidOperatingMode.Manual), Output = new(42, SignalQuality.Uncertain) };
        Assert.False(p.CanRequestOutput);
        Assert.False(p.TryRequestOutput(55));
        p.Data = p.Data with { Output = new(42) };
        Assert.True(p.TryRequestOutput(55));
    }

    [Fact]
    public void PendingNotificationRevocationPreventsDispatch()
    {
        var p = Create(); var calls = 0;
        p.CommandRequested += (_, _) => calls++;
        p.PropertyChanged += (_, e) =>
        {
            if (e.Property == PidFaceplate.CommandProgressProperty && p.CommandProgress.Outcome == PidCommandOutcome.Pending)
                p.Data = p.Data with { Access = default };
        };
        Assert.False(p.TryRequestSetpoint(75));
        Assert.Equal(0, calls);
        Assert.Equal(PidCommandOutcome.NotDispatched, p.CommandProgress.Outcome);
        Assert.False(p.ResolveRequest(p.CommandProgress.Request!.Id, true));
    }

    [Fact]
    public void PendingNotificationConfigurationChangePreventsDispatch()
    {
        var p = Create(); var calls = 0;
        p.CommandRequested += (_, _) => calls++;
        p.PropertyChanged += (_, e) =>
        {
            if (e.Property == PidFaceplate.CommandProgressProperty && p.CommandProgress.Outcome == PidCommandOutcome.Pending)
                p.Configuration = p.Configuration with { SetpointLimits = new(10, 72) };
        };
        Assert.False(p.TryRequestSetpoint(75));
        Assert.Equal(0, calls);
        Assert.Equal(PidCommandOutcome.NotDispatched, p.CommandProgress.Outcome);
    }

    [Fact]
    public void CannotResolveBeforeDispatchAndSynchronousHostMayResolve()
    {
        var p = Create();
        p.PropertyChanged += (_, e) =>
        {
            if (e.Property == PidFaceplate.CommandProgressProperty && p.CommandProgress.Outcome == PidCommandOutcome.Pending)
                Assert.False(p.ResolveRequest(p.CommandProgress.Request!.Id, true));
        };
        p.CommandRequested += (_, e) =>
        {
            Assert.False(p.TryRequestSetpoint(76));
            Assert.True(p.ResolveRequest(e.Id, true));
            Assert.False(p.TryRequestSetpoint(76));
        };
        Assert.True(p.TryRequestSetpoint(75));
        Assert.Equal(PidCommandOutcome.Accepted, p.CommandProgress.Outcome);
        Assert.True(p.CanRequestSetpoint);
    }

    [Fact]
    public void HostExceptionKeepsUncertainDispatchPending()
    {
        var p = Create();
        p.CommandRequested += (_, _) => throw new InvalidOperationException("transport uncertain");
        Assert.Throws<InvalidOperationException>(() => p.TryRequestSetpoint(75));
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.False(p.TryRequestSetpoint(76));
        Assert.True(p.ResolveRequest(p.CommandProgress.Request!.Id, false));
    }

    [Fact]
    public void PendingSurvivesDisableAndGrantRevocation()
    {
        var p = Create(); p.CommandRequested += (_, _) => { };
        Assert.True(p.TryRequestMode(PidOperatingMode.Manual));
        p.IsCommandEnabled = false;
        p.Data = p.Data with { Access = default };
        Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
        Assert.True(p.ShowRequestStatus);
        Assert.True(p.ResolveRequest(p.CommandProgress.Request!.Id, false));
        Assert.False(p.CanRequestManual);
    }
}
