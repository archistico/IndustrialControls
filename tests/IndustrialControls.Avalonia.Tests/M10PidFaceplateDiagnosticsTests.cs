using System.Xml.Linq;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10PidFaceplateDiagnosticsTests
{
    private static AnalysisChartData History(params string[] ids) => new(ids.Select(id =>
        new AnalysisChannelSource(id, id, id == "OUT" ? "%" : "°C", new MicrosecondSignalSample[] { new(0, 1), new(10, 2) })).ToArray());

    [Fact]
    public void DiagnosticsAreOptInWithEmptySnapshots()
    {
        var p = new PidFaceplate();
        Assert.False(p.ShowHistory);
        Assert.False(p.ShowPermissives);
        Assert.Same(AnalysisChartData.Empty, p.HistoryData);
        Assert.Same(PermissiveSnapshot.Empty, p.PermissiveData);
        Assert.Equal(PermissivePhase.Running, p.PermissivePhase);
        Assert.Equal(PermissiveFilter.All, p.PermissiveFilter);
        Assert.False(p.IsCommandEnabled);
        p.Title = "TIC-102";
        Assert.Equal("TIC-102 / RECORDED HISTORY", p.HistoryTitle);
        Assert.Equal("TIC-102 / HOST CONDITIONS", p.PermissivesTitle);
    }

    [Fact]
    public void DiagnosticsDoNotEditFeedbackOrAcknowledgeRequests()
    {
        var p = new PidFaceplate
        {
            Data = new(new(65.2), new(70), new(42.8), new(PidOperatingMode.Automatic), new(true, true, PidAllowedModes.All)),
            IsCommandEnabled = true
        };
        p.CommandRequested += (_, _) => { };
        var original = p.Data;
        Assert.True(p.TryRequestSetpoint(75));
        var progress = p.CommandProgress;
        var history = History("PV", "SP", "OUT");
        var conditions = new PermissiveSnapshot(new PermissiveCondition[] { new("BLOCK", "BLOCK", PermissivePhase.Running, false) });
        p.ShowHistory = p.ShowPermissives = true;
        p.HistoryData = history;
        p.HistoryWindow = new(0, 10);
        p.PermissiveData = conditions;
        p.PermissiveFilter = PermissiveFilter.Attention;
        Assert.Same(history, p.HistoryData);
        Assert.Same(conditions, p.PermissiveData);
        Assert.Same(original, p.Data);
        Assert.Equal(progress, p.CommandProgress);
        Assert.True(p.AutomaticOn);
        Assert.Equal("70.0", p.SetpointNumber);
        Assert.True(p.ResolveRequest(progress.Request!.Id, false));
        Assert.True(p.CanRequestSetpoint); // Host grants are authoritative; diagnostic snapshot is not a gate.
    }

    [Theory]
    [InlineData("PV", "SP")]
    [InlineData("SP", "OUT")]
    public void CanonicallyOrderedSubsetsAreAccepted(string first, string second)
    {
        var p = new PidFaceplate { HistoryData = History(first, second) };
        Assert.Equal(2, p.HistoryData.Channels.Count);
    }

    [Theory]
    [InlineData("OUT", "PV")]
    [InlineData("PV", "OTHER")]
    public void NonCanonicalHistoryIsRejected(string first, string second)
    {
        var p = new PidFaceplate();
        Assert.Throws<ArgumentException>(() => p.HistoryData = History(first, second));
        Assert.Same(AnalysisChartData.Empty, p.HistoryData);
    }

    [Fact]
    public void TemplateReusesPassiveHistoryAndIndependentDiagnosticPanel()
    {
        var xml = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var theme = xml.Descendants().Single(e => (string?)e.Attribute("TargetType") == "controls:PidFaceplate");
        var history = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "AnalysisChart");
        Assert.Equal("{TemplateBinding ShowHistory}", (string?)history.Attribute("IsVisible"));
        Assert.Equal("{TemplateBinding HistoryData}", (string?)history.Attribute("Data"));
        Assert.Equal("{TemplateBinding HistoryWindow}", (string?)history.Attribute("Window"));
        Assert.Equal("False", (string?)history.Attribute("IsNavigationEnabled"));
        var panel = Assert.Single(theme.Descendants(), e => e.Name.LocalName == "PermissivePanel");
        Assert.Equal("{TemplateBinding ShowPermissives}", (string?)panel.Attribute("IsVisible"));
        Assert.Equal("{TemplateBinding PermissiveData}", (string?)panel.Attribute("Data"));
        Assert.Equal("{TemplateBinding PermissivePhase}", (string?)panel.Attribute("Phase"));
        Assert.Equal("{TemplateBinding PermissiveFilter}", (string?)panel.Attribute("Filter"));
    }
}
