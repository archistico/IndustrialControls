using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F5SwitchAlarmReadoutTests
{
    [Theory]
    [InlineData(236)]
    [InlineData(360)]
    public Task MaintainedSwitchReadoutFollowsHostWithoutCommitting(double width) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var control = new IndustrialSwitch { Width = width, PositionCount = 3, CenterCaption = "AUTO", HasGuard = true, ShowLamp = true };
        var commits = 0;
        control.SelectionCommitted += (_, _) => commits++;
        host.Children.Add(control); window.UpdateLayout();
        var mechanical = Assert.Single(control.GetVisualDescendants().OfType<IndustrialSwitchDial>());
        var lamp = Assert.Single(control.GetVisualDescendants().OfType<IndustrialLamp>());
        var state = Part<LedMatrixDial>(control, "PART_MaintainedState");
        var status = Part<LedMatrixDial>(control, "PART_MaintainedStatus");
        void Check()
        {
            window.UpdateLayout();
            Assert.Equal(control.StateText, state.Text);
            Assert.Equal(control.StatusText, status.Text);
            Assert.Equal(control.Position, mechanical.Position);
            Assert.Equal(control.IsLampOn, lamp.IsOn);
            CheckRow(control, state); CheckRow(control, status);
            Assert.True(RectOf(mechanical, control).Bottom <= RectOf(state, control).Top + .5);
            Assert.True(RectOf(state, control).Bottom <= RectOf(status, control).Top + .5);
            Assert.True(RectOf(status, control).Bottom <= RectOf(lamp, control).Top + .5);
        }
        Check();
        control.Position = IndustrialSwitchPosition.Center; control.IsGuardOpen = true; control.IsLampOn = true; Check();
        control.IsInterlocked = true; control.InterlockReason = "PERMISSIVE MISSING"; Check();
        Assert.False(control.TrySelect(IndustrialSwitchPosition.On));
        control.IsInterlocked = false; control.IsReadOnly = true; Check();
        control.IsEnabled = false; Check();
        Assert.Equal(0, commits);
    }, width: 600, height: 900);

    [Fact]
    public Task MaintainedSwitchPreservesUnsupportedHostText() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var control = new IndustrialSwitch { Width = 320, Position = IndustrialSwitchPosition.On,
            OnCaption = "位置", IsInterlocked = true, InterlockReason = "条件" };
        host.Children.Add(control); window.UpdateLayout();
        var stateDial = Part<LedMatrixDial>(control, "PART_MaintainedState");
        var statusDial = Part<LedMatrixDial>(control, "PART_MaintainedStatus");
        var state = Part<TextBlock>(control, "PART_MaintainedStateFallback");
        var status = Part<TextBlock>(control, "PART_MaintainedStatusFallback");
        void Check(bool usesFallback)
        {
            window.UpdateLayout();
            // IsVisible is local; the template hides the matrix's parent Border.
            Assert.Equal(!usesFallback, stateDial.IsEffectivelyVisible);
            Assert.Equal(!usesFallback, statusDial.IsEffectivelyVisible);
            Assert.Equal(usesFallback, state.IsEffectivelyVisible);
            Assert.Equal(usesFallback, status.IsEffectivelyVisible);
            Assert.Equal(control.StateText, state.Text); Assert.Equal(control.StatusText, status.Text);
            Assert.Equal(IndustrialSwitchPosition.On, control.Position);
            if (!usesFallback)
            {
                Assert.Equal(control.StateText, stateDial.Text);
                Assert.Equal(control.StatusText, statusDial.Text);
                CheckRow(control, stateDial); CheckRow(control, statusDial);
            }
        }
        Assert.Equal("位置", control.StateText);
        Assert.Equal("INTERLOCK — 条件", control.StatusText);
        Check(true);
        control.OnCaption = "ON"; control.InterlockReason = "MISSING";
        Check(false);
        control.OnCaption = "位置"; control.InterlockReason = "条件";
        Check(true);
    }, width: 600, height: 700);

    [Theory]
    [InlineData(205)]
    [InlineData(320)]
    public Task LegacyAlarmReadoutPreservesAllSixPhases(double width) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var alarm = new AlarmAnnunciator { Width = width, Text = "STEAM PRESSURE LOW", IsLatched = true };
        host.Children.Add(alarm); window.UpdateLayout();
        var state = Part<LedMatrixDial>(alarm, "PART_AnnunciatorState");
        var label = Assert.Single(alarm.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == alarm.Text);
        var lamps = alarm.GetVisualDescendants().OfType<global::Avalonia.Controls.Shapes.Ellipse>().ToArray();
        Assert.Equal(2, lamps.Length);
        void Check(AlarmIndicatorVisualState phase)
        {
            window.UpdateLayout();
            Assert.Equal(phase, alarm.VisualState);
            Assert.Equal(alarm.StateText, state.Text);
            Assert.Equal(lamps, alarm.GetVisualDescendants().OfType<global::Avalonia.Controls.Shapes.Ellipse>().ToArray());
            Assert.True(RectOf(label, alarm).Bottom <= RectOf(state, alarm).Top + .5);
            Assert.All(lamps, lamp => Assert.True(RectOf(lamp, alarm).Bottom <= RectOf(state, alarm).Top + .5));
            CheckRow(alarm, state);
        }
        Check(AlarmIndicatorVisualState.Clear);
        alarm.Activate(); Check(AlarmIndicatorVisualState.NewAlarm);
        Assert.True(alarm.TryAcknowledge()); Check(AlarmIndicatorVisualState.AcknowledgedActive);
        alarm.Clear(); Check(AlarmIndicatorVisualState.ReadyToReset);
        Assert.True(alarm.TryReset()); Check(AlarmIndicatorVisualState.Clear);
        alarm.Activate(); alarm.Clear(); Check(AlarmIndicatorVisualState.ReturnedUnacknowledged);
        Assert.False(alarm.TryReset());
        alarm.IsEnabled = false; Check(AlarmIndicatorVisualState.Disabled);

        alarm.Height = 160;
        window.UpdateLayout();
        var face = Part<Grid>(alarm, "PART_AnnunciatorFace");
        var bar = Part<Border>(alarm, "PART_PriorityBar");
        Assert.Equal(face.Bounds.Height, bar.Bounds.Height);
        Assert.Equal(0, bar.Bounds.Y);

        alarm.ClearValue(Control.HeightProperty);
        alarm.Classes.Add("compact");
        alarm.IsEnabled = true;
        window.UpdateLayout();
        Assert.False(bar.IsEffectivelyVisible);
        Assert.False(state.IsEffectivelyVisible);
        Assert.True(label.IsEffectivelyVisible);
        Assert.All(lamps, lamp => Assert.True(lamp.IsEffectivelyVisible));
        Assert.True(RectOf(label, alarm).Right <= RectOf(lamps[0], alarm).Left);
        alarm.Classes.Add("lamp-left");
        window.UpdateLayout();
        Assert.True(RectOf(lamps[0], alarm).Right <= RectOf(label, alarm).Left);
        Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, alarm.VisualState);
        Assert.Contains(alarm.GetVisualDescendants().OfType<Border>(), b => Equals(ToolTip.GetTip(b), alarm.StateText));
        alarm.Classes.Remove("compact");
        window.UpdateLayout();
        Assert.True(bar.IsEffectivelyVisible);
        Assert.True(state.IsEffectivelyVisible);
        Assert.True(RectOf(label, alarm).Right <= RectOf(lamps[0], alarm).Left);
    }, width: 600, height: 600);

    [Theory]
    [InlineData(true, 300)]
    [InlineData(false, 420)]
    public Task PidUnitsStayInsideAlignedNumericAndDiagnosticWindows(bool bars, int width) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var pid = new PidFaceplate
        {
            Width = width, ShowBars = bars,
            Data = new(new(65.2), new(70), new(0), new(PidOperatingMode.Manual))
        };
        host.Children.Add(pid);
        Rect? reference = null;
        foreach (var (process, output) in new[] { ("°C", "%"), ("kg/m³", "L/min"), ("", "m³/h") })
        {
            pid.Configuration = new(new(-50, 150), new(0, 100), process, output);
            foreach (var diagnostic in new[] { false, true })
            {
                pid.Digits = diagnostic ? 1 : 6;
                window.UpdateLayout();
                foreach (var name in new[] { "Process", "Setpoint", "Output" })
                {
                    var box = Part<Border>(pid, $"PART_{name}Display");
                    var unit = Part<TextBlock>(box, $"PART_{name}Unit");
                    Assert.Equal(name == "Output" ? output : process, unit.Text);
                    var bounds = RectOf(box, pid);
                    reference ??= bounds;
                    Assert.Equal(reference.Value.X, bounds.X);
                    Assert.Equal(reference.Value.Width, bounds.Width);
                    Assert.True(bounds.Height >= 34);
                    var numeric = Assert.Single(box.GetVisualDescendants().OfType<SevenSegmentDial>());
                    var matrix = Assert.Single(box.GetVisualDescendants().OfType<LedMatrixDial>());
                    Assert.Equal(diagnostic, matrix.IsEffectivelyVisible);
                    Assert.Equal(!diagnostic, numeric.IsEffectivelyVisible);
                    Assert.Equal(diagnostic, unit.IsEffectivelyVisible);
                    Assert.Equal(unit.Text, numeric.Frame().Unit);
                    Assert.False(numeric.IsGaugeReadout);
                    if (!diagnostic)
                    {
                        Assert.Equal(SevenSegmentState.Numeric, numeric.Frame().State);
                        Assert.Equal(2, Grid.GetColumnSpan(numeric));
                        continue;
                    }
                    Assert.Equal(matrix.LedBrush, unit.Foreground);
                    Assert.Equal(12, unit.FontSize);
                    var display = RectOf(matrix, box);
                    var suffix = RectOf(Assert.Single(box.GetVisualDescendants().OfType<Viewbox>()), box);
                    Assert.True(display.Width > 0 && display.Right <= suffix.Left);
                    Assert.InRange(display.Bottom - suffix.Bottom, 0, 3);
                    Assert.True(suffix.Right <= box.Bounds.Width);
                }
            }
        }
    }, width: 640, height: 900);

    [Fact]
    public void R5SwitchesAndBacklitLensKeepTheirPresentationContract()
    {
        var document = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        XElement Theme(string type) => Assert.Single(document.Descendants(), e => e.Name.LocalName == "ControlTheme" &&
            (string?)e.Attribute("TargetType") == "controls:" + type);
        foreach (var type in new[] { "IndustrialToggleSwitch", "IndustrialRockerSwitch", "SpringReturnSwitch" })
        {
            var dials = Theme(type).Descendants().Where(e => e.Name.LocalName == "LedMatrixDial").ToArray();
            Assert.Equal(2, dials.Length);
            Assert.All(dials, d => Assert.Equal("30", (string?)d.Attribute("MinHeight")));
        }
        var backlit = Theme("BacklitAlarmIndicator");
        Assert.DoesNotContain(backlit.Descendants(), e => e.Name.LocalName == "LedMatrixDial");
        Assert.Contains(backlit.Descendants(), e => e.Name.LocalName == "TextBlock" && (string?)e.Attribute("Text") == "{TemplateBinding StateText}");
    }

    private static void CheckRow(Control owner, LedMatrixDial dial)
    {
        Assert.True(dial.IsEffectivelyVisible);
        Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize);
        Assert.Equal(0, dial.CharacterSpacing);
        Assert.True(dial.Bounds.Height >= 29.5);
        var rect = RectOf(dial, owner);
        Assert.True(rect.Width >= 7 * LedMatrixLayout.NominalPitch);
        Assert.True(rect.Left >= -.5 && rect.Right <= owner.Bounds.Width + .5 && rect.Top >= -.5 && rect.Bottom <= owner.Bounds.Height + .5);
        // Verify actual arranged height accommodates the complete wrapped message at the real pitch.
        var capacity = LedMatrixLayout.CreateStandard(LedMatrixLayout.MaximumCells, dial.CharacterSpacing,
            dial.Bounds.Width, dial.Bounds.Height).Cells;
        Assert.True(capacity > 0);
        var remaining = dial.Text.AsSpan().TrimEnd();
        var rows = 1;
        while (remaining.Length > capacity)
        {
            var end = remaining[..(capacity + 1)].LastIndexOf(' ');
            if (end <= 0) end = capacity;
            remaining = remaining[end..].TrimStart(); rows++;
        }
        Assert.True(dial.Bounds.Height + .5 >= 28.8 + (rows - 1) * LedMatrixDial.RowStep);
    }

    private static Rect RectOf(Control child, Control owner) => new(child.TranslatePoint(default, owner)!.Value, child.Bounds.Size);
    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
