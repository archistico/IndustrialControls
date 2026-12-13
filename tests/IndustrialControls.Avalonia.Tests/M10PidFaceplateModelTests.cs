using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10PidFaceplateModelTests
{
    private static readonly PidFaceplateConfiguration Configuration = new(new(-50, 150), new(0, 100), "°C", "%",
        new(10, 90), new(20, 80));
    private static PidSnapshot Snapshot(PidOperatingMode mode) => new(new(65.2), new(70), new(42.8), new(mode),
        new(true, true, PidAllowedModes.All), PidControlLocation.Remote);

    [Theory]
    [InlineData(PidOperatingMode.Manual, PidRequestStatus.WrongMode, PidRequestStatus.Allowed)]
    [InlineData(PidOperatingMode.Automatic, PidRequestStatus.Allowed, PidRequestStatus.WrongMode)]
    [InlineData(PidOperatingMode.Cascade, PidRequestStatus.WrongMode, PidRequestStatus.WrongMode)]
    public void ConfirmedModeSelectsNumericRequestFamily(PidOperatingMode mode, PidRequestStatus sp, PidRequestStatus output)
    {
        var snapshot = Snapshot(mode);
        Assert.Equal(sp, PidFaceplateModel.AssessSetpoint(snapshot, Configuration, 75));
        Assert.Equal(output, PidFaceplateModel.AssessOutput(snapshot, Configuration, 50));
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain)]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    [InlineData((SignalQuality)99)]
    public void UnconfirmedModeNeverAuthorizes(SignalQuality quality)
    {
        var snapshot = Snapshot(PidOperatingMode.Automatic) with { Mode = new(PidOperatingMode.Automatic, quality) };
        Assert.Null(snapshot.Mode.EffectiveMode);
        Assert.Equal(PidRequestStatus.UnknownMode, PidFaceplateModel.AssessSetpoint(snapshot, Configuration, 75));
        Assert.Equal(PidRequestStatus.UnknownMode, PidFaceplateModel.AssessMode(snapshot, PidOperatingMode.Manual));
    }

    [Fact]
    public void DefaultProjectionAndAssessmentFailClosed()
    {
        Assert.Equal(PidReadingState.Unavailable, default(PidReadingView).State);
        Assert.Equal(PidRequestStatus.Unauthorized, default(PidRequestStatus));
        Assert.Null(PidFaceplateModel.Read(default, Configuration.ProcessScale).DisplayValue);
    }

    [Fact]
    public void MissingAndUndefinedModeAreUnknown()
    {
        Assert.Null(new PidModeReading(null).EffectiveMode);
        Assert.Null(new PidModeReading((PidOperatingMode)99).EffectiveMode);
    }

    [Fact]
    public void IndependentScalesAndQualityPreserveRawData()
    {
        var pv = PidFaceplateModel.Read(new(50), Configuration.ProcessScale);
        var output = PidFaceplateModel.Read(new(50, SignalQuality.Uncertain), Configuration.OutputScale);
        Assert.Equal(PidReadingState.Valid, pv.State);
        Assert.Equal(0.5, pv.Fraction);
        Assert.Equal(PidReadingState.Uncertain, output.State);
        Assert.Equal(0.5, output.Fraction);
        Assert.Equal(0.25, PidFaceplateModel.Read(new(0), Configuration.ProcessScale).Fraction);
        Assert.Equal(0.0, PidFaceplateModel.Read(new(0), Configuration.OutputScale).Fraction);
    }

    [Theory]
    [InlineData(null, SignalQuality.Good, PidReadingState.Unavailable)]
    [InlineData(0.0, SignalQuality.Unavailable, PidReadingState.Unavailable)]
    [InlineData(0.0, SignalQuality.Bad, PidReadingState.InvalidQuality)]
    [InlineData(0.0, (SignalQuality)99, PidReadingState.InvalidQuality)]
    [InlineData(double.NaN, SignalQuality.Good, PidReadingState.NonFinite)]
    [InlineData(double.PositiveInfinity, SignalQuality.Good, PidReadingState.NonFinite)]
    public void UnusableValueNeverProjectsAsZero(double? value, SignalQuality quality, PidReadingState status)
    {
        var view = PidFaceplateModel.Read(new(value, quality), Configuration.OutputScale);
        Assert.Equal(status, view.State);
        Assert.Null(view.DisplayValue);
        Assert.Null(view.Fraction);
        Assert.Equal(value, view.Reading.Value);
    }

    [Theory]
    [InlineData(101.0, PidReadingState.OutsideScale)]
    [InlineData(-1.0, PidReadingState.OutsideScale)]
    public void OutsideScaleRetainsValueWithoutClamping(double value, PidReadingState status)
    {
        var view = PidFaceplateModel.Read(new(value, SignalQuality.Uncertain), Configuration.OutputScale);
        Assert.Equal(status, view.State);
        Assert.Equal(value, view.DisplayValue);
        Assert.Equal(SignalQuality.Uncertain, view.Reading.Quality);
        Assert.Null(view.Fraction);
    }

    [Theory]
    [InlineData(10.0, 10.0)]
    [InlineData(100.0, 0.0)]
    [InlineData(double.NaN, 100.0)]
    [InlineData(-double.MaxValue, double.MaxValue)]
    public void InvalidScalesDoNotProjectOrAuthorize(double minimum, double maximum)
    {
        var scale = new PidRange(minimum, maximum);
        Assert.False(scale.IsScale);
        Assert.Equal(PidReadingState.InvalidScale, PidFaceplateModel.Read(new(42), scale).State);
        Assert.Null(PidFaceplateModel.GetOperatorRange(scale, null));
        Assert.Equal(PidRequestStatus.InvalidConfiguration, PidFaceplateModel.AssessOutput(Snapshot(PidOperatingMode.Manual),
            Configuration with { OutputScale = scale }, 50));
    }

    [Theory]
    [InlineData(10.0, PidRequestStatus.Allowed)]
    [InlineData(90.0, PidRequestStatus.Allowed)]
    [InlineData(9.99, PidRequestStatus.OutsideLimits)]
    [InlineData(90.01, PidRequestStatus.OutsideLimits)]
    [InlineData(70.0, PidRequestStatus.NoChange)]
    [InlineData(double.NaN, PidRequestStatus.InvalidTarget)]
    [InlineData(double.NegativeInfinity, PidRequestStatus.InvalidTarget)]
    public void RequestsAreCheckedWithoutClamping(double target, PidRequestStatus status) =>
        Assert.Equal(status, PidFaceplateModel.AssessSetpoint(Snapshot(PidOperatingMode.Automatic), Configuration, target));

    [Fact]
    public void RangeIntersectionCanBeSinglePointButNotDisjoint()
    {
        Assert.Equal(new PidRange(0, 40), PidFaceplateModel.GetOperatorRange(new(0, 100), new(-20, 40)));
        Assert.Equal(new PidRange(100, 100), PidFaceplateModel.GetOperatorRange(new(0, 100), new(100, 120)));
        Assert.Null(PidFaceplateModel.GetOperatorRange(new(0, 100), new(101, 120)));
        Assert.Null(PidFaceplateModel.GetOperatorRange(new(0, 100), new(80, 20)));
    }

    [Fact]
    public void FeedbackOutsideLimitsCanBeRecoveredWithoutChangingSnapshot()
    {
        var snapshot = Snapshot(PidOperatingMode.Automatic) with { Setpoint = new(160) };
        Assert.Equal(PidRequestStatus.Allowed, PidFaceplateModel.AssessSetpoint(snapshot, Configuration, 90));
        Assert.Equal(160.0, snapshot.Setpoint.Value);
    }

    [Fact]
    public void QualityIsIndependentAndTargetFeedbackMustBeGood()
    {
        var snapshot = Snapshot(PidOperatingMode.Manual) with { ProcessValue = new(null), Output = new(42.8, SignalQuality.Uncertain) };
        Assert.Equal(PidRequestStatus.InvalidFeedback, PidFaceplateModel.AssessOutput(snapshot, Configuration, 50));
        Assert.Equal(PidRequestStatus.Allowed, PidFaceplateModel.AssessOutput(snapshot with { Output = new(42.8) }, Configuration, 50));
        Assert.Equal(PidRequestStatus.InvalidFeedback, PidFaceplateModel.AssessOutput(snapshot with { Output = new(double.NaN) }, Configuration, 50));
    }

    [Fact]
    public void DefaultDeniesAndLocationNeverGrantsAuthorization()
    {
        var snapshot = Snapshot(PidOperatingMode.Automatic) with { Access = default, Location = PidControlLocation.Remote };
        Assert.Equal(PidRequestStatus.Unauthorized, PidFaceplateModel.AssessSetpoint(snapshot, Configuration, 75));
        Assert.Equal(PidRequestStatus.Unauthorized, PidFaceplateModel.AssessMode(snapshot, PidOperatingMode.Manual));
        Assert.Equal(PidRequestStatus.Unauthorized, PidFaceplateModel.AssessOutput(PidSnapshot.Empty, Configuration, 0));
        Assert.Equal(PidRequestStatus.Allowed, PidFaceplateModel.AssessSetpoint(snapshot with { Location = PidControlLocation.Local, Access = new(AllowSetpoint: true) }, Configuration, 75));
    }

    [Fact]
    public void ModeAssessmentUsesDestinationMaskAndDoesNotMutateFeedback()
    {
        var snapshot = Snapshot(PidOperatingMode.Automatic) with { Access = new(AllowedModes: PidAllowedModes.Manual | PidAllowedModes.Automatic) };
        Assert.Equal(PidRequestStatus.Allowed, PidFaceplateModel.AssessMode(snapshot, PidOperatingMode.Manual));
        Assert.Equal(PidRequestStatus.NoChange, PidFaceplateModel.AssessMode(snapshot, PidOperatingMode.Automatic));
        Assert.Equal(PidRequestStatus.Unauthorized, PidFaceplateModel.AssessMode(snapshot, PidOperatingMode.Cascade));
        Assert.Equal(PidRequestStatus.InvalidTarget, PidFaceplateModel.AssessMode(snapshot, (PidOperatingMode)99));
        Assert.Equal(PidRequestStatus.Unauthorized, PidFaceplateModel.AssessMode(snapshot with { Access = new(AllowedModes: (PidAllowedModes)255) }, PidOperatingMode.Manual));
        Assert.Equal(PidOperatingMode.Automatic, snapshot.Mode.EffectiveMode);
    }
}
