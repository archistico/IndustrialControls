using System.Globalization;
using System.Xml.Linq;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10CounterDisplayTests
{
    [Theory]
    [InlineData("0", 7, 0, true, "0000000")]
    [InlineData("2548.7", 7, 1, true, "002548.7")]
    [InlineData("2548.7", 7, 1, false, "2548.7")]
    [InlineData("0.000000000000001", 16, 15, true, "0.000000000000001")]
    [InlineData("9007199254740993", 16, 0, true, "9007199254740993")]
    [InlineData("9999999999999999", 16, 0, true, "9999999999999999")]
    [InlineData("999.9", 4, 1, true, "999.9")]
    [InlineData("0.00", 3, 2, true, "0.00")]
    public void ExactFormat(string value, int digits, int places, bool zeros, string expected)
    {
        var frame = CounterDisplayModel.Format(new(decimal.Parse(value, CultureInfo.InvariantCulture)), digits, places, zeros);
        Assert.Equal(CounterDisplayState.Numeric, frame.State);
        Assert.Equal(expected, frame.Text);
        // The reused segment renderer can represent the exact string (not a double).
        var segments = SevenSegmentModel.Create(frame.Text, "", 16, false);
        Assert.Equal(SevenSegmentState.Numeric, segments.State);
        Assert.Equal(frame.Text.Count(char.IsDigit), segments.Glyphs.Length);
    }

    [Theory]
    [InlineData("1000", 4, 1, CounterDisplayState.Overflow)]
    [InlineData("10000000000000000", 16, 0, CounterDisplayState.Overflow)]
    [InlineData("79228162514264337593543950335", 16, 15, CounterDisplayState.Overflow)]
    [InlineData("12.34", 4, 1, CounterDisplayState.Precision)]
    [InlineData("-1", 4, 0, CounterDisplayState.Negative)]
    [InlineData("0", 1, 1, CounterDisplayState.InvalidConfiguration)]
    public void DoesNotClipRoundOrWrap(string value, int digits, int places, CounterDisplayState state)
    {
        var frame = CounterDisplayModel.Format(new(decimal.Parse(value, CultureInfo.InvariantCulture)), digits, places, true);
        Assert.Equal(state, frame.State);
        Assert.DoesNotContain("0", frame.Text);
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain, CounterDisplayState.InvalidQuality)]
    [InlineData(SignalQuality.Bad, CounterDisplayState.InvalidQuality)]
    [InlineData(SignalQuality.Unavailable, CounterDisplayState.Unavailable)]
    [InlineData((SignalQuality)99, CounterDisplayState.InvalidQuality)]
    public void QualityNeverAppearsAsValidZero(SignalQuality quality, CounterDisplayState state)
    {
        Assert.Equal(state, CounterDisplayModel.Format(new(0m, quality), 7, 0, true).State);
    }

    [Fact]
    public void MissingDiffersFromZeroAndNegativeZeroIsNormalized()
    {
        Assert.Equal(CounterDisplayState.Unavailable, CounterDisplayModel.Format(new(null), 6, 0, true).State);
        Assert.Equal("000000", CounterDisplayModel.Format(new(new decimal(0, 0, 0, true, 3)), 6, 0, true).Text);
    }

    [Fact]
    public void HostHoursAreTruncatedAtExplicitResolution()
    {
        Assert.Equal(0.1m, CounterSnapshot.HoursFromElapsed(TimeSpan.FromMinutes(11), 1));
        Assert.Equal(0.0m, CounterSnapshot.HoursFromElapsed(TimeSpan.FromMinutes(5), 1));
        Assert.Equal(1.0m, CounterSnapshot.HoursFromElapsed(TimeSpan.FromHours(1), 1));
        Assert.Equal(0.000000000027777m, CounterSnapshot.HoursFromElapsed(TimeSpan.FromTicks(1), 15));
        Assert.Equal(256204778.801521550194444m, CounterSnapshot.HoursFromElapsed(TimeSpan.MaxValue, 15));
        Assert.Throws<ArgumentOutOfRangeException>(() => CounterSnapshot.HoursFromElapsed(TimeSpan.FromTicks(-1), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CounterSnapshot.HoursFromElapsed(TimeSpan.Zero, 16));
    }

    [Fact]
    public void ChannelsAndPresentationsShareExactData()
    {
        var data = new CounterSnapshot(new(9007199254740993m), new(123m));
        var panel = new CounterDisplay { Data = data, Digits = 16 };
        Assert.True(panel.ShowDrums);
        Assert.Equal("9007199254740993", panel.DisplayText);
        panel.Presentation = CounterPresentation.SevenSegment;
        Assert.True(panel.ShowSegments);
        Assert.False(panel.ShowDrums);
        Assert.Equal("9007199254740993", panel.DisplayText);
        panel.Channel = CounterChannel.Partial;
        Assert.Equal("0000000000000123", panel.DisplayText);
        Assert.Same(data, panel.Data);
        panel.Data = data with { Partial = new CounterReading(null) };
        Assert.True(panel.ShowStatus);
        Assert.False(panel.ShowSegments);
        Assert.Equal("NO DATA", panel.DisplayText);
    }

    [Fact]
    public void ResetRequiresPartialAuthorizationEffectiveEnableAndSubscriber()
    {
        var panel = new CounterDisplay { Data = new(new(42m), new(2m)) };
        var calls = 0;
        EventHandler<CounterResetRequestedEventArgs> handler = (_, _) => calls++;
        panel.ResetRequested += handler;
        panel.IsResetEnabled = true;
        panel.IsResetAuthorized = true;
        Assert.False(panel.ShowReset);
        Assert.False(panel.TryRequestReset());
        panel.Channel = CounterChannel.Partial;
        Assert.True(panel.ShowReset);
        Assert.True(panel.CanRequestReset);
        panel.IsResetAuthorized = false;
        Assert.False(panel.TryRequestReset());
        panel.IsResetAuthorized = true;
        panel.IsEnabled = false;
        Assert.False(panel.TryRequestReset());
        panel.IsEnabled = true;
        panel.Data = panel.Data with { Partial = new CounterReading(2m, SignalQuality.Uncertain) };
        Assert.False(panel.TryRequestReset());
        panel.Data = panel.Data with { Partial = new CounterReading(-1m) };
        Assert.False(panel.TryRequestReset());
        panel.Data = panel.Data with { Partial = new CounterReading(2m) };
        panel.ResetRequested -= handler;
        Assert.False(panel.CanRequestReset);
        Assert.False(panel.TryRequestReset());
        Assert.Equal(0, calls);
    }

    [Fact]
    public void RequestNeverMutatesSnapshotAndRejectsReentry()
    {
        var data = new CounterSnapshot(new(42m), new(2m));
        var panel = new CounterDisplay { Data = data, Channel = CounterChannel.Partial, IsResetEnabled = true, IsResetAuthorized = true };
        var calls = 0;
        panel.ResetRequested += (_, e) => { calls++; Assert.Same(data, e.Observation); Assert.False(panel.TryRequestReset()); };
        Assert.True(panel.TryRequestReset());
        Assert.Equal(1, calls);
        Assert.Same(data, panel.Data);
        Assert.Equal("0000002", panel.DisplayText);
        panel.Data = data with { Partial = new CounterReading(0m) };
        Assert.Equal("0000000", panel.DisplayText);
        Assert.Equal<decimal?>(42m, panel.Data.Total.Value);
    }

    [Fact]
    public void RequestGuardReleasedAfterHandlerThrows()
    {
        var panel = new CounterDisplay { Data = new(new(42m), new(2m)), Channel = CounterChannel.Partial, IsResetEnabled = true, IsResetAuthorized = true };
        EventHandler<CounterResetRequestedEventArgs> failing = (_, _) => throw new InvalidOperationException("host");
        panel.ResetRequested += failing;
        Assert.Throws<InvalidOperationException>(() => panel.TryRequestReset());
        panel.ResetRequested -= failing;
        panel.ResetRequested += (_, _) => { };
        Assert.True(panel.TryRequestReset());
    }

    [Fact]
    public void AccessibilityAndThemeExposeExactTextAndSeparateRequest()
    {
        var panel = new CounterDisplay { Title = "HOURS", Unit = "h", Data = new(new(1.2m), default), DecimalPlaces = 1 };
        Assert.Contains("000001.2 h", AutomationProperties.GetHelpText(panel) ?? "");
        Assert.False(panel.Focusable);
        var theme = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var block = Assert.Single(theme.Descendants(), x => x.Name.LocalName == "ControlTheme" && (string?)x.Attribute("TargetType") == "controls:CounterDisplay");
        Assert.Single(block.Descendants(), x => x.Name.LocalName == "CounterDrumDial");
        var led = Assert.Single(block.Descendants(), x => x.Name.LocalName == "SevenSegmentDial");
        Assert.Equal("{TemplateBinding DisplayText}", (string?)led.Attribute("Text"));
        Assert.Single(block.Descendants(), x => x.Name.LocalName == "LedMatrixDisplay");
        var reset = Assert.Single(block.Descendants(), x => x.Name.LocalName == "Button");
        Assert.Equal("{TemplateBinding CanRequestReset}", (string?)reset.Attribute("IsEnabled"));
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        Assert.Equal(7, demo.Descendants().Count(x => x.Name.LocalName == "CounterDisplay"));
    }
}
