using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class CompactRockerSwitchTests
{
    private static CompactRockerDial Dial(Control owner) =>
        Assert.Single(owner.GetVisualDescendants().OfType<CompactRockerDial>());

    [Theory]
    [InlineData(true, false, false, false, "Green")]
    [InlineData(true, false, false, true, "Green")]
    [InlineData(false, false, false, false, "Unlit")]
    [InlineData(false, false, false, true, "Red")]
    [InlineData(true, true, false, true, "Yellow")]
    [InlineData(false, true, false, true, "Yellow")]
    [InlineData(null, false, false, true, "Yellow")]
    [InlineData(null, true, true, false, "Red")]
    [InlineData(true, false, true, false, "Red")]
    [InlineData(false, false, true, true, "Red")]
    public Task LightFollowsStatePrecedence(bool? isChecked, bool interlocked, bool faulted, bool redWhenOff, string light) =>
        InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var rocker = new IndustrialRockerSwitch { Title = "PUMP", IsChecked = isChecked, IsInterlocked = interlocked,
            IsFaulted = faulted, ShowRedWhenOff = redWhenOff };
        rocker.Classes.Add("compact");
        host.Children.Add(rocker); window.UpdateLayout();
        var dial = Dial(rocker);
        Assert.Equal(light, dial.Light.ToString());
        // Only a fault blinks, so a red OFF lens stays distinct from it.
        Assert.Equal(faulted, dial.IsBlinking);
        Assert.Empty(rocker.GetVisualDescendants().OfType<LedMatrixDial>());
        Assert.True(rocker.Bounds.Width <= 120 && rocker.Bounds.Height <= 135);
        Assert.Equal(interlocked || faulted ? rocker.StatusText : isChecked is null ? rocker.StateText : null, ToolTip.GetTip(rocker));
    });

    [Fact]
    public Task FaultKeepsPositionReasonAndCommandAndStopsBlinkingWhenRemoved() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var rocker = new IndustrialRockerSwitch { Title = "PUMP", IsChecked = true, IsFaulted = true, FaultReason = "OVERLOAD" };
        rocker.Classes.Add("compact");
        host.Children.Add(rocker); window.UpdateLayout();
        var dial = Dial(rocker);
        Assert.True(dial.IsOn);
        Assert.Equal("FAULT — OVERLOAD", rocker.StatusText);
        Assert.Contains("FAULT — OVERLOAD", AutomationProperties.GetHelpText(rocker));
        Assert.True(rocker.TryToggle());
        Assert.False(dial.IsOn);
        rocker.InterlockReason = "BLOCKED"; rocker.IsInterlocked = true;
        Assert.Equal("FAULT — OVERLOAD / INTERLOCK — BLOCKED", rocker.StatusText);
        Assert.False(rocker.TryToggle());
        host.Children.Remove(rocker);
        Assert.False(dial.IsBlinking);
        host.Children.Add(rocker); window.UpdateLayout();
        Assert.True(dial.IsBlinking);
        rocker.FaultReason = ""; rocker.IsInterlocked = false;
        Assert.Equal("FAULT", rocker.StatusText);
        rocker.IsFaulted = false;
        Assert.False(dial.IsBlinking);
        Assert.Equal("SWITCHING AVAILABLE", rocker.StatusText);
    });
}
