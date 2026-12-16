using System.Globalization;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M16A2EquipmentModelTests
{
    private static EquipmentSnapshot Sample(int state = 3, int stateQuality = 0, double? speed = 1200, int speedQuality = 0) =>
        new((EquipmentState)state, (SignalQuality)stateQuality, speed, (SignalQuality)speedQuality);

    [Theory]
    [InlineData(0, 0, "UNKNOWN", "GOOD", "Neutral", "Slash")]
    [InlineData(0, 1, "UNKNOWN", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(0, 2, "UNKNOWN", "BAD", "Neutral", "Cross")]
    [InlineData(0, 3, "UNKNOWN", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(0, 99, "UNKNOWN", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(1, 0, "STOPPED", "GOOD", "Neutral", "None")]
    [InlineData(1, 1, "STOPPED", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(1, 2, "STOPPED", "BAD", "Neutral", "Cross")]
    [InlineData(1, 3, "STOPPED", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(1, 99, "STOPPED", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(2, 0, "STARTING", "GOOD", "Amber", "None")]
    [InlineData(2, 1, "STARTING", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(2, 2, "STARTING", "BAD", "Neutral", "Cross")]
    [InlineData(2, 3, "STARTING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(2, 99, "STARTING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(3, 0, "RUNNING", "GOOD", "Green", "None")]
    [InlineData(3, 1, "RUNNING", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(3, 2, "RUNNING", "BAD", "Neutral", "Cross")]
    [InlineData(3, 3, "RUNNING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(3, 99, "RUNNING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(4, 0, "STOPPING", "GOOD", "Amber", "None")]
    [InlineData(4, 1, "STOPPING", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(4, 2, "STOPPING", "BAD", "Neutral", "Cross")]
    [InlineData(4, 3, "STOPPING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(4, 99, "STOPPING", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(5, 0, "FAULT", "GOOD", "Red", "Cross")]
    [InlineData(5, 1, "FAULT", "UNCERTAIN", "Neutral", "Slash")]
    [InlineData(5, 2, "FAULT", "BAD", "Neutral", "Cross")]
    [InlineData(5, 3, "FAULT", "UNAVAILABLE", "Neutral", "Slash")]
    [InlineData(5, 99, "FAULT", "UNAVAILABLE", "Neutral", "Slash")]
    public void StateAndQualityAreIndependent(int state, int quality, string text, string qualityText, string pilot, string marker)
    {
        var snapshot = Sample(state, quality);
        Assert.Equal(state, (int)snapshot.State);
        Assert.Equal(quality, (int)snapshot.StateQuality);
        Assert.Equal(text, snapshot.StateText);
        Assert.Equal(qualityText, snapshot.StateQualityText);
        Assert.Equal(pilot, snapshot.Pilot.ToString());
        Assert.Equal(marker, snapshot.Marker.ToString());
        Assert.Equal<int?>(1200, snapshot.DisplaySpeed);
        Assert.Equal(EquipmentSpeedStatus.Good, snapshot.SpeedStatus);
        Assert.Contains("STATE: " + text, snapshot.StatusSummary);
        Assert.Contains("STATE QUALITY: " + qualityText, snapshot.StatusSummary);
        Assert.True(StatusReadoutPresentation.Fits(snapshot.StateText, 11));
        Assert.True(StatusReadoutPresentation.Fits(snapshot.StateQualityText, 11));
    }

    [Theory]
    [InlineData(null, 0, "Unavailable", null)]
    [InlineData(null, 1, "Unavailable", null)]
    [InlineData(null, 2, "Unavailable", null)]
    [InlineData(null, 3, "Unavailable", null)]
    [InlineData(null, 99, "Unavailable", null)]
    [InlineData(0.0, 0, "Good", 0)]
    [InlineData(0.0, 1, "Uncertain", null)]
    [InlineData(0.0, 2, "Bad", null)]
    [InlineData(0.0, 3, "Unavailable", null)]
    [InlineData(0.0, 99, "Unavailable", null)]
    [InlineData(1200.0, 0, "Good", 1200)]
    [InlineData(1200.0, 1, "Uncertain", null)]
    [InlineData(1200.0, 2, "Bad", null)]
    [InlineData(1200.0, 3, "Unavailable", null)]
    [InlineData(1200.0, 99, "Unavailable", null)]
    [InlineData(99999.5, 0, "Overflow", null)]
    [InlineData(99999.5, 1, "Uncertain", null)]
    [InlineData(99999.5, 2, "Bad", null)]
    [InlineData(99999.5, 3, "Unavailable", null)]
    [InlineData(99999.5, 99, "Unavailable", null)]
    [InlineData(double.MaxValue, 0, "Overflow", null)]
    [InlineData(double.MaxValue, 1, "Uncertain", null)]
    [InlineData(double.MaxValue, 2, "Bad", null)]
    [InlineData(double.MaxValue, 3, "Unavailable", null)]
    [InlineData(double.MaxValue, 99, "Unavailable", null)]
    public void SpeedQualityAndMissingDataDoNotChangeState(double? rpm, int quality, string status, int? display)
    {
        var snapshot = Sample(speed: rpm, speedQuality: quality);
        Assert.Equal(rpm, snapshot.SpeedRpm);
        Assert.Equal(quality, (int)snapshot.SpeedQuality);
        Assert.Equal(status, snapshot.SpeedStatus.ToString());
        Assert.Equal(display, snapshot.DisplaySpeed);
        Assert.Equal(display?.ToString(CultureInfo.InvariantCulture) ?? "-----", snapshot.SpeedText);
        Assert.Equal(status.ToUpperInvariant(), snapshot.SpeedQualityText);
        Assert.Equal(EquipmentState.Running, snapshot.State);
        Assert.Equal(EquipmentPilot.Green, snapshot.Pilot);
        Assert.True(StatusReadoutPresentation.Fits(snapshot.SpeedQualityText, 11));
    }

    [Theory]
    [InlineData(0.0, 0)]
    [InlineData(0.49, 0)]
    [InlineData(0.5, 1)]
    [InlineData(1.5, 2)]
    [InlineData(2.5, 3)]
    [InlineData(99998.5, 99999)]
    [InlineData(99999.0, 99999)]
    [InlineData(99999.49, 99999)]
    [InlineData(99999.5, null)]
    [InlineData(100000.0, null)]
    public void RoundsBeforeCheckingFiveDigitRange(double speed, int? display)
    {
        var snapshot = Sample(speed: speed);
        Assert.Equal(display, snapshot.DisplaySpeed);
        Assert.Equal(display.HasValue ? EquipmentSpeedStatus.Good : EquipmentSpeedStatus.Overflow, snapshot.SpeedStatus);
        Assert.Equal<double?>(speed, snapshot.SpeedRpm);
    }

    [Theory]
    [InlineData(-0.01)] [InlineData(-1.0)] [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)] [InlineData(double.NegativeInfinity)]
    public void InvalidSpeedIsRejectedEvenWithBadQuality(double speed)
    {
        Assert.Throws<ArgumentOutOfRangeException>("speedRpm", () => Sample(speed: speed));
        Assert.Throws<ArgumentOutOfRangeException>("speedRpm", () => Sample(speed: speed, speedQuality: 2));
    }

    [Theory]
    [InlineData(-1)] [InlineData(6)] [InlineData(99)]
    public void InvalidStateRejected(int state) =>
        Assert.Throws<ArgumentOutOfRangeException>("state", () => Sample(state));

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public void KnownKindAccepted(int kind) => Assert.Equal((EquipmentKind)kind, EquipmentSnapshot.ValidateKind((EquipmentKind)kind));

    [Theory]
    [InlineData(-1)] [InlineData(3)] [InlineData(99)]
    public void ForeignKindRejected(int kind) =>
        Assert.Throws<ArgumentOutOfRangeException>("kind", () => EquipmentSnapshot.ValidateKind((EquipmentKind)kind));

    [Fact]
    public void DefaultIsNotAnObservedStopOrZero()
    {
        var snapshot = EquipmentSnapshot.Default;
        Assert.Equal(EquipmentState.Unknown, snapshot.State);
        Assert.Equal(SignalQuality.Unavailable, snapshot.StateQuality);
        Assert.Equal(SignalQuality.Unavailable, snapshot.SpeedQuality);
        Assert.Null(snapshot.SpeedRpm);
        Assert.Equal("-----", snapshot.SpeedText);
        Assert.Equal(EquipmentMarker.Slash, snapshot.Marker);
    }

    [Fact]
    public void SnapshotsAreImmutableAndFailedReplacementCannotPublishPartialState()
    {
        var first = Sample();
        var current = first;
        Assert.Throws<ArgumentOutOfRangeException>(() => { current = Sample(state: 5, speed: -1); });
        Assert.Same(first, current);
        current = Sample(state: 0, stateQuality: 1, speed: 0, speedQuality: 2);
        Assert.Equal(EquipmentState.Running, first.State);
        Assert.Equal<double?>(1200, first.SpeedRpm);
        Assert.Equal(EquipmentState.Unknown, current.State);
        Assert.Equal<double?>(0, current.SpeedRpm);
        Assert.Null(current.DisplaySpeed);
        Assert.All(typeof(EquipmentSnapshot).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic), p => Assert.False(p.CanWrite));
        // B2 publishes the immutable snapshot; presentation types remain internal.
        Assert.True(typeof(EquipmentSnapshot).IsPublic);
    }

    [Fact]
    public void NoStateIsInferredFromSpeedAndNoSpeedFromState()
    {
        Assert.Equal(EquipmentState.Stopped, Sample(state: 1, speed: 2500).State);
        Assert.Equal<int?>(0, Sample(state: 3, speed: 0).DisplaySpeed);
        Assert.Null(Sample(state: 3, speed: null).DisplaySpeed);
        Assert.Equal(EquipmentPilot.Red, Sample(state: 5, speed: 2500).Pilot);
    }

    [Fact]
    public void SummaryDistinguishesZeroMissingBadOverflowAndForeignQualities()
    {
        Assert.Contains("SPEED: 0 rpm", Sample(speed: 0).StatusSummary);
        Assert.Equal<int?>(0, Sample(speed: -0.0).DisplaySpeed);
        Assert.Contains("SPEED: UNAVAILABLE; SPEED QUALITY: UNAVAILABLE (raw: GOOD)", Sample(speed: null).StatusSummary);
        Assert.Contains("SPEED: BAD; SPEED QUALITY: BAD (raw: BAD)", Sample(speedQuality: 2).StatusSummary);
        Assert.DoesNotContain("1200 rpm", Sample(speedQuality: 2).StatusSummary);
        Assert.Contains("SPEED: OVERFLOW (100000 rpm); SPEED QUALITY: OVERFLOW (raw: GOOD)", Sample(speed: 100000).StatusSummary);
        Assert.Contains("STATE QUALITY: UNAVAILABLE (raw: 99)", Sample(stateQuality: 99).StatusSummary);
        Assert.Contains("SPEED QUALITY: UNAVAILABLE (raw: -1)", Sample(speedQuality: -1).StatusSummary);
        Assert.Contains("SPEED QUALITY: UNAVAILABLE (raw: BAD)", Sample(speed: null, speedQuality: 2).StatusSummary);
    }

    [Fact]
    public void NeutralResourcesFitMatrixAndFallbackWithoutTranslation()
    {
        foreach (var culture in new[] { CultureInfo.InvariantCulture, CultureInfo.GetCultureInfo("it-IT") })
        {
            foreach (var state in Enum.GetValues<EquipmentState>())
                Assert.Equal(state.ToString().ToUpperInvariant(), ReadoutStrings.EquipmentState(state, culture));
            Assert.Equal("OVERFLOW", ReadoutStrings.EquipmentOverflow(culture));
        }
    }
}
