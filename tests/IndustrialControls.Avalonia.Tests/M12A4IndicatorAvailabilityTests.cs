using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A4IndicatorAvailabilityTests
{
    [Fact]
    public void UnconfiguredIndicatorsAreUnknown()
    {
        var interlock = new InterlockIndicator();
        Assert.Null(interlock.IsAvailable);
        Assert.Equal(-1, interlock.SatisfiedPermissiveCount);
        Assert.Equal(-1, interlock.RequiredPermissiveCount);
        Assert.False(interlock.IsPermitted);
        Assert.Equal("UNKNOWN", interlock.StatusText);
        Assert.Equal("— / —", interlock.CountText);
        Assert.Equal(IndustrialLampState.Unavailable, interlock.LampState);
        var signal = new SignalQualityIndicator();
        Assert.Equal(SignalQuality.Unavailable, signal.Quality);
        Assert.Equal("UNAVAILABLE", signal.QualityText);
    }

    [Theory]
    [InlineData(-1, 4, null, false, "UNKNOWN")]
    [InlineData(4, -1, true, false, "UNKNOWN")]
    [InlineData(5, 3, true, false, "UNKNOWN")]
    [InlineData(0, 0, null, false, "UNKNOWN")]
    [InlineData(0, 0, true, false, "PERMITTED")]
    [InlineData(0, 0, true, true, "INTERLOCKED")]
    [InlineData(4, 4, false, false, "UNKNOWN")]
    [InlineData(4, 4, null, false, "PERMITTED")]
    [InlineData(2, 4, null, false, "INTERLOCKED")]
    [InlineData(0, 4, true, false, "INTERLOCKED")]
    [InlineData(4, 4, true, true, "INTERLOCKED")]
    public void CountAndAvailabilityTruthTable(int satisfied, int required,
        bool? available, bool interlocked, string expected)
    {
        var control = new InterlockIndicator
        {
            IsAvailable = available, IsInterlocked = interlocked,
            SatisfiedPermissiveCount = satisfied, RequiredPermissiveCount = required
        };
        Assert.Equal(expected, control.StatusText);
        Assert.Equal(expected == "PERMITTED", control.IsPermitted);
        Assert.Equal(expected == "UNKNOWN" ? "— / —" : $"{satisfied} / {required}", control.CountText);
        Assert.Equal(expected == "UNKNOWN" ? IndustrialLampState.Unavailable : IndustrialLampState.Normal, control.LampState);
    }

    [Fact]
    public Task TemplateAndReasonFollowAvailabilityWithoutChangingHostData() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var control = new InterlockIndicator { RequiredPermissiveCount = 4, SatisfiedPermissiveCount = 2, Reason = "PUMP TRIP" };
        host.Children.Add(control);
        window.UpdateLayout();
        var lamp = Assert.Single(control.GetVisualDescendants().OfType<IndustrialLamp>());
        Assert.Equal("PUMP TRIP", control.DisplayReason);
        Assert.Equal(IndustrialLampState.Normal, lamp.State);
        control.SatisfiedPermissiveCount = 4;
        Assert.True(control.IsPermitted);
        Assert.Equal("ALL PERMISSIVES SATISFIED", control.DisplayReason);
        Assert.Equal("PUMP TRIP", control.Reason);
        control.IsAvailable = false;
        window.UpdateLayout();
        Assert.False(control.IsPermitted);
        Assert.Equal("DATA UNAVAILABLE", control.DisplayReason);
        Assert.Equal(IndustrialLampState.Unavailable, lamp.State);
        Assert.Equal(4, control.SatisfiedPermissiveCount);
        Assert.Equal(4, control.RequiredPermissiveCount);
        Assert.Contains(control.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "DATA UNAVAILABLE");
        Assert.DoesNotContain(control.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "PUMP TRIP");
        control.IsAvailable = true;
        window.UpdateLayout();
        Assert.True(control.IsPermitted);
        Assert.Equal(IndustrialLampState.Normal, lamp.State);
        control.SatisfiedPermissiveCount = 5;
        Assert.Equal("INVALID PERMISSIVE COUNTS", control.DisplayReason);
        Assert.False(control.IsPermitted);
        control.SatisfiedPermissiveCount = 2;
        Assert.Equal("PUMP TRIP", control.DisplayReason);
    });

    [Fact]
    public void InvalidSignalQualityNeverShowsGood()
    {
        var control = new SignalQualityIndicator { Quality = SignalQuality.Good };
        Assert.Equal("GOOD", control.QualityText);
        control.Quality = (SignalQuality)999;
        Assert.Equal("UNAVAILABLE", control.QualityText);
        Assert.Equal(Color.Parse("#7B7F80"), Assert.IsType<SolidColorBrush>(control.QualityBrush).Color);
        control.Quality = SignalQuality.Good;
        Assert.Equal("GOOD", control.QualityText);
    }
}
