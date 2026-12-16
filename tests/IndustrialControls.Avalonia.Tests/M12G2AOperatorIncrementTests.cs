using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12G2AOperatorIncrementTests
{
    // G2B: corrected expectations for all nine G2A characterizations.
    // Class name retained so the existing focused gate retains its coverage.
    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, -1, 0)]
    public void ContinuousKnobDecimalEndpoints(double start, int direction, double expected)
    {
        var scale = new KnobScale(0, 1);
        var value = start;
        for (var i = 0; i < 10; i++) value = scale.Step(value, direction, .1, false)!.Value;
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, -1, 0)]
    public void RotaryDecimalEndpoints(double start, int direction, double expected)
    {
        var knob = new RotaryKnob { Minimum = 0, Maximum = 1, Value = start, SmallChange = .1 };
        for (var i = 0; i < 10; i++) Assert.True(direction > 0 ? knob.Increase() : knob.Decrease());
        Assert.Equal(expected, knob.Value);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, -1, 0)]
    public void ManagedSliderDecimalEndpoints(double start, int direction, double expected)
    {
        var gesture = new SliderOperatorGesture(start);
        var range = new SliderOperatorRange(0, 1);
        for (var i = 0; i < 10; i++)
        {
            var current = gesture.Preview;
            var step = IndustrialSliderCommandModel.Step(current, OperatorIncrement.Add(current, direction * .1), 0, 1, false, .1, null);
            gesture.Update(IndustrialSliderCommandModel.Constrain(current, step, range));
        }
        Assert.Equal(start, gesture.Initial);
        Assert.Equal(expected, gesture.Preview);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    public void UniformTickBackwardDoesNotJump(int index)
    {
        // Binary division rounds just above an integer; find the previous
        // actual uniform tick rather than falling back to minimum.
        var current = index * .1;
        Assert.Equal((index - 1) * .1, IndustrialSliderCommandModel.Step(current, current - .01, 0, 1, true, .1, null));
    }

    [Fact]
    public void UniformTickNearDuplicateDoesNotCountAsStep()
    {
        var next = IndustrialSliderCommandModel.Step(.3, .31, 0, 1, true, .1, null);
        Assert.Equal(4 * .1, next);
    }

    [Theory]
    [InlineData(.03, .1, .13)]
    [InlineData(.17, -.1, .07)]
    [InlineData(-.23, .125, -.105)]
    [InlineData(.12345678901234567, .1, .22345678901234567)]
    public void RelativeStepPreservesOffGridOrigin(double start, double delta, double expected)
        => Assert.Equal(expected, OperatorIncrement.Add(start, delta));

    [Theory]
    [InlineData(.03, .1)]
    [InlineData(.17, .01)]
    [InlineData(-.23, .125)]
    public void RepeatedDecimalStepsRoundTrip(double start, double delta)
    {
        var value = start;
        for (var i = 0; i < 100; i++) value = OperatorIncrement.Add(value, delta);
        for (var i = 0; i < 100; i++) value = OperatorIncrement.Add(value, -delta);
        Assert.Equal(start, value);
    }

    [Theory]
    [InlineData(1e-200, 1e-200)]
    [InlineData(1e200, 1e200)]
    [InlineData(1e20, .1)]
    [InlineData(1d, double.Epsilon)]
    [InlineData(double.MaxValue, double.MaxValue)]
    [InlineData(1d, double.PositiveInfinity)]
    public void ExtremeOrUnrepresentableDecimalUsesBinaryFallback(double start, double delta)
        => Assert.Equal(start + delta, OperatorIncrement.Add(start, delta));

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void ExplicitAdjacentTicksRemainDistinct(int direction)
    {
        var lower = .3;
        var upper = Math.BitIncrement(lower);
        var ticks = new[] { .9, upper, .1, lower };
        var current = direction > 0 ? lower : upper;
        var expected = direction > 0 ? upper : lower;
        Assert.Equal(expected, IndustrialSliderCommandModel.Step(current, expected, 0, 1, true, .1, ticks));
        Assert.Equal(new[] { .9, upper, .1, lower }, ticks);
    }

    [Fact]
    public void NonzeroUniformOriginDoesNotProducePhantomTickAtZero()
        => Assert.Equal(-.3 + 4 * .1, IndustrialSliderCommandModel.Step(0, .01, -.3, 1, true, .1, null));

    [Fact]
    public void DenseUniformGridDoesNotMergeRepresentableNeighbors()
    {
        var min = 1d;
        var next = Math.BitIncrement(min);
        var max = Math.BitIncrement(Math.BitIncrement(next));
        Assert.Equal(Math.BitIncrement(next), IndustrialSliderCommandModel.Step(next, Math.BitIncrement(next), min, max, true, next - min, null));
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidFrequencyRetainsClampedRequest(double frequency)
        => Assert.Equal(.31, IndustrialSliderCommandModel.Step(.3, .31, 0, 1, true, frequency, null));

    [Fact]
    public void HugeIndexRangeDoesNotJumpToEndpoint()
        => Assert.Equal(.31, IndustrialSliderCommandModel.Step(.3, .31, 0, 1, true, double.Epsilon, null));

    [Fact]
    public void NonAlignedEndpointRemainsReachable()
        => Assert.Equal(.95, IndustrialSliderCommandModel.Step(.9, .91, 0, .95, true, .1, null));

    [Fact]
    public void DisabledSnapDoesNotEnumerateTicks()
    {
        static IEnumerable<double> Unused() => Enumerable.Range(0, 1).Select<int, double>(_ => throw new InvalidOperationException());
        Assert.Equal(.31, IndustrialSliderCommandModel.Step(.3, .31, 0, 1, false, .1, Unused()));
    }

    // Contracts to preserve during the fix.
    [Theory]
    [InlineData(50, 25, 30)]
    [InlineData(50, 75, 70)]
    public void SliderOperatorLimitsTakePrecedenceOverSnap(double current, double requested, double expected)
    {
        var snapped = IndustrialSliderCommandModel.Snap(requested, 0, 100, true, 25, null);
        Assert.Equal(expected, IndustrialSliderCommandModel.Constrain(current, snapped, new SliderOperatorRange(30, 70)));
    }

    [Theory]
    [InlineData(19L, 1)]
    [InlineData(10L, -1)]
    public void ThumbwheelDoesNotCarryOrWrap(long units, int direction)
    {
        Assert.True(ThumbwheelDomain.TryCreate(2, 0, false, null, null, out var domain));
        Assert.False(domain.TryStepDigit(units, 1, direction, out var next));
        Assert.Equal(units, next);
    }

    [Fact]
    public void ThumbwheelFixedPointRoundTripIsExact()
    {
        Assert.True(ThumbwheelDomain.TryCreate(9, 3, true, null, null, out var domain));
        Assert.True(domain.TryEncode(-123456.789m, out var units));
        Assert.Equal(-123456789L, units);
        Assert.Equal(-123456.789m, domain.Decode(units));
    }

    [Theory]
    [InlineData(1, 50d)]
    [InlineData(-1, 25d)]
    public void KnobDirectionalDetentsDoNotSnapAcquisition(int direction, double expected)
    {
        var scale = new KnobScale(0, 100, 5);
        Assert.False(scale.IsRequestValue(33));
        Assert.Equal(expected, scale.Step(33, direction, .1, false));
        Assert.Equal(.33, scale.FractionOf(33));
    }
}
