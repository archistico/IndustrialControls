using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class OperatorAuditTests
{
    [Theory]
    [InlineData(MouseButton.Left, false)]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Middle, false)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Left, false, RawInputModifiers.RightMouseButton)]
    [InlineData(MouseButton.Left, false, RawInputModifiers.MiddleMouseButton)]
    public Task OnlyLeftClickOperatesUnlockedControls(MouseButton button, bool locked,
        RawInputModifiers held = RawInputModifiers.None) =>
        InWindow((window, host) =>
        {
            window.Styles.Add(new IndustrialControlsTheme());
            var knob = new RotaryKnob { IsInterlocked = locked, Value = 10 };
            var selector = new SelectorSwitch { IsInterlocked = locked, PositionCount = 3 };
            foreach (Control control in new Control[] { knob, selector })
            {
                host.Children.Add(control);
                window.UpdateLayout();
                var point = control.TranslatePoint(new Point(control.Bounds.Width * .65, control.Bounds.Height * .5), window)!.Value;
                window.MouseDown(point, button, held);
                window.MouseUp(point, button, RawInputModifiers.None);
                host.Children.Clear();
            }
            var operates = button == MouseButton.Left && !locked && held == RawInputModifiers.None;
            if (operates) Assert.True(knob.Value > 10);
            else Assert.Equal(10, knob.Value);
            Assert.Equal(operates ? 1 : 0, selector.Position);
        });

    [Theory]
    [InlineData("LOWER||RAISE", 1, "")]
    [InlineData("LOWER|  | RAISE ", 2, "RAISE")]
    [InlineData("|AUTO|", 0, "")]
    [InlineData("|AUTO|", 2, "")]
    public Task ExplicitBlanksKeepTheirSlots(string labels, int position, string expected) =>
        InWindow((_, _) =>
        {
            var selector = new SelectorSwitch { PositionCount = 3, PositionLabels = labels, Position = position };
            Assert.Equal(expected, selector.SelectedLabel);
            Assert.Equal(expected, SelectorSwitchDial.ParseLabels(labels)[position]);
        });

    [Fact]
    public Task SpringReturnPreservesBlankCenter() => InWindow((_, _) =>
    {
        var spring = new SpringReturnSwitch { LeftCaption = "LOWER", CenterCaption = "", RightCaption = "RAISE" };
        Assert.Equal(new[] { "LOWER", "", "RAISE" }, SelectorSwitchDial.ParseLabels(spring.PositionLabels));
    });

    [Fact]
    public Task DiagramOmitsClearedAlarmFromHelp() => InWindow((window, host) =>
    {
        var doc = new DiagramDocument();
        var node = new DiagramNode("a") { Label = "Pump", AlarmSeverity = DiagramAlarmSeverity.Warning, AlarmText = "HIGH" };
        doc.Nodes.Add(node);
        var diagram = new IndustrialDiagram { Document = doc };
        host.Children.Add(diagram);
        window.UpdateLayout();
        Assert.True(diagram.SelectElement("a"));
        Assert.Contains("Warning; UNACK; HIGH", AutomationProperties.GetHelpText(diagram));
        node.AlarmSeverity = DiagramAlarmSeverity.None;
        var help = AutomationProperties.GetHelpText(diagram);
        Assert.Contains("Pump", help);
        Assert.DoesNotContain("ACK", help);
        Assert.DoesNotContain("HIGH", help);
    });

    [Fact]
    public Task CompactTooltipFollowsLockAndRespectsHost() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var button = new IlluminatedPushButton { Content = "START", InterlockReason = "Door open" };
        button.Classes.Add("compact");
        host.Children.Add(button);
        window.UpdateLayout();
        Assert.Null(ToolTip.GetTip(button));
        button.IsInterlocked = true;
        Assert.Equal(button.StatusText, ToolTip.GetTip(button));
        button.InterlockReason = "Low pressure";
        Assert.Contains("Low pressure", Assert.IsType<string>(ToolTip.GetTip(button)));
        Assert.Contains("Low pressure", AutomationProperties.GetHelpText(button));
        button.IsInterlocked = false;
        Assert.Null(ToolTip.GetTip(button));
        ToolTip.SetTip(button, "Host");
        button.IsInterlocked = true;
        Assert.Equal("Host", ToolTip.GetTip(button));
    });
}
