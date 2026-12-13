using System.Xml.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class PresentationRegressionTests
{
    [Fact]
    public Task CursorBindingUpdatesOncePerBurstWithoutPolling() => InWindow((_, host) =>
    {
        var chart = new TrendChart { TimeWindowSeconds = 10, CursorFraction = 1 };
        var series = chart.AddSeries("PRESSURE", "bar", Colors.Green);
        var label = new TextBlock();
        host.Children.Add(label);
        using var binding = label.Bind(TextBlock.TextProperty, chart.GetObservable(TrendChart.CursorReadoutProperty));
        Assert.Equal("NO DATA", label.Text);
        var changes = 0;
        label.PropertyChanged += (_, e) => { if (e.Property == TextBlock.TextProperty) changes++; };
        chart.AddSample(series, 0, 10);
        chart.AddSample(series, 10, 20);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(1, changes);
        Assert.Contains("20 bar", label.Text);
        chart.CursorFraction = 0;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("10 bar", label.Text);
        chart.TimeWindowSeconds = 1;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("20 bar", label.Text);
        chart.SetSeriesVisibility("PRESSURE", false);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("NO DATA", label.Text);
        chart.SetSeriesVisibility("PRESSURE", true);
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("20 bar", label.Text);
        chart.ClearSamples();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("NO DATA", label.Text);
    });

    [Fact]
    public Task InvalidLimitsCancelPreviewAndBlockBothVisibleAndAccessibleCommands() => InWindow((window, host) =>
    {
        var slider = new IndustrialSlider { Value = 50, OperatorMinimum = 20, OperatorMaximum = 80 };
        host.Children.Add(slider);
        Assert.True(slider.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(slider.IsOperatorGestureActive);
        Assert.Contains("PENDING", AutomationProperties.GetHelpText(slider));
        slider.OperatorMinimum = 90;
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.False(slider.IsOperatorGestureActive);
        Assert.Equal(50, slider.Value);
        Assert.False(slider.TryCommitOperatorValue(60));
        Assert.DoesNotContain("AVAILABLE", slider.InterlockText);
        Assert.Contains("INVALID OPERATOR LIMITS", slider.OperatorStatusText);
        var help = AutomationProperties.GetHelpText(slider);
        Assert.Contains("INVALID OPERATOR LIMITS", help);
        Assert.DoesNotContain("AVAILABLE", help);
        Assert.DoesNotContain("PENDING", help);
        slider.OperatorMinimum = 60;
        Assert.Contains("OUTSIDE", slider.OperatorStatusText);
        Assert.True(slider.TryCommitOperatorValue(65));
        Assert.Equal("COMMAND AVAILABLE", slider.InterlockText);
        Assert.DoesNotContain("INVALID", AutomationProperties.GetHelpText(slider));
        slider.IsReadOnly = true;
        Assert.DoesNotContain("RELEASE TO COMMIT", slider.OperatorStatusText);
        Assert.Contains("READ ONLY", AutomationProperties.GetHelpText(slider));
    });

    [Fact]
    public void RepeatedAcknowledgementsCountOnlyNewTransitions()
    {
        var panel = new AlarmIndicatorPanel();
        var alarm = new BacklitAlarmIndicator();
        panel.Indicators.Add(alarm);
        alarm.Activate();
        Assert.Equal(1, panel.AcknowledgeAll());
        Assert.Equal(0, panel.UnacknowledgedCount);
        Assert.Equal(0, panel.AcknowledgeAll());
        alarm.ClearCondition();
        Assert.Equal(0, panel.AcknowledgeAll());
        alarm.Activate();
        Assert.Equal(1, panel.AcknowledgeAll());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DisablingLatchingAfterReturnPreservesPendingAcknowledgement(bool acknowledgeFirst)
    {
        var panel = new AlarmIndicatorPanel();
        var alarm = new BacklitAlarmIndicator { IsLatched = true };
        var legacy = new AlarmAnnunciator { IsLatched = true };
        panel.Indicators.Add(alarm);
        alarm.Activate();
        legacy.Activate();
        if (acknowledgeFirst)
        {
            Assert.True(alarm.Acknowledge());
            Assert.True(legacy.TryAcknowledge());
        }
        alarm.ClearCondition();
        legacy.Clear();
        alarm.IsLatched = false;
        legacy.IsLatched = false;
        if (!acknowledgeFirst)
        {
            Assert.Equal(AlarmIndicatorVisualState.ReturnedUnacknowledged, alarm.VisualState);
            Assert.Equal(alarm.VisualState, legacy.VisualState);
            Assert.Equal(1, panel.UnacknowledgedCount);
            Assert.Equal(1, panel.AcknowledgeAll());
            Assert.True(legacy.TryAcknowledge());
        }
        Assert.Equal(AlarmIndicatorVisualState.Clear, alarm.VisualState);
        Assert.Equal(alarm.VisualState, legacy.VisualState);
        Assert.False(legacy.HasLatchedAlarm);
        Assert.Equal(0, panel.LatchedAlarmCount);
        Assert.Equal(0, panel.UnacknowledgedCount);
        Assert.False(alarm.IsAcknowledged);
        Assert.False(legacy.IsAcknowledged);
    }

    [Fact]
    public Task AnnunciatorColumnsChangeTheActualLayout() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        window.Width = 840;
        var panel = new AlarmAnnunciatorPanel { Columns = 3 };
        var items = Enumerable.Range(1, 4).Select(n => new AlarmAnnunciator { Text = $"ALARM {n}" }).ToArray();
        foreach (var item in items) panel.Items.Add(item);
        host.Children.Add(panel);
        window.UpdateLayout();
        Point At(int index) => items[index].TranslatePoint(default, panel)!.Value;
        Assert.True(At(1).X >= At(0).X + items[0].Bounds.Width);
        Assert.Equal(At(0).Y, At(2).Y);
        Assert.Equal(At(0).X, At(3).X);
        Assert.True(At(3).Y > At(0).Y);
        panel.Columns = 1;
        window.UpdateLayout();
        Assert.Equal(At(0).X, At(1).X);
        Assert.True(At(1).Y > At(0).Y);
    });

    [Fact]
    public void RepeatedValveExamplesAndCursorButtonsHaveDistinctAutomationMetadata()
    {
        var catalog = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var valves = catalog.Descendants().Where(e => e.Name.LocalName == "ValveIndicator")
            .GroupBy(e => (string?)e.Attribute("Title")).Where(g => g.Count() > 1).SelectMany(g => g).ToArray();
        var buttons = catalog.Descendants().Where(e => (string?)e.Attribute("Click") is "OnCursorLeft" or "OnCursorRight")
            .ToArray();
        Assert.NotEmpty(valves);
        Assert.Equal(2, buttons.Length);
        foreach (var attribute in new[] { "AutomationProperties.AutomationId", "AutomationProperties.Name" })
        {
            var values = valves.Concat(buttons).Select(e => (string?)e.Attribute(attribute)).ToArray();
            Assert.All(values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
            Assert.Distinct(values);
        }
    }

    [Fact]
    public void LocalAutomationMetadataAndBindingsOverrideGeneratedDefaults()
    {
        var tank = new TankDisplay { Title = "T-1" };
        var source = new TextBlock { Text = "T-1" };
        using var binding = tank.Bind(AutomationProperties.NameProperty, source.GetObservable(TextBlock.TextProperty));
        AutomationProperties.SetAutomationId(tank, "CUSTOM_ID");
        AutomationProperties.SetHelpText(tank, "EXPLICIT HELP");
        tank.Title = "T-2";
        tank.Value = 42;
        Assert.Equal("CUSTOM_ID", AutomationProperties.GetAutomationId(tank));
        Assert.Equal("EXPLICIT HELP", AutomationProperties.GetHelpText(tank));
        Assert.Equal("T-1", AutomationProperties.GetName(tank));
        source.Text = "Storage";
        Assert.Equal("Storage", AutomationProperties.GetName(tank));
        tank.ClearValue(AutomationProperties.AutomationIdProperty);
        Assert.Equal("TankDisplay.T-2", AutomationProperties.GetAutomationId(tank));
    }
}
