using Avalonia.Automation;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9IndustrialSwitchTests
{
    [Fact]
    public void DefaultIsMaintainedOffAndAvailable()
    {
        var control = new IndustrialSwitch();
        Assert.Equal(IndustrialSwitchPosition.Off, control.Position);
        Assert.Equal(2, control.PositionCount);
        Assert.True(control.CanSelectPosition);
        Assert.False(control.CanMoveGuard);
        Assert.False(control.HasCenterPosition);
    }

    [Theory]
    [InlineData(2, IndustrialSwitchPosition.Off, true)]
    [InlineData(2, IndustrialSwitchPosition.Center, false)]
    [InlineData(2, IndustrialSwitchPosition.On, true)]
    [InlineData(3, IndustrialSwitchPosition.Off, true)]
    [InlineData(3, IndustrialSwitchPosition.Center, true)]
    [InlineData(3, IndustrialSwitchPosition.On, true)]
    [InlineData(3, (IndustrialSwitchPosition)99, false)]
    public void PositionDomain(int count, IndustrialSwitchPosition position, bool valid) =>
        Assert.Equal(valid, IndustrialSwitchModel.IsValid(position, count));

    public static IEnumerable<object[]> GateCases()
    {
        foreach (var enabled in new[] { false, true })
        foreach (var readOnly in new[] { false, true })
        foreach (var interlocked in new[] { false, true })
        foreach (var guard in new[] { false, true })
        foreach (var open in new[] { false, true })
            yield return new object[] { enabled, readOnly, interlocked, guard, open };
    }

    [Theory]
    [MemberData(nameof(GateCases))]
    public void OperatorGateMatrix(bool enabled, bool readOnly, bool interlocked, bool guard, bool open)
    {
        var control = new IndustrialSwitch { IsEnabled = enabled, IsReadOnly = readOnly,
            IsInterlocked = interlocked, HasGuard = guard, IsGuardOpen = open };
        var expected = enabled && !readOnly && !interlocked && (!guard || open);
        var commits = 0;
        control.SelectionCommitted += (_, _) => commits++;
        Assert.Equal(expected, control.CanSelectPosition);
        Assert.Equal(expected, control.TrySelect(IndustrialSwitchPosition.On));
        Assert.Equal(expected ? IndustrialSwitchPosition.On : IndustrialSwitchPosition.Off, control.Position);
        Assert.Equal(expected ? 1 : 0, commits);
        Assert.Equal(enabled && !readOnly && guard, control.CanMoveGuard);
        Assert.Equal(enabled && !readOnly && guard, control.TrySetGuardOpen(!open));
        Assert.Equal(expected ? 1 : 0, commits);
    }

    [Fact]
    public void ThreePositionsRemainStableAndNeverWrap()
    {
        var control = new IndustrialSwitch { PositionCount = 3 };
        Assert.True(control.TrySelectNext());
        Assert.Equal(IndustrialSwitchPosition.Center, control.Position);
        Assert.True(control.TrySelectNext());
        Assert.Equal(IndustrialSwitchPosition.On, control.Position);
        Assert.False(control.TrySelectNext());
        Assert.True(control.TrySelectPrevious());
        Assert.Equal(IndustrialSwitchPosition.Center, control.Position);
        Assert.True(control.TrySelectPrevious());
        Assert.False(control.TrySelectPrevious());
    }

    [Fact]
    public void TwoPositionsSkipCenter()
    {
        var control = new IndustrialSwitch();
        Assert.False(control.TrySelect(IndustrialSwitchPosition.Center));
        Assert.True(control.TrySelectNext());
        Assert.Equal(IndustrialSwitchPosition.On, control.Position);
        Assert.True(control.TrySelectPrevious());
        Assert.Equal(IndustrialSwitchPosition.Off, control.Position);
    }

    [Fact]
    public void GuardDoesNotCommitOrForceOff()
    {
        var control = new IndustrialSwitch { Position = IndustrialSwitchPosition.On, HasGuard = true };
        var commits = 0;
        control.SelectionCommitted += (_, _) => commits++;
        Assert.False(control.TrySelectPrevious());
        Assert.True(control.TrySetGuardOpen(true));
        Assert.True(control.TrySetGuardOpen(false));
        Assert.Equal(IndustrialSwitchPosition.On, control.Position);
        Assert.Equal(0, commits);
    }

    [Fact]
    public void ExternalUpdatesAndLampNeverCommit()
    {
        var control = new IndustrialSwitch { IsInterlocked = true, HasGuard = true, IsReadOnly = true };
        var commits = 0;
        control.SelectionCommitted += (_, _) => commits++;
        control.Position = IndustrialSwitchPosition.On;
        control.IsGuardOpen = true;
        control.ShowLamp = true;
        control.IsLampOn = true;
        Assert.Equal(IndustrialSwitchPosition.On, control.Position);
        Assert.True(control.IsLampOn);
        Assert.Equal("FEEDBACK ON", control.LampText);
        Assert.Equal(0, commits);
        control.Position = IndustrialSwitchPosition.Off;
        Assert.True(control.IsLampOn);
        Assert.Equal(0, commits);
    }

    [Fact]
    public void CommitReportsPreviousAndSelectedExactlyOnce()
    {
        var control = new IndustrialSwitch();
        var commits = new List<IndustrialSwitchSelectionEventArgs>();
        control.SelectionCommitted += (_, args) => commits.Add(args);
        Assert.True(control.TrySelect(IndustrialSwitchPosition.On));
        Assert.False(control.TrySelect(IndustrialSwitchPosition.On));
        var commit = Assert.Single(commits);
        Assert.Equal(IndustrialSwitchPosition.Off, commit.Previous);
        Assert.Equal(IndustrialSwitchPosition.On, commit.Position);
    }

    [Fact]
    public void ConfigurationChangeDoesNotWritePositionAndAllowsRecovery()
    {
        var control = new IndustrialSwitch { PositionCount = 3, Position = IndustrialSwitchPosition.Center };
        var commits = 0;
        control.SelectionCommitted += (_, _) => commits++;
        control.PositionCount = 2;
        Assert.Equal(IndustrialSwitchPosition.Center, control.Position);
        Assert.False(control.IsPositionValid);
        Assert.Equal("INVALID POSITION", control.StateText);
        Assert.Equal(0, commits);
        Assert.True(control.TrySelect(IndustrialSwitchPosition.Off));
        Assert.True(control.IsPositionValid);
        Assert.Equal(1, commits);
    }

    [Fact]
    public void StatusPrecedenceAndAutomation()
    {
        var control = new IndustrialSwitch { Title = "Mode switch", HasGuard = true, IsInterlocked = true, InterlockReason = "AUTO" };
        Assert.Equal("INTERLOCK — AUTO", control.StatusText);
        control.IsReadOnly = true;
        Assert.Equal("READ ONLY", control.StatusText);
        control.IsEnabled = false;
        Assert.Equal("DISABLED", control.StatusText);
        control.IsEnabled = true;
        control.IsReadOnly = false;
        control.IsInterlocked = false;
        Assert.Equal("GUARD CLOSED", control.StatusText);
        Assert.Equal("Mode switch", AutomationProperties.GetName(control));
        Assert.Contains("Guard closed", AutomationProperties.GetHelpText(control) ?? "");
    }

    [Fact]
    public void HostDisabledRejectsOperatorInput()
    {
        var control = new IndustrialSwitch { HasGuard = true, IsGuardOpen = true };
        var parent = new Border { Child = control, IsEnabled = false };
        Assert.False(control.IsEffectivelyEnabled);
        Assert.False(control.TrySelectNext());
        Assert.False(control.TrySetGuardOpen(false));
        parent.IsEnabled = true;
        Assert.True(control.TrySelectNext());
    }

    [Fact]
    public void ThemeUsesNativePositionAndGuardButtons()
    {
        var source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var start = source.IndexOf("<ControlTheme x:Key=\"{x:Type controls:IndustrialSwitch}\"", StringComparison.Ordinal);
        Assert.True(start >= 0);
        var end = source.IndexOf("</ControlTheme>", start, StringComparison.Ordinal);
        Assert.True(end > start);
        var theme = source[start..end];
        foreach (var part in new[] { "PART_Off", "PART_Center", "PART_On", "PART_Guard" })
            Assert.Contains("<Button x:Name=\"" + part + "\"", theme);
        Assert.Contains("IsEnabled=\"{TemplateBinding CanSelectPosition}\"", theme);
        Assert.Contains("IsEnabled=\"{TemplateBinding CanMoveGuard}\"", theme);
        Assert.Contains("IsOn=\"{TemplateBinding IsLampOn}\"", theme);
    }
}
