using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M11IndustrialKnobModelTests
{
    [Theory]
    [InlineData(0, -135)]
    [InlineData(.5, 0)]
    [InlineData(1, 135)]
    public void DefaultArc(double fraction, double angle) => Assert.Equal(angle, new KnobGeometry().AngleAt(fraction));

    [Fact]
    public void ReverseAndCustomArc()
    {
        var geometry = new KnobGeometry(90, 180, false);
        Assert.Equal(0d, geometry.AngleAt(.5));
        Assert.Equal(-90d, geometry.AngleAt(1));
        Assert.Null(geometry.AngleAt(-1));
        Assert.Null(geometry.AngleAt(double.NaN));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 360)]
    [InlineData(0, double.NaN)]
    [InlineData(double.PositiveInfinity, 270)]
    [InlineData(181, 270)]
    public void InvalidGeometryRejected(double start, double sweep) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new KnobGeometry(start, sweep));

    [Theory]
    [InlineData(0, -10, 0)]
    [InlineData(10, 0, 90)]
    [InlineData(-10, 0, -90)]
    public void CardinalDirections(double x, double y, double expected) =>
        Assert.Equal(expected, KnobGeometry.PointerAngle(x, y, 2)!.Value, 10);

    [Fact]
    public void PointerDeadZoneAndInvalidCoordinates()
    {
        Assert.Null(KnobGeometry.PointerAngle(0, 0, 0));
        Assert.Null(KnobGeometry.PointerAngle(3, 4, 5));
        Assert.Null(KnobGeometry.PointerAngle(double.NaN, 0, 1));
        Assert.Null(KnobGeometry.PointerAngle(10, 0, -1));
        Assert.NotNull(KnobGeometry.PointerAngle(double.MaxValue, double.MaxValue, 1));
    }

    [Theory]
    [InlineData(179, -179, 2)]
    [InlineData(-179, 179, -2)]
    [InlineData(180, -180, 0)]
    [InlineData(0, 30, 30)]
    public void RelativeDeltaCrossesBranchCut(double previous, double next, double expected) =>
        Assert.Equal(expected, KnobGeometry.RelativeDelta(previous, next));

    [Fact]
    public void AmbiguousHalfTurnRejected()
    {
        Assert.Null(KnobGeometry.RelativeDelta(-90, 90));
        Assert.Null(KnobGeometry.RelativeDelta(0, 181));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(.25, 25)]
    [InlineData(1, 100)]
    [InlineData(-1, 0)]
    [InlineData(2, 100)]
    public void ContinuousProjection(double fraction, double expected) => Assert.Equal(expected, new KnobScale().Project(fraction));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(.125, 25)]
    [InlineData(.49, 50)]
    [InlineData(.875, 100)]
    [InlineData(1, 100)]
    public void DiscreteProjectionAndTies(double fraction, double expected) => Assert.Equal(expected, new KnobScale(0, 100, 5).Project(fraction));

    [Fact]
    public void AcquiredValuesAreNotSnappedOrClamped()
    {
        var scale = new KnobScale(0, 100, 5);
        Assert.Equal(.33, scale.FractionOf(33));
        Assert.False(scale.IsRequestValue(33));
        Assert.Null(scale.FractionOf(101));
        Assert.Null(scale.FractionOf(double.NaN));
        Assert.Null(scale.Project(double.PositiveInfinity));
    }

    [Fact]
    public void InvalidAndUnrepresentableScalesRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new KnobScale(10, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KnobScale(-double.MaxValue, double.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KnobScale(0, 1, 1002));
        Assert.Throws<ArgumentException>(() => new KnobScale(1, Math.BitIncrement(1), 3));
    }

    [Fact]
    public void OffDetentFeedbackDoesNotSnapWithoutMotion()
    {
        var scale = new KnobScale(0, 100, 5);
        var geometry = new KnobGeometry();
        var gesture = new KnobRotationGesture(scale, geometry, 33, 0);
        gesture.Update(0);
        Assert.Equal(33d, gesture.Preview);
        Assert.Null(gesture.Finish(33, scale, geometry, true));
    }

    [Fact]
    public void OffDetentFeedbackDoesNotJumpAgainstNetMotion()
    {
        var scale = new KnobScale(0, 100, 5);
        var geometry = new KnobGeometry(0, 100);
        var gesture = new KnobRotationGesture(scale, geometry, 33, 0);
        gesture.Update(1);
        Assert.Equal(33d, gesture.Preview);
        gesture.Update(10);
        Assert.Equal(50d, gesture.Preview);
        var reverse = new KnobRotationGesture(scale, geometry, 43, 0);
        reverse.Update(-1);
        Assert.Equal(43d, reverse.Preview);
        reverse.Update(-10);
        Assert.Equal(25d, reverse.Preview);
    }

    [Fact]
    public void SmallMovesAccumulateAcrossDetents()
    {
        var gesture = new KnobRotationGesture(new KnobScale(0, 100, 11), new KnobGeometry(), 0, 0);
        for (var i = 1; i <= 30; i++) gesture.Update(i);
        Assert.Equal(10d, gesture.Preview);
    }

    [Fact]
    public void StopsDoNotWindUpAndDirectionCanReverse()
    {
        var gesture = new KnobRotationGesture(new KnobScale(), new KnobGeometry(0, 90), 100, 0);
        gesture.Update(90);
        Assert.Equal(100d, gesture.Preview);
        gesture.Update(45);
        Assert.Equal(50d, gesture.Preview);
    }

    [Fact]
    public void DeadZoneReanchorsWithoutJump()
    {
        var gesture = new KnobRotationGesture(new KnobScale(), new KnobGeometry(0, 90), 50, 0);
        gesture.Update(null); gesture.Update(120);
        Assert.Equal(50d, gesture.Preview);
        gesture.Update(129);
        Assert.Equal(60d, gesture.Preview, 10);
    }

    [Fact]
    public void CounterclockwiseMotionIncreasesReversedScale()
    {
        var gesture = new KnobRotationGesture(new KnobScale(), new KnobGeometry(0, 90, false), 0, 0);
        gesture.Update(-45);
        Assert.Equal(50d, gesture.Preview);
    }

    [Theory]
    [InlineData(true, false, false, false, true)]
    [InlineData(false, false, false, false, false)]
    [InlineData(true, true, false, false, false)]
    [InlineData(true, false, true, false, false)]
    [InlineData(true, false, false, true, false)]
    public void FinishRequiresUnchangedContextAndAuthorization(bool authorized, bool changedValue, bool changedScale, bool cancelled, bool expected)
    {
        var scale = new KnobScale(); var geometry = new KnobGeometry(0, 90);
        var gesture = new KnobRotationGesture(scale, geometry, 0, 0);
        gesture.Update(45);
        if (cancelled) gesture.Cancel();
        var result = gesture.Finish(changedValue ? 1 : 0, changedScale ? new KnobScale() : scale, geometry, authorized);
        if (expected) Assert.Equal(50d, result); else Assert.Null(result);
        Assert.Null(gesture.Finish(0, scale, geometry, true));
    }
}
