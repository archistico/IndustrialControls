using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F3AutomationMetadataTests
{
    private static void Apply(Control control, string? name, string? help) =>
        IndustrialAutomationMetadata.Apply(control, name, help, "Test");

    [Theory]
    [InlineData("  Pump  01  ", "Pump  01", "Test.Pump-01")]
    [InlineData("A / B---C", "A / B---C", "Test.A-B-C")]
    [InlineData("!!!", "!!!", "Test.Control")]
    [InlineData("   ", "Border", "Test.Border")]
    [InlineData(null, "Border", "Test.Border")]
    public Task GeneratedIdentityPreservesLegacyNormalization(string? title, string name, string id) =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, title, "  readout  ");
            Assert.Equal(name, AutomationProperties.GetName(control));
            Assert.Equal(id, AutomationProperties.GetAutomationId(control));
            Assert.Equal("readout", AutomationProperties.GetHelpText(control));
            Assert.Equal(AccessibilityView.Control, AutomationProperties.GetAccessibilityView(control));
            Apply(control, title, "  ");
            Assert.Null(AutomationProperties.GetHelpText(control));
        });

    [Fact]
    public Task UnchangedMetadataDoesNotRaiseRedundantEffectiveChanges() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, "Pump", "Ready");
            var changes = new List<AvaloniaProperty>();
            control.PropertyChanged += (_, e) => changes.Add(e.Property);
            for (var i = 0; i < 100; i++) Apply(control, " Pump ", " Ready ");
            Assert.Empty(changes);
            Apply(control, "Pump", "Running");
            Assert.Equal(AutomationProperties.HelpTextProperty, Assert.Single(changes));
            Assert.Equal("Running", AutomationProperties.GetHelpText(control));
        });

    [Fact]
    public Task HostStylesAppliedAfterConstructionSurviveReadoutChangesAndRemoval() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var tank = new TankDisplay { Title = "T-01" };
            var style = new Style(x => x.OfType<TankDisplay>())
            {
                Setters =
                {
                    new Setter(AutomationProperties.NameProperty, "Storage tank"),
                    new Setter(AutomationProperties.AutomationIdProperty, "host.tank01"),
                    new Setter(AutomationProperties.HelpTextProperty, "Host instructions"),
                    new Setter(AutomationProperties.AccessibilityViewProperty, AccessibilityView.Raw)
                }
            };
            host.Styles.Add(style);
            host.Children.Add(tank);
            window.UpdateLayout();
            Assert.Equal("Storage tank", AutomationProperties.GetName(tank));
            Assert.Equal("host.tank01", AutomationProperties.GetAutomationId(tank));
            Assert.Equal("Host instructions", AutomationProperties.GetHelpText(tank));
            Assert.Equal(AccessibilityView.Raw, AutomationProperties.GetAccessibilityView(tank));
            tank.Title = "T-02";
            tank.Value = 42;
            Assert.Equal("Storage tank", AutomationProperties.GetName(tank));
            Assert.Equal("host.tank01", AutomationProperties.GetAutomationId(tank));
            Assert.Equal("Host instructions", AutomationProperties.GetHelpText(tank));
            Assert.Equal(AccessibilityView.Raw, AutomationProperties.GetAccessibilityView(tank));
            host.Styles.Remove(style);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("T-02", AutomationProperties.GetName(tank));
            Assert.Equal("TankDisplay.T-02", AutomationProperties.GetAutomationId(tank));
            Assert.Equal(tank.FormattedValue + "; " + tank.StatusText, AutomationProperties.GetHelpText(tank));
            Assert.Equal(AccessibilityView.Control, AutomationProperties.GetAccessibilityView(tank));
        });

    [Fact]
    public Task TriggeredStyleCanEnterAndLeaveWithoutLosingLatestMetadata() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var tank = new TankDisplay { Title = "T-01" };
            host.Styles.Add(new Style(x => x.OfType<TankDisplay>().Class("maintenance"))
            {
                Setters = { new Setter(AutomationProperties.HelpTextProperty, "Maintenance") }
            });
            host.Children.Add(tank);
            window.UpdateLayout();
            tank.Classes.Add("maintenance");
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("Maintenance", AutomationProperties.GetHelpText(tank));
            tank.Value = 33;
            Assert.Equal("Maintenance", AutomationProperties.GetHelpText(tank));
            tank.Classes.Remove("maintenance");
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(tank.FormattedValue + "; " + tank.StatusText, AutomationProperties.GetHelpText(tank));
        });

    [Fact]
    public Task ExplicitNullAndLocalValuesWinUntilCleared() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, "First", "First help");
            control.SetValue(AutomationProperties.NameProperty, (string?)null);
            AutomationProperties.SetAutomationId(control, "fixed.id");
            control.SetValue(AutomationProperties.HelpTextProperty, "");
            AutomationProperties.SetAccessibilityView(control, AccessibilityView.Content);
            Apply(control, "Second", "Second help");
            Assert.Null(AutomationProperties.GetName(control));
            Assert.Equal("fixed.id", AutomationProperties.GetAutomationId(control));
            Assert.Equal("", AutomationProperties.GetHelpText(control));
            Assert.Equal(AccessibilityView.Content, AutomationProperties.GetAccessibilityView(control));
            control.ClearValue(AutomationProperties.NameProperty);
            control.ClearValue(AutomationProperties.AutomationIdProperty);
            control.ClearValue(AutomationProperties.HelpTextProperty);
            control.ClearValue(AutomationProperties.AccessibilityViewProperty);
            Assert.Equal("Second", AutomationProperties.GetName(control));
            Assert.Equal("Test.Second", AutomationProperties.GetAutomationId(control));
            Assert.Equal("Second help", AutomationProperties.GetHelpText(control));
            Assert.Equal(AccessibilityView.Control, AutomationProperties.GetAccessibilityView(control));
        });

    [Fact]
    public Task HostBindingDisposalRestoresLatestGeneratedValue() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, "First", "First help");
            var source = new TextBlock { Text = "Host help" };
            using (control.Bind(AutomationProperties.HelpTextProperty, source.GetObservable(TextBlock.TextProperty)))
            {
                for (var i = 0; i < 100; i++) Apply(control, "First", $"Reading {i}");
                Assert.Equal("Host help", AutomationProperties.GetHelpText(control));
                source.Text = "Updated host help";
                Assert.Equal("Updated host help", AutomationProperties.GetHelpText(control));
            }
            Assert.Equal("Reading 99", AutomationProperties.GetHelpText(control));
        });

    [Fact]
    public Task LiveRegionOverrideIsIndependentAndRestoresLatestSetting() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, "Alarm", "Clear");
            IndustrialAutomationMetadata.SetLiveRegion(control, AutomationLiveSetting.Off);
            AutomationProperties.SetLiveSetting(control, AutomationLiveSetting.Polite);
            IndustrialAutomationMetadata.SetLiveRegion(control, AutomationLiveSetting.Assertive);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(control));
            control.ClearValue(AutomationProperties.LiveSettingProperty);
            Assert.Equal(AutomationLiveSetting.Assertive, AutomationProperties.GetLiveSetting(control));
            IndustrialAutomationMetadata.SetLiveRegion(control, AutomationLiveSetting.Off);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(control));
        });

    [Fact]
    public Task RepeatedLabelsKeepDeterministicIdsAndHostKeys() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var first = new TankDisplay { Title = "Storage" };
            var second = new TankDisplay { Title = "Storage" };
            Assert.Equal("TankDisplay.Storage", AutomationProperties.GetAutomationId(first));
            Assert.Equal(AutomationProperties.GetAutomationId(first), AutomationProperties.GetAutomationId(second));
            AutomationProperties.SetAutomationId(first, "plant.tank.01");
            AutomationProperties.SetAutomationId(second, "plant.tank.02");
            first.Title = second.Title = "Translated label";
            Assert.Equal("plant.tank.01", AutomationProperties.GetAutomationId(first));
            Assert.Equal("plant.tank.02", AutomationProperties.GetAutomationId(second));
        });

    [Fact]
    public Task NestedRefreshDoesNotPublishOlderIdentityOrHelp() =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var control = new Border();
            Apply(control, "First", "First help");
            control.PropertyChanged += (_, e) =>
            {
                if (e.Property == AutomationProperties.NameProperty && AutomationProperties.GetName(control) == "Second")
                    Apply(control, "Third", "Third help");
            };
            Apply(control, "Second", "Second help");
            Assert.Equal("Third", AutomationProperties.GetName(control));
            Assert.Equal("Test.Third", AutomationProperties.GetAutomationId(control));
            Assert.Equal("Third help", AutomationProperties.GetHelpText(control));
        });
}
