using System.Globalization;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4G2BPermissiveResourcesTests
{
    [Fact]
    public void NeutralSummaryAndRowsRetainEveryCaption()
    {
        var culture = CultureInfo.InvariantCulture;
        string[] captions = ["NO REQUIRED DATA", "CONDITIONS OK", "BLOCKED", "UNKNOWN", "BYPASS REPORTED"];
        foreach (var phase in Enum.GetValues<PermissivePhase>())
        foreach (var state in Enum.GetValues<PermissiveSummaryState>())
        {
            var expected = (phase == PermissivePhase.Startup ? "START " : "RUN ") + captions[(int)state];
            Assert.Equal(expected, PermissiveReadoutPresentation.Summary(phase, state, culture));
            Assert.Equal(expected, PermissiveReadoutPresentation.Summary(phase, state, CultureInfo.GetCultureInfo("it-IT")));
            Assert.True(StatusReadoutPresentation.Fits(expected, 22));
        }
        foreach (var state in Enum.GetValues<PermissiveConditionState>())
            Assert.Equal(state.ToString().ToUpperInvariant(), ReadoutStrings.Text("Permissive.Row." + state, culture));
        Assert.Equal("[ADV]", ReadoutStrings.Text("Permissive.Row.Advisory", culture));
        Assert.Equal("NO VISIBLE CONDITIONS", ReadoutStrings.Text("Permissive.Row.Empty", culture));
    }

    [Fact]
    public void EveryRequiredCountAndTwoWayPartitionRetainsLegacyCompactText()
    {
        for (var total = 0; total <= 256; total++)
        for (var first = 0; first <= total; first++)
        {
            var second = total - first;
            Check(new(first + second, first, second, 0, 0, PermissiveSummaryState.Blocked), first, total);
            Check(new(first + second, 0, 0, first, second, PermissiveSummaryState.Unknown), second, total);
        }
        static void Check(PermissiveSummary summary, int visible, int total)
        {
            var reading = new PermissiveDetailReading(summary, visible, total);
            var legacy = $"OK {summary.SatisfiedCount}/{summary.RequiredCount} | BLOCK {summary.BlockedCount} | UNKNOWN {summary.UnknownCount} | BYPASS {summary.BypassedCount} | SHOW {visible}/{total}";
            Assert.Equal(legacy, PermissiveReadoutPresentation.Detail(reading));
            Assert.True(PermissiveReadoutPresentation.Fits(reading));
            var lines = PermissiveReadoutPresentation.Lines(reading);
            for (var row = 0; row < 3; row++) Assert.Equal(StatusReadoutPresentation.Detail(legacy, row), lines[row]);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task TemplateUsesStructuredCountsAcrossPhaseAndFilter(bool embedded) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var panel = new PermissivePanel { Width = 540, Height = 400, Data = new PermissiveSnapshot([
            new("S1", "HOST | BLOCK 123", PermissivePhase.Startup, true),
            new("S2", "ADVISORY", PermissivePhase.Startup, false, IsRequired: false),
            new("R1", "RUN", PermissivePhase.Running, false, IsBypassed: true),
            new("R2", "BAD", PermissivePhase.Running, true, SignalQuality.Bad, IsBypassed: true)]) };
        if (embedded) panel.Classes.Add("embedded");
        host.Children.Add(panel);
        foreach (var phase in Enum.GetValues<PermissivePhase>())
        foreach (var filter in Enum.GetValues<PermissiveFilter>())
        {
            panel.Phase = phase; panel.Filter = filter; window.UpdateLayout();
            var reading = panel.DetailReading;
            Assert.Equal(panel.Summary, reading.Summary);
            Assert.Equal(panel.Rows.Count, reading.VisibleCount);
            Assert.Equal(2, reading.PhaseCount);
            Assert.Equal(phase == PermissivePhase.Startup ? 1 : 2, reading.Summary.RequiredCount);
            Assert.Equal(phase == PermissivePhase.Running ? 1 : 0, reading.Summary.UnknownCount);
            Assert.Equal(phase == PermissivePhase.Running ? 1 : 0, reading.Summary.BypassedCount);
            var lines = PermissiveReadoutPresentation.Lines(reading);
            for (var row = 0; row < 3; row++)
            {
                var dial = Assert.Single(panel.GetVisualDescendants().OfType<LedMatrixDial>(), d => d.Name == "PART_PermissiveDetail" + (row + 1));
                Assert.Equal(lines[row], dial.Text);
                Assert.True(dial.IsEffectivelyVisible);
            }
        }
    }, width: 650, height: 550);

    [Theory]
    [InlineData(-1, -1, null, false, "UNKNOWN", "— / —", "DATA UNAVAILABLE")]
    [InlineData(0, 0, null, false, "UNKNOWN", "— / —", "DATA UNAVAILABLE")]
    [InlineData(0, 0, true, false, "PERMITTED", "0 / 0", "ALL PERMISSIVES SATISFIED")]
    [InlineData(256, 256, true, false, "PERMITTED", "256 / 256", "ALL PERMISSIVES SATISFIED")]
    [InlineData(256, 256, true, true, "INTERLOCKED", "256 / 256", "HOST | UNKNOWN")]
    [InlineData(255, 256, null, false, "INTERLOCKED", "255 / 256", "HOST | UNKNOWN")]
    [InlineData(256, 255, true, false, "UNKNOWN", "— / —", "INVALID PERMISSIVE COUNTS")]
    [InlineData(256, 255, false, false, "UNKNOWN", "— / —", "DATA UNAVAILABLE")]
    public Task InterlockReasonNeverDeterminesStateOrCount(int satisfied, int required, bool? available, bool interlocked, string state, string count, string reason) => InWindow((window, host) =>
    {
        var indicator = new InterlockIndicator { SatisfiedPermissiveCount = satisfied, RequiredPermissiveCount = required,
            IsAvailable = available, IsInterlocked = interlocked, Reason = "HOST | UNKNOWN" };
        Assert.Equal(state, indicator.StatusText);
        Assert.Equal(count, indicator.CountText);
        Assert.Equal(reason, indicator.DisplayReason);
        Assert.Equal(state == "PERMITTED", indicator.IsPermitted);
        indicator.Reason = "ALL PERMISSIVES SATISFIED Ω";
        Assert.Equal(state, indicator.StatusText);
        Assert.Equal(count, indicator.CountText);
        Assert.Equal(state == "INTERLOCKED" ? indicator.Reason : reason, indicator.DisplayReason);
    });
}
