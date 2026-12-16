using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12G3AAccessibilityTests
{
    // Mixed groups are checked at root only; their authorized child actions
    // must remain independently reachable (existing Counter/PID regressions).
    [Theory]
    [InlineData("ValveIndicator")]
    [InlineData("LevelMeter")]
    [InlineData("BitFieldIndicator")]
    [InlineData("PermissivePanel")]
    [InlineData("StackLight")]
    [InlineData("EquipmentIndicator")]
    [InlineData("CounterDisplay")]
    [InlineData("PidFaceplate")]
    public Task PassiveOrMixedRootIsNotAKeyboardStop(string type) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        Control control = type switch
        {
            "ValveIndicator" => new ValveIndicator(),
            "LevelMeter" => new LevelMeter(),
            "BitFieldIndicator" => new BitFieldIndicator(),
            "PermissivePanel" => new PermissivePanel(),
            "StackLight" => new StackLight(),
            "EquipmentIndicator" => new EquipmentIndicator(),
            "CounterDisplay" => new CounterDisplay(),
            "PidFaceplate" => new PidFaceplate(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        host.Children.Add(control);
        window.UpdateLayout();
        Assert.False(control.Focusable);
        Assert.False(control.Focus());
        Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(control)));
        Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetHelpText(control)));
    });

    [Theory]
    [InlineData("StateTimeline")]
    [InlineData("AnalysisChart")]
    [InlineData("CrtTerminal")]
    public Task OptInFocusDoesNotChangeHostIdentity(string type) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        Control control = type switch
        {
            "StateTimeline" => new StateTimeline(),
            "AnalysisChart" => new AnalysisChart(),
            "CrtTerminal" => new CrtTerminal(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        AutomationProperties.SetAutomationId(control, "plant.fixed.01");
        host.Children.Add(control);
        window.UpdateLayout();
        void Enable(bool value)
        {
            switch (control)
            {
                case StateTimeline timeline: timeline.IsNavigationEnabled = value; break;
                case AnalysisChart chart: chart.IsNavigationEnabled = value; break;
                case CrtTerminal terminal: terminal.InputEnabled = value; break;
            }
        }
        Assert.False(control.Focusable);
        Enable(true);
        Assert.True(control.Focusable);
        Assert.Equal("plant.fixed.01", AutomationProperties.GetAutomationId(control));
        Enable(false);
        Assert.False(control.Focusable);
        Assert.Equal("plant.fixed.01", AutomationProperties.GetAutomationId(control));
    });

    [Fact]
    public Task MarqueeNameUsesFullMessageAndRestoresLatestAfterHostOverride() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var marquee = new LedMarqueeDisplay { Text = "PUMP 01 FULL MESSAGE" };
        host.Children.Add(marquee);
        window.UpdateLayout();
        Assert.Equal(marquee.Text, AutomationProperties.GetName(marquee));
        AutomationProperties.SetName(marquee, "Host name");
        marquee.Text = "PUMP 02 NEW FULL MESSAGE";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Host name", AutomationProperties.GetName(marquee));
        marquee.ClearValue(AutomationProperties.NameProperty);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(marquee.Text, AutomationProperties.GetName(marquee));
        Assert.False(marquee.Focusable);
    });

    [Fact]
    public Task SevenSegmentHelpRestoresLatestReadoutAfterLocalOverride() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var display = new SevenSegmentDisplay { Text = "STANDBY V", Unit = "V" };
        host.Children.Add(display);
        window.UpdateLayout();
        AutomationProperties.SetHelpText(display, "Host diagnostic");
        display.Text = "+1 V";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Host diagnostic", AutomationProperties.GetHelpText(display));
        display.ClearValue(AutomationProperties.HelpTextProperty);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(display.AccessibleReadout, AutomationProperties.GetHelpText(display));
        Assert.False(display.Focusable);
    });
}
