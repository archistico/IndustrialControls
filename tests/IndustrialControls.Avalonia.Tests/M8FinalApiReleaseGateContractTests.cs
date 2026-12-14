using Avalonia.Automation;
using IndustrialControls.Avalonia;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M8FinalApiReleaseGateContractTests
{
    [Fact]
    public void CandidateVersionIsConsistent()
    {
        Assert.Equal(
            "1.2.0-dev.1",
            IndustrialControlsRelease.Version);
    }

    [Fact]
    public void StripChartDoesNotExposeDecorativePaperSpeedApi()
    {
        Assert.Null(
            typeof(StripChartRecorder)
                .GetProperty("PaperSpeed"));

        Assert.Null(
            typeof(StripChartRecorder)
                .GetField("PaperSpeedProperty"));
    }

    [Fact]
    public void StripChartSourceReportsActualWindowAndGrid()
    {
        var source =
            ReadAsset(
                "StripChartRecorder.cs");

        Assert.DoesNotContain(
            "PaperSpeed",
            source);

        Assert.Contains(
            "TimeWindowSeconds.ToString",
            source);

        Assert.Contains(
            "MajorGridSeconds.ToString",
            source);
    }

    [Fact]
    public void DemoAndReadmeDoNotUsePaperSpeed()
    {
        var demo =
            ReadAsset(
                "DemoMainWindow.axaml");

        var readme =
            ReadAsset(
                "README.md");
        var gallery = ReadAsset("CONTROL_GUIDE.md");

        Assert.DoesNotContain(
            "PaperSpeed",
            demo);

        Assert.DoesNotContain(
            "PaperSpeed",
            readme);

        Assert.Contains(
            "TimeWindowSeconds",
            gallery);

        Assert.Contains(
            "MajorGridSeconds",
            gallery);
        Assert.DoesNotContain("PaperSpeed", gallery);
        Assert.DoesNotContain("PaperSpeed", ReadAsset("PACKAGE_USAGE.md"));
    }

    [Fact]
    public void BistableSwitchesUseSharedInternalBehavior()
    {
        var toggleSource =
            ReadAsset(
                "IndustrialToggleSwitch.cs");

        var rockerSource =
            ReadAsset(
                "IndustrialRockerSwitch.cs");

        foreach (var source in new[]
                 {
                     toggleSource,
                     rockerSource
                 })
        {
            Assert.Contains(
                "IndustrialBistableSwitchBehavior.Evaluate",
                source);

            Assert.Contains(
                "IndustrialBistableSwitchBehavior.TryToggle",
                source);

            Assert.DoesNotContain(
                "IsChecked = IsChecked != true",
                source);
        }
    }

    [Fact]
    public void SharedBistableBehaviorPreservesPublicSemantics()
    {
        var state =
            IndustrialBistableSwitchBehavior.Evaluate(
                true,
                "CLOSED",
                "OPEN",
                true,
                "SYNCHRONISM MISSING");

        Assert.True(state.IsOn);
        Assert.Equal(
            "CLOSED",
            state.StateText);
        Assert.Equal(
            "INTERLOCK — SYNCHRONISM MISSING",
            state.StatusText);

        var toggle =
            new IndustrialToggleSwitch();

        Assert.True(
            toggle.TryToggle());

        Assert.True(
            toggle.IsChecked);

        toggle.IsInterlocked = true;
        Assert.False(toggle.TryToggle());

        Assert.True(
            toggle.IsChecked);
    }

    [Theory]
    [InlineData(
        "Main steam / pressure",
        "Gauge.Main-steam-pressure")]
    [InlineData(
        "---",
        "Gauge.Control")]
    public void AutomationIdsAreNormalizedDeterministically(
        string title,
        string expectedAutomationId)
    {
        var gauge =
            new DigitalGauge
            {
                Title = title
            };

        Assert.Equal(
            expectedAutomationId,
            AutomationProperties.GetAutomationId(
                gauge));
    }

    [Fact]
    public void ReleaseGateUsesCandidateLabelAndPackageConsumer()
    {
        var powerShell =
            ReadAsset(
                "validate.ps1");

        var command =
            ReadAsset(
                "validate.cmd");

        var consumer =
            ReadAsset(
                "validate-package-consumer.ps1");

        Assert.Contains(
            "1.2.0-dev.1 VALIDATION PASSED",
            powerShell);

        Assert.Contains(
            "validate.ps1",
            command);

        Assert.DoesNotContain(
            "M8 RC6-D VALIDATION PASSED",
            powerShell);

        Assert.DoesNotContain(
            "M8 RC6-D VALIDATION PASSED",
            command);

        Assert.Contains(
            "validate-package-consumer.ps1",
            powerShell);

        Assert.Contains(
            "exit /b %ERRORLEVEL%",
            command);

        Assert.Contains(
            "PACKAGE CONSUMER PASSED",
            consumer);

        Assert.Contains(
            "PackageReference Include=\"IndustrialControls.Avalonia\"",
            consumer);

        Assert.Contains(
            "<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>",
            consumer);
    }

    private static string ReadAsset(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            fileName);

        Assert.True(
            File.Exists(path),
            $"Missing test asset: {path}");

        return File.ReadAllText(path);
    }
}
