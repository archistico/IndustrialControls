using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4APaletteTests
{
    private static Color ColorOf(IBrush brush) => Assert.IsAssignableFrom<ISolidColorBrush>(brush).Color;

    [Theory]
    [InlineData(50, true, GaugeStatus.Normal, "#58D46C")]
    [InlineData(75, true, GaugeStatus.Caution, "#F2DD4B")]
    [InlineData(90, true, GaugeStatus.Warning, "#F14C4C")]
    [InlineData(110, true, GaugeStatus.OutOfRange, "#D04ADF")]
    [InlineData(50, false, GaugeStatus.Unavailable, "#7B7F80")]
    public void GaugeColorsAreUnchanged(double value, bool available, GaugeStatus status, string hex)
    {
        GaugeBase[] gauges = [new DigitalGauge(), new LinearGauge(), new RadialGauge()];
        foreach (var gauge in gauges)
        {
            gauge.Minimum = 0;
            gauge.Maximum = 100;
            gauge.CautionHigh = 70;
            gauge.WarningHigh = 85;
            gauge.Value = value;
            gauge.IsAvailable = available;
            Assert.Equal(status, gauge.Status);
            Assert.IsAssignableFrom<IImmutableBrush>(gauge.StatusBrush);
            Assert.Equal(Color.Parse(hex), ColorOf(gauge.StatusBrush));
        }
    }

    [Theory]
    [InlineData(AlarmPriority.Advisory, "#57A8E8")]
    [InlineData(AlarmPriority.Caution, "#F2DD4B")]
    [InlineData(AlarmPriority.Warning, "#FFB238")]
    [InlineData(AlarmPriority.Critical, "#F14C4C")]
    public void AlarmPriorityColorsAreUnchanged(AlarmPriority priority, string hex)
    {
        var legacy = new AlarmAnnunciator { Priority = priority };
        var backlit = new BacklitAlarmIndicator { Priority = priority };
        Assert.Equal(Color.Parse(hex), legacy.PriorityColor);
        Assert.IsAssignableFrom<IImmutableBrush>(legacy.PriorityBrush);
        Assert.Equal(Color.Parse(hex), ColorOf(legacy.PriorityBrush));
        Assert.Equal(Color.Parse(hex), ColorOf(backlit.DisplayBrush));
    }

    [Theory]
    [InlineData(SignalQuality.Good, "#58D46C")]
    [InlineData(SignalQuality.Uncertain, "#E3C83B")]
    [InlineData(SignalQuality.Bad, "#F14C4C")]
    [InlineData(SignalQuality.Unavailable, "#7B7F80")]
    public void QualityColorsAreUnchanged(SignalQuality quality, string hex)
    {
        var indicator = new SignalQualityIndicator { Quality = quality };
        Assert.Equal(Color.Parse(hex), ColorOf(indicator.QualityBrush));
    }

    [Theory]
    [InlineData(-1, -1, "#7B7F80")]
    [InlineData(2, 2, "#58D46C")]
    [InlineData(1, 2, "#F14C4C")]
    public void InterlockColorsAreUnchanged(int satisfied, int required, string hex)
    {
        var indicator = new InterlockIndicator { RequiredPermissiveCount = required, SatisfiedPermissiveCount = satisfied };
        Assert.Equal(Color.Parse(hex), ColorOf(indicator.StatusBrush));
    }

    [Theory]
    [InlineData(true, "#58D46C")]
    [InlineData(false, "#F14C4C")]
    public void ScreenColorsAreUnchanged(bool online, string hex)
    {
        var screen = new IndustrialScreen { IsOnline = online };
        Assert.Equal(Color.Parse(hex), ColorOf(screen.StatusBrush));
    }

    [Fact]
    public void SemanticAmbersAndYellowRemainDistinct()
    {
        Assert.Equal(Color.Parse("#FFB238"), Industrial90Palette.AlarmAmber);
        Assert.Equal(Color.Parse("#E3C83B"), Industrial90Palette.SignalAmber);
        Assert.Equal(Color.Parse("#F2DD4B"), Industrial90Palette.Yellow);
    }
}
