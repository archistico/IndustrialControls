using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class InvalidInstrumentReadingTests
{
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    public void NonFiniteMeasurementsAreUnavailableAndRecover(double value)
    {
        GaugeBase[] gauges = [new LinearGauge(), new DigitalGauge(), new RadialGauge(), new DeviationGauge()];
        foreach (var gauge in gauges)
        {
            gauge.Value = value;
            Assert.Equal(value, gauge.Value);
            AssertUnavailable(gauge);
            gauge.Value = 25;
            Assert.Equal(GaugeStatus.Normal, gauge.Status);
            Assert.Equal("25.0", gauge.FormattedValue);
        }
    }

    [Theory]
    [InlineData(20, 20)]
    [InlineData(30, 20)]
    [InlineData(double.NaN, 20)]
    [InlineData(0, double.PositiveInfinity)]
    [InlineData(double.MinValue, double.MaxValue)]
    public void InvalidScaleCannotProduceANormalReading(double min, double max)
    {
        var gauge = new RadialGauge { Value = 20, Minimum = min, Maximum = max };
        AssertUnavailable(gauge);
        var deviation = new DeviationGauge { Value = 20, Minimum = min, Maximum = max };
        AssertUnavailable(deviation);
        deviation.Minimum = 0;
        deviation.Maximum = 100;
        Assert.Equal("+20.0", deviation.FormattedDeviation);
        var knob = new RotaryKnob { Value = 20, Minimum = min, Maximum = max };
        Assert.False(knob.TrySetValue(30));
        Assert.True(double.IsFinite(knob.IndicatorAngle));
        Assert.Equal("INVALID SCALE", knob.StatusText);
    }

    [Fact]
    public void NonFiniteDeviationCannotBeMaskedByDeadband()
    {
        var gauge = new DeviationGauge { Value = double.MaxValue, Setpoint = double.MinValue };
        AssertUnavailable(gauge);
        gauge.Setpoint = double.NaN;
        AssertUnavailable(gauge);
        gauge.Setpoint = double.MaxValue;
        Assert.Equal(GaugeStatus.Normal, gauge.Status);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    public void KnobRejectsNonFiniteOperatorRequests(double invalid)
    {
        var knob = new RotaryKnob { Value = 50 };
        Assert.False(knob.TrySetValue(invalid));
        Assert.Equal(50, knob.Value);
        Assert.Equal(0, knob.IndicatorAngle);
        knob.Value = invalid;
        Assert.True(double.IsFinite(knob.IndicatorAngle));
        Assert.Equal("—", knob.FormattedValue);
        Assert.True(knob.TrySetValue(25));
        Assert.Equal("25.0", knob.FormattedValue);
    }

    private static void AssertUnavailable(GaugeBase gauge)
    {
        Assert.Equal(GaugeStatus.Unavailable, gauge.Status);
        Assert.Equal("—", gauge.FormattedValue);
        Assert.Equal(0, gauge.NormalizedValue);
        Assert.Equal(0, gauge.Percentage);
        if (gauge is RadialGauge radial)
            Assert.True(double.IsFinite(radial.NeedleAngle));
        if (gauge is DeviationGauge deviation)
            Assert.Equal("—", deviation.FormattedDeviation);
        gauge.Title = "Pressure";
        Assert.Contains("Unavailable", AutomationProperties.GetHelpText(gauge));
    }
}
