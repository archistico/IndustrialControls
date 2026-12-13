using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12A2RadialGaugeBandsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    public void AllOptionalThresholdCombinationsAgreeWithGaugeStatus(int mask)
    {
        var cl = (mask & 1) != 0 ? 20d : double.NaN;
        var ch = (mask & 2) != 0 ? 80d : double.NaN;
        var wl = (mask & 4) != 0 ? 10d : double.NaN;
        var wh = (mask & 8) != 0 ? 90d : double.NaN;
        Verify(0, 100, cl, ch, wl, wh);
    }

    [Theory]
    [InlineData(20, 80, 30, 70)] // warning masks caution
    [InlineData(70, 30, 10, 90)] // overlapping caution
    [InlineData(20, 80, 60, 40)] // overlapping warning
    [InlineData(20, 80, 20, 80)] // coincident limits
    [InlineData(-20, 120, -10, 110)] // thresholds outside scale
    [InlineData(120, -20, double.NaN, double.NaN)] // caution throughout
    [InlineData(double.NaN, double.NaN, double.PositiveInfinity, double.NaN)]
    [InlineData(double.NaN, double.NaN, double.NaN, double.NegativeInfinity)]
    [InlineData(double.NaN, double.NaN, 0, 100)] // zero-width warning at endpoints
    public void EdgeCasesRetainWarningPrecedenceAndScaleCoverage(double cl, double ch, double wl, double wh) =>
        Verify(0, 100, cl, ch, wl, wh);

    [Fact]
    public void AsymmetricEngineeringScaleUsesActualThresholdPositions() =>
        Verify(-20, 100, -5, 65, -10, 90);

    [Fact]
    public void OnlyWarningHighProducesRedWithoutYellow()
    {
        var dial = new RadialGaugeDial { WarningHigh = 90 };
        Assert.Equal(new[] { new GaugeOperatingBand(0, 90, GaugeStatus.Normal),
            new GaugeOperatingBand(90, 100, GaugeStatus.Warning) }, dial.GetOperatingBands().ToArray());
    }

    [Fact]
    public void OnlyCautionHighProducesYellowWithoutRed()
    {
        var dial = new RadialGaugeDial { CautionHigh = 80 };
        Assert.Equal(new[] { new GaugeOperatingBand(0, 80, GaugeStatus.Normal),
            new GaugeOperatingBand(80, 100, GaugeStatus.Caution) }, dial.GetOperatingBands().ToArray());
    }

    [Theory]
    [InlineData(100, 0)]
    [InlineData(100, 100)]
    [InlineData(0, double.PositiveInfinity)]
    [InlineData(double.NaN, 100)]
    public void InvalidScaleHasNoBands(double minimum, double maximum)
    {
        Assert.Empty(new RadialGaugeDial { Minimum = minimum, Maximum = maximum }.GetOperatingBands());
        Assert.Equal(GaugeStatus.Unavailable, new RadialGauge { Minimum = minimum, Maximum = maximum }.Status);
    }

    [Fact]
    public void AvailabilityAndOutOfRangeRemainIndependentOfThresholds()
    {
        var gauge = new RadialGauge { WarningHigh = 90, Value = 110 };
        Assert.Equal(GaugeStatus.OutOfRange, gauge.Status);
        gauge.IsAvailable = false;
        Assert.Equal(GaugeStatus.Unavailable, gauge.Status);
        gauge.IsAvailable = true;
        gauge.Value = double.NaN;
        Assert.Equal(GaugeStatus.Unavailable, gauge.Status);
    }

    private static void Verify(double min, double max, double cl, double ch, double wl, double wh)
    {
        var gauge = new RadialGauge { Minimum = min, Maximum = max,
            CautionLow = cl, CautionHigh = ch, WarningLow = wl, WarningHigh = wh };
        var dial = new RadialGaugeDial { Minimum = min, Maximum = max,
            CautionLow = cl, CautionHigh = ch, WarningLow = wl, WarningHigh = wh };
        var bands = dial.GetOperatingBands();
        Assert.NotEmpty(bands);
        Assert.Equal(min, bands[0].From);
        Assert.Equal(max, bands[^1].To);
        for (var i = 0; i < bands.Count; i++)
        {
            var band = bands[i];
            Assert.True(band.To > band.From);
            if (i > 0)
            {
                Assert.Equal(bands[i - 1].To, band.From);
                Assert.NotEqual(bands[i - 1].Status, band.Status);
            }
        }
        // Independent expected semantics (NaN comparisons are false).
        GaugeStatus Expected(double v) => v <= wl || v >= wh ? GaugeStatus.Warning :
            v <= cl || v >= ch ? GaugeStatus.Caution : GaugeStatus.Normal;
        for (var i = 0; i <= 240; i++)
        {
            var v = min + (max - min) * i / 240;
            gauge.Value = v;
            Assert.Equal(Expected(v), gauge.Status);
            if (v == min || v == max || v == cl || v == ch || v == wl || v == wh)
                continue; // Equality belongs to the point status, not an angular interval.
            var band = Assert.Single(bands, b => b.From < v && v < b.To);
            Assert.Equal(gauge.Status, band.Status);
        }
        foreach (var boundary in new[] { min, max, cl, ch, wl, wh })
        {
            if (!double.IsFinite(boundary) || boundary < min || boundary > max)
                continue;
            gauge.Value = boundary;
            Assert.Equal(Expected(boundary), gauge.Status);
        }
        foreach (var band in bands)
            Assert.Equal(Expected(band.From + (band.To - band.From) / 2), band.Status);
    }
}
