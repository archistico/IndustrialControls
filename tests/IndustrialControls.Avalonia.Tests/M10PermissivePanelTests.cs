using System.Xml.Linq;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10PermissivePanelTests
{
    private static PermissiveCondition Condition(string id, bool? value, SignalQuality quality = SignalQuality.Good, bool required = true, bool bypass = false, PermissivePhase phase = PermissivePhase.Startup) =>
        new(id, id, phase, value, quality, required, bypass);
    private static PermissivePanel Panel(params PermissiveCondition[] rows) => new() { Data = new PermissiveSnapshot(rows) };

    [Theory]
    [InlineData(true, SignalQuality.Good, false, PermissiveConditionState.Satisfied)]
    [InlineData(false, SignalQuality.Good, false, PermissiveConditionState.Blocked)]
    [InlineData(null, SignalQuality.Good, false, PermissiveConditionState.Unknown)]
    [InlineData(true, SignalQuality.Uncertain, false, PermissiveConditionState.Unknown)]
    [InlineData(false, SignalQuality.Bad, false, PermissiveConditionState.Unknown)]
    [InlineData(true, SignalQuality.Unavailable, false, PermissiveConditionState.Unknown)]
    [InlineData(false, SignalQuality.Good, true, PermissiveConditionState.Bypassed)]
    [InlineData(true, SignalQuality.Good, true, PermissiveConditionState.Bypassed)]
    [InlineData(false, SignalQuality.Bad, true, PermissiveConditionState.Unknown)]
    [InlineData(null, SignalQuality.Good, true, PermissiveConditionState.Unknown)]
    public void ResolveSeparatesQualityFromRawState(bool? value, SignalQuality quality, bool bypass, PermissiveConditionState expected)
    {
        var condition = Condition("C", value, quality, bypass: bypass);
        var panel = Panel(condition);
        Assert.Equal(expected, panel.Rows[0].State);
        Assert.Equal(condition, panel.Rows[0].Condition);
    }

    [Fact]
    public void EmptyAndAdvisoryOnlyAreNotGreen()
    {
        var panel = new PermissivePanel();
        Assert.Equal(PermissiveSummaryState.NoRequiredConditions, panel.Summary.State);
        Assert.Equal(LedDisplayColor.Red, panel.SummaryColor);
        panel.Data = new PermissiveSnapshot(new[] { Condition("ADVISORY", true, required: false) });
        Assert.Equal(PermissiveSummaryState.NoRequiredConditions, panel.Summary.State);
        Assert.Single(panel.Rows);
    }

    [Fact]
    public void BlockedHasPriorityButAllCountsArePreserved()
    {
        var panel = Panel(Condition("A", true), Condition("B", false), Condition("C", null), Condition("D", false, bypass: true), Condition("E", false, required: false));
        Assert.Equal(new PermissiveSummary(4, 1, 1, 1, 1, PermissiveSummaryState.Blocked), panel.Summary);
        Assert.Equal(LedDisplayColor.Red, panel.SummaryColor);
    }

    [Fact]
    public void UnknownHasPriorityOverReportedBypass()
    {
        var panel = Panel(Condition("A", null), Condition("B", false, bypass: true));
        Assert.Equal(PermissiveSummaryState.Unknown, panel.Summary.State);
        Assert.Equal(LedDisplayColor.Red, panel.SummaryColor);
    }

    [Fact]
    public void BypassIsNotCountedAsSatisfied()
    {
        var panel = Panel(Condition("A", true), Condition("B", false, bypass: true));
        Assert.Equal(new PermissiveSummary(2, 1, 0, 0, 1, PermissiveSummaryState.Bypassed), panel.Summary);
        Assert.Equal(LedDisplayColor.Amber, panel.SummaryColor);
    }

    [Fact]
    public void GreenOnlyWhenAllRequiredObservationsAreSatisfied()
    {
        var panel = Panel(Condition("A", true), Condition("B", false, required: false));
        Assert.Equal(PermissiveSummaryState.Satisfied, panel.Summary.State);
        Assert.Equal(LedDisplayColor.Green, panel.SummaryColor);
        Assert.Equal(1, panel.Summary.RequiredCount);
    }

    [Theory]
    [InlineData(PermissiveFilter.All, 4)]
    [InlineData(PermissiveFilter.Attention, 3)]
    [InlineData(PermissiveFilter.RequiredOnly, 3)]
    public void FilterNeverChangesAggregate(PermissiveFilter filter, int visible)
    {
        var panel = Panel(Condition("A", true), Condition("B", false), Condition("C", null), Condition("D", false, required: false));
        var before = panel.Summary;
        panel.Filter = filter;
        Assert.Equal(before, panel.Summary);
        Assert.Equal(visible, panel.Rows.Count);
        Assert.Contains("B", AutomationProperties.GetHelpText(panel) ?? string.Empty);
    }

    [Fact]
    public void PhaseIsIndependentAndSnapshotIsNotMutated()
    {
        var panel = Panel(Condition("START", false), Condition("RUN", true, phase: PermissivePhase.Running));
        var snapshot = panel.Data;
        Assert.Equal(PermissiveSummaryState.Blocked, panel.Summary.State);
        panel.Phase = PermissivePhase.Running;
        Assert.Equal(PermissiveSummaryState.Satisfied, panel.Summary.State);
        Assert.Equal("RUN", Assert.Single(panel.Rows).Condition.Id);
        Assert.Same(snapshot, panel.Data);
    }

    [Fact]
    public void SnapshotsCopySourceAndReplaceAtomically()
    {
        var array = new[] { Condition("A", false) };
        var panel = Panel(array);
        var previous = panel.Data;
        array[0] = Condition("A", true);
        Assert.False(previous.Conditions[0].IsSatisfied ?? true);
        Assert.Equal(PermissiveSummaryState.Blocked, panel.Summary.State);
        panel.Data = new PermissiveSnapshot(array);
        Assert.Equal(PermissiveSummaryState.Satisfied, panel.Summary.State);
    }

    [Fact]
    public void RejectsDuplicateIdsAndInvalidEnums()
    {
        Assert.Throws<ArgumentException>(() => new PermissiveSnapshot(new[] { Condition("A", true), Condition("A", false) }));
        Assert.Throws<ArgumentException>(() => new PermissiveSnapshot(new[] { Condition("A", true, (SignalQuality)99) }));
        Assert.Throws<ArgumentException>(() => new PermissiveSnapshot(new[] { Condition("A", true, phase: (PermissivePhase)99) }));
        Assert.Throws<ArgumentException>(() => new PermissiveSnapshot(new[] { Condition(" ", true) }));
    }

    [Fact]
    public void CapacityIsExplicit()
    {
        var rows = Enumerable.Range(0, 257).Select(i => Condition(i.ToString(), true)).ToArray();
        Assert.Equal(256, new PermissiveSnapshot(rows.Take(256)).Conditions.Count);
        Assert.Throws<ArgumentException>(() => new PermissiveSnapshot(rows));
    }

    [Fact]
    public void ReadOnlyPanelHasFullAccessibleDiagnosticsEvenWhenFiltered()
    {
        var panel = Panel(new PermissiveCondition("ID_A", "OIL PRESSURE", PermissivePhase.Startup, true, Description: "Oil supply"), Condition("B", false));
        panel.Filter = PermissiveFilter.Attention;
        Assert.False(panel.Focusable);
        Assert.Single(panel.Rows);
        Assert.Contains("OIL PRESSURE", AutomationProperties.GetHelpText(panel) ?? string.Empty);
        Assert.Contains("Oil supply", AutomationProperties.GetHelpText(panel) ?? string.Empty);
    }
    [Fact]
    public void ThemeUsesRealLedMatrixAndDemoCoversThreePanels()
    {
        var theme = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var block = Assert.Single(theme.Descendants(), x => x.Name.LocalName == "ControlTheme" &&
            (string?)x.Attribute("TargetType") == "controls:PermissivePanel");
        var readout = Assert.Single(block.Descendants(), x => x.Name.LocalName == "LedMatrixDisplay");
        Assert.Equal("{TemplateBinding SummaryText}", (string?)readout.Attribute("Text"));
        Assert.Equal("{TemplateBinding SummaryColor}", (string?)readout.Attribute("LedColor"));
        Assert.Equal(3, demo.Descendants().Count(x => x.Name.LocalName == "PermissivePanel"));
    }
}
