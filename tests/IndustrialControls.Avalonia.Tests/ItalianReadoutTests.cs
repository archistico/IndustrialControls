using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Automation;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

internal static class TestLanguage
{
    // Existing literal assertions describe the neutral English UI, regardless of the test machine.
    [ModuleInitializer]
    internal static void UseEnglishBaseline() =>
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-US");
}

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class ItalianReadoutTests
{
    [Fact]
    public void UndersizedMatrixFallsBackToNeutralCaption()
    {
        var italian = CultureInfo.GetCultureInfo("it-IT");
        Assert.Equal("NORMALE", ReadoutStrings.Caption("Gauge.Normal", 7, italian));
        Assert.Equal("NORMAL", ReadoutStrings.Caption("Gauge.Normal", 6, italian));
    }

    [Fact]
    public Task ItalianStatesPreserveHostLabelsUnitsAndExplicitReasons() => InWindow((_, _) =>
    {
        var old = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("it-IT");
            var knob = new RotaryKnob { IsInterlocked = true, Value = 1.25, DecimalPlaces = 2, Unit = "mA" };
            Assert.Equal("INTERBLOCCO — COMANDO NON CONSENTITO", knob.StatusText);
            Assert.Contains("1.25", knob.FormattedValue);
            Assert.Contains("mA", knob.FormattedValue);
            var selector = new SelectorSwitch { PositionLabels = "OPEN||CLOSE", IsInterlocked = true };
            Assert.Equal("OPEN", selector.SelectedLabel);
            Assert.Equal("INTERBLOCCO — SELEZIONE NON CONSENTITA", selector.StatusText);
            Assert.Equal("COMANDO NON CONSENTITO", new IndustrialSlider().InterlockReason);
            Assert.Equal("COMANDO NON CONSENTITO", new IndustrialKnob().InterlockReason);
            Assert.Equal("COMMUTAZIONE NON CONSENTITA", new IndustrialSwitch().InterlockReason);
            Assert.Equal("COMMUTAZIONE NON CONSENTITA", new IndustrialToggleSwitch().InterlockReason);
            Assert.Equal("COMMUTAZIONE NON CONSENTITA", new IndustrialRockerSwitch().InterlockReason);
            Assert.Equal("MODIFICA NON CONSENTITA", new ThumbwheelSwitch().InterlockReason);
            Assert.Equal("COMANDO MOMENTANEO NON CONSENTITO", new SpringReturnSwitch().InterlockReason);
            var button = new IlluminatedPushButton { IsInterlocked = true, InterlockReason = "COMMAND NOT PERMITTED" };
            Assert.Equal("INTERBLOCCO — COMMAND NOT PERMITTED", button.StatusText);
            button.ClearValue(IlluminatedPushButton.InterlockReasonProperty);
            Assert.Equal("INTERBLOCCO — COMANDO NON CONSENTITO", button.StatusText);
            var indicator = new BacklitAlarmIndicator { Text = "PUMP 01" };
            Assert.Equal("NORMALE", indicator.StateText);
            indicator.Activate();
            Assert.Equal("NUOVO ALLARME", indicator.StateText);
            indicator.ClearCondition();
            Assert.Equal("RIENTR. NO ACK", indicator.StateText);
            Assert.Contains("deve ancora essere riconosciuto", AutomationProperties.GetHelpText(indicator));
            Assert.Equal("PUMP 01", indicator.Text);
        }
        finally { CultureInfo.CurrentUICulture = old; }
    });

    [Theory]
    [InlineData("it-IT", "en-US", "COMANDO DISPONIBILE", "INTERBLOCCO — ", "COMANDO NON CONSENTITO", "DISABILITATO", "RITENUTA DISINSERITA")]
    [InlineData("en-US", "it-IT", "COMMAND AVAILABLE", "INTERLOCK — ", "COMMAND NOT PERMITTED", "DISABLED", "MECHANICAL RELEASED")]
    [InlineData("fr-FR", "it-IT", "COMMAND AVAILABLE", "INTERLOCK — ", "COMMAND NOT PERMITTED", "DISABLED", "MECHANICAL RELEASED")]
    public Task ButtonLanguageFollowsUiCulture(string ui, string numeric, string available, string prefix,
        string reason, string disabled, string mechanical) => InWindow((window, host) =>
    {
        var oldUi = CultureInfo.CurrentUICulture;
        var oldCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(ui);
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(numeric);
            window.Styles.Add(new IndustrialControlsTheme());
            var button = new IlluminatedPushButton { Content = "HOST 01", ActionMode = IlluminatedPushButtonMode.Toggle };
            button.Classes.Add("compact");
            host.Children.Add(button);
            window.UpdateLayout();
            Assert.Equal(available, button.StatusText);
            Assert.Contains(mechanical, AutomationProperties.GetHelpText(button));
            button.IsInterlocked = true;
            Assert.Equal(prefix + reason, button.StatusText);
            button.InterlockReason = "HOST 1.25 bar";
            Assert.Equal(prefix + "HOST 1.25 bar", ToolTip.GetTip(button));
            Assert.Contains(prefix + "HOST 1.25 bar", AutomationProperties.GetHelpText(button));
            button.IsInterlocked = false;
            button.IsEnabled = false;
            Assert.Equal(disabled, button.StatusText);
            Assert.Equal("HOST 01", button.Content);
        }
        finally
        {
            CultureInfo.CurrentUICulture = oldUi;
            CultureInfo.CurrentCulture = oldCulture;
        }
    });
}
