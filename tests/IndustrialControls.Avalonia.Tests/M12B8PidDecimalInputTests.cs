using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B8PidDecimalInputTests
{
    [Theory]
    [InlineData("12.5", 12.5)]
    [InlineData("12,5", 12.5)]
    [InlineData("  +12,5  ", 12.5)]
    [InlineData("-12.5", -12.5)]
    [InlineData("-12,5", -12.5)]
    [InlineData(".5", 0.5)]
    [InlineData(",5", 0.5)]
    [InlineData("12.", 12.0)]
    [InlineData("12,", 12.0)]
    [InlineData("1234", 1234.0)]
    [InlineData("1,234", 1.234)]
    [InlineData("1.234", 1.234)]
    [InlineData("1,25e2", 125.0)]
    [InlineData("1.25E-2", 0.0125)]
    [InlineData("0", 0.0)]
    public void DecimalSeparatorsAreEquivalentAndNeverGrouping(string text, double expected)
    {
        Assert.True(PidFaceplate.TryParseTarget(text, out var parsed));
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("1,234.56")]
    [InlineData("1.234,56")]
    [InlineData("1,234,567")]
    [InlineData("1.234.567")]
    [InlineData("12 345")]
    [InlineData("12\u00a0345")]
    [InlineData("12\u202f345")]
    [InlineData("12'345")]
    [InlineData("12_345")]
    [InlineData("12, 5")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    [InlineData("1e309")]
    [InlineData("12,5e")]
    [InlineData("1e1,2")]
    [InlineData("--12")]
    [InlineData("12-")]
    [InlineData(",")]
    [InlineData(".")]
    [InlineData("12.5\0")]
    [InlineData("12 kg")]
    public void InvalidOrGroupedTextDoesNotProduceATarget(string? text)
    {
        Assert.False(PidFaceplate.TryParseTarget(text, out var parsed));
        Assert.Equal(0d, parsed);
    }

    [Theory]
    [InlineData("it-IT")]
    [InlineData("en-US")]
    public void ParsingDoesNotDependOnCurrentCulture(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            Assert.True(PidFaceplate.TryParseTarget("12,5", out var comma));
            Assert.True(PidFaceplate.TryParseTarget("12.5", out var point));
            Assert.Equal(12.5, comma);
            Assert.Equal(comma, point);
            Assert.True(PidFaceplate.TryParseTarget("1,234", out var single));
            Assert.Equal(1.234, single);
            Assert.False(PidFaceplate.TryParseTarget("1,234.5", out _));
            Assert.False(PidFaceplate.TryParseTarget("1.234,5", out _));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    private static PidFaceplate Create(bool setpoint) => new()
    {
        IsCommandEnabled = true,
        Data = new(new(65.2), new(70), new(42.8),
            new(setpoint ? PidOperatingMode.Automatic : PidOperatingMode.Manual), new(true, true, PidAllowedModes.All)),
        Configuration = new(new(0, 100), new(0, 100), "°C", "%", new(10, 90))
    };

    private static (TextBox Entry, Button Submit) Parts(PidFaceplate p, bool setpoint)
    {
        var entryName = setpoint ? "PART_SetpointEntry" : "PART_OutputEntry";
        var buttonName = setpoint ? "PART_RequestSetpoint" : "PART_RequestOutput";
        return (Assert.Single(p.GetVisualDescendants().OfType<TextBox>(), x => x.Name == entryName),
            Assert.Single(p.GetVisualDescendants().OfType<Button>(), x => x.Name == buttonName));
    }

    [Theory]
    [InlineData(true, "75,5", 75.5)]
    [InlineData(true, "75.5", 75.5)]
    [InlineData(false, "55,5", 55.5)]
    [InlineData(false, "55.5", 55.5)]
    public Task TemplateEntriesDispatchExactTargetAndDoNotWriteFeedback(bool setpoint, string text, double expected) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            window.Styles.Add(new IndustrialControlsTheme());
            var p = Create(setpoint);
            var original = p.Data;
            var requests = new List<PidCommandRequest>();
            p.CommandRequested += (_, request) => requests.Add(request);
            host.Children.Add(p);
            window.UpdateLayout();
            var (entry, submit) = Parts(p, setpoint);
            Assert.True(submit.IsEffectivelyEnabled);
            entry.Text = text;
            submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var request = Assert.Single(requests);
            Assert.Equal(setpoint ? PidCommandKind.Setpoint : PidCommandKind.Output, request.Kind);
            Assert.Equal(expected, request.TargetValue);
            Assert.Same(original, request.Observation);
            Assert.Same(original, p.Data);
            Assert.Same(request, p.CommandProgress.Request);
            Assert.Equal(PidCommandOutcome.Pending, p.CommandProgress.Outcome);
            Assert.Equal(string.Empty, entry.Text);
            Assert.True(p.ResolveRequest(request.Id, true));
            Assert.Same(original, p.Data);
        }, 500, 700);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task InvalidTextAndOutOfRangeTargetsRetainDraftWithoutDispatch(bool setpoint) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            window.Styles.Add(new IndustrialControlsTheme());
            var p = Create(setpoint);
            var original = p.Data;
            var progress = p.CommandProgress;
            var requests = new List<PidCommandRequest>();
            p.CommandRequested += (_, request) => requests.Add(request);
            host.Children.Add(p);
            window.UpdateLayout();
            var (entry, submit) = Parts(p, setpoint);
            entry.Text = "1.234,56";
            submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("1.234,56", entry.Text);
            Assert.Equal("INVALID INPUT (DECIMAL . OR ,; NO GROUPING)", p.AttemptText);
            Assert.Empty(requests);
            Assert.Same(progress, p.CommandProgress);
            entry.Text = "125,5";
            submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("125,5", entry.Text);
            Assert.Equal(nameof(PidRequestStatus.OutsideLimits), p.AttemptText);
            Assert.Empty(requests);
            Assert.Same(progress, p.CommandProgress);
            Assert.Same(original, p.Data);
            entry.Text = "55,5";
            submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(55.5, Assert.Single(requests).TargetValue);
            Assert.Equal(string.Empty, p.AttemptText);
            Assert.Equal(string.Empty, entry.Text);
            Assert.Same(original, p.Data);
        }, 500, 700);
}
