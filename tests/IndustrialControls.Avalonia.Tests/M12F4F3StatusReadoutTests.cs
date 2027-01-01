using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F3StatusReadoutTests
{
    [Theory]
    [InlineData("AUTO", 16, true)]
    [InlineData("POSITION 5", 16, true)]
    [InlineData("— / —", 18, true)]
    [InlineData("DÉFAUT", 16, true)]
    [InlineData("Δ P", 16, true)]
    [InlineData("位置", 16, false)]
    [InlineData("TOO LONG FOR A WINDOW", 16, false)]
    [InlineData("AUTO\nMANUAL", 16, false)]
    public void MatrixNeverSilentlyReplacesUnsupportedHostText(string text, int cells, bool fits)
    {
        Assert.Equal(fits, StatusReadoutPresentation.Fits(text, cells));
        Assert.Equal(fits ? text.PadRight(cells) : "", StatusReadoutPresentation.Pad(text, cells));
    }

    [Theory]
    [InlineData("AUTO", false)]
    [InlineData("MANUAL TRANSFER IN PROGRESS", true)]
    [InlineData("位置", true)]
    public Task SelectorPreservesHostLabelsAndMechanicalPosition(string label, bool fallback) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var selector = new SelectorSwitch { Width = 260, Title = "MODE", PositionLabels = "OFF|" + label + "|MANUAL", Position = 1 };
        host.Children.Add(selector); window.UpdateLayout();
        var dial = Assert.Single(selector.GetVisualDescendants().OfType<SelectorSwitchDial>());
        var oldBounds = dial.Bounds;
        Assert.Equal(label, selector.SelectedLabel);
        Assert.Equal(0d, selector.HandleAngle, 6);
        Assert.Equal(fallback, Part<TextBlock>(selector, "PART_SelectionMatrixFallback").IsVisible);
        Assert.Equal(label, Part<TextBlock>(selector, "PART_SelectionMatrixFallback").Text);
        if (!fallback) CheckMatrix(selector, "PART_SelectionMatrix", label, 16);
        CheckMatrix(selector, "PART_SelectorStatus", selector.StatusText, 20);
        selector.IsInterlocked = true; selector.InterlockReason = "A LONG HOST REASON THAT MUST REMAIN VISIBLE";
        window.UpdateLayout();
        Assert.Equal(oldBounds.Size, dial.Bounds.Size);
        Assert.Equal(1, selector.Position);
        Assert.True(Part<TextBlock>(selector, "InterlockStatusText").IsVisible);
        Assert.Equal(selector.StatusText, Part<TextBlock>(selector, "InterlockStatusText").Text);
    }, width: 500, height: 600);

    [Theory]
    [InlineData(SignalQuality.Good)]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Uncertain)]
    [InlineData(SignalQuality.Unavailable)]
    public Task QualityKeepsItsOwnStateAndLamp(SignalQuality quality) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var indicator = new SignalQualityIndicator { Width = 250, SignalName = "STEAM PRESSURE", Source = "PT-201", Quality = quality };
        host.Children.Add(indicator); window.UpdateLayout();
        var dial = CheckMatrix(indicator, "PART_QualityMatrix", indicator.QualityText, 11);
        Assert.Same(indicator.QualityBrush, dial.LedBrush);
        Assert.Equal(3, indicator.GetVisualDescendants().OfType<global::Avalonia.Controls.Shapes.Ellipse>().Count());
        Assert.Equal(quality, indicator.Quality);
    });

    [Theory]
    [InlineData(4, 4, true, "PERMITTED")]
    [InlineData(0, 0, true, "PERMITTED")]
    [InlineData(3, 4, true, "INTERLOCKED")]
    [InlineData(4, 4, false, "UNKNOWN")]
    public Task InterlockPreservesCountsAndUnavailableState(int satisfied, int required, bool available, string expected) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var indicator = new InterlockIndicator { Width = 330, Title = "PERMISSIVES", SatisfiedPermissiveCount = satisfied,
            RequiredPermissiveCount = required, IsAvailable = available, Reason = "BREAKER OPEN" };
        host.Children.Add(indicator); window.UpdateLayout();
        Assert.Equal(expected, indicator.StatusText);
        CheckMatrix(indicator, "PART_InterlockState", expected, 11);
        CheckMatrix(indicator, "PART_InterlockCount", indicator.CountText, 18);
        Assert.Equal(available ? $"{satisfied} / {required}" : "— / —", indicator.CountText);
        Assert.Single(indicator.GetVisualDescendants().OfType<IndustrialLamp>());
        var reason = Part<TextBlock>(indicator, "PART_InterlockReasonFallback");
        if (StatusReadoutPresentation.Fits(indicator.DisplayReason, 40))
        {
            var reasonDial = Part<LedMatrixDial>(indicator, "PART_InterlockReason");
            Assert.Equal(indicator.DisplayReason, reasonDial.Text);
            Assert.True(reasonDial.IsEffectivelyVisible);
            Assert.False(reason.IsVisible);
            // A long reason keeps one row and scrolls.
            Assert.Equal(30, reasonDial.Bounds.Height, 0);
            var capacity = LedMatrixLayout.CreateStandard(LedMatrixLayout.MaximumCells, reasonDial.CharacterSpacing, reasonDial.Bounds.Width, 30).Cells;
            Assert.Equal(indicator.DisplayReason.Length > capacity, reasonDial.IsScrolling);
        }
        else { Assert.True(reason.IsVisible); Assert.Equal(indicator.DisplayReason, reason.Text); }
    }, width: 650, height: 500);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task PermissiveDetailKeepsAllFiveCountsAndFilter(bool maximum) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var panel = new PermissivePanel { Width = 540, Height = 320, Data = new PermissiveSnapshot(
            Enumerable.Range(0, maximum ? 256 : 4).Select(i => new PermissiveCondition("C" + i, "CONDITION " + i,
                PermissivePhase.Startup, i % 4 != 1, i % 4 == 2 ? SignalQuality.Bad : SignalQuality.Good, IsBypassed: i % 4 == 3))) };
        host.Children.Add(panel); window.UpdateLayout();
        var summary = panel.Summary;
        foreach (var filter in new[] { PermissiveFilter.All, PermissiveFilter.Attention })
        {
            panel.Filter = filter; window.UpdateLayout();
            Assert.Equal(summary, panel.Summary);
            var parts = panel.DetailText.Split(" | ");
            var lines = new[] { parts[0] + " " + parts[1].Replace("BLOCK", "BLK"), parts[2].Replace("UNKNOWN", "UNK") + " " + parts[3].Replace("BYPASS", "BYP"), parts[4] };
            Assert.True(StatusReadoutPresentation.DetailFits(panel.DetailText));
            for (var i = 0; i < 3; i++) CheckMatrix(panel, "PART_PermissiveDetail" + (i + 1), lines[i], 24, "PART_PermissiveDetailWindow");
            var summaryDisplay = Part<LedMatrixDisplay>(panel, "PART_PermissiveSummary");
            Assert.Equal(panel.SummaryText, summaryDisplay.Text);
            Assert.Equal(panel.SummaryColor, summaryDisplay.LedColor);
        }
        Assert.False(panel.Focusable);
    }, width: 650, height: 500);

    [Fact]
    public Task EmptyPanelAtMinimumSizePreservesSummaryAndVisibleRow() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var panel = new PermissivePanel { Width = 540, Height = 238 };
        host.Children.Add(panel); window.UpdateLayout();
        Assert.Equal(PermissiveSummaryState.NoRequiredConditions, panel.Summary.State);
        var summary = Part<LedMatrixDisplay>(panel, "PART_PermissiveSummary");
        var dial = Assert.Single(summary.GetVisualDescendants().OfType<LedMatrixDial>());
        var layout = LedMatrixLayout.CreateStandard(dial.Text.TrimEnd().Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
        Assert.False(layout.IsTruncated);
        Assert.Equal(summary.Text.Length, layout.Cells);
        var rows = Assert.Single(panel.GetVisualDescendants().OfType<PermissivePanelDial>());
        Assert.True(rows.Bounds.Height >= 32);
        var detail = Part<Border>(panel, "PART_PermissiveDetailWindow");
        Assert.True(detail.IsVisible);
        Assert.True(detail.TranslatePoint(default, panel)!.Value.Y + detail.Bounds.Height <= panel.Bounds.Height + .5);
    }, width: 650, height: 500);

    private static LedMatrixDial CheckMatrix(Control owner, string name, string text, int cells, string? windowName = null)
    {
        Assert.True(Part<Border>(owner, windowName ?? name + "Window").IsVisible);
        var dial = Part<LedMatrixDial>(owner, name);
        Assert.Equal(text, dial.Text.TrimEnd());
        Assert.InRange(dial.Text.Length, text.Length, cells);
        var layout = LedMatrixLayout.CreateStandard(dial.Text.TrimEnd().Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
        Assert.Equal(text.Length, layout.Cells);
        Assert.False(layout.IsTruncated);
        var rect = new Rect(dial.TranslatePoint(default, owner)!.Value, dial.Bounds.Size);
        Assert.True(rect.Width > 0 && rect.Height > 0 && rect.Left >= -.5 && rect.Right <= owner.Bounds.Width + .5 && rect.Top >= -.5 && rect.Bottom <= owner.Bounds.Height + .5);
        return dial;
    }

    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
