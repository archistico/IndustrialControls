using System.Xml.Linq;
using System.Text.RegularExpressions;
using IndustrialControls.Avalonia;

namespace IndustrialControls.Avalonia.Tests;

public sealed class StableReleaseContractTests
{
    [Fact]
    public void RuntimeMetadataUsesCandidateVersion()
    {
        Assert.Equal(
            "1.2.0-dev.1",
            IndustrialControlsRelease.Version);
    }

    [Fact]
    public void PackageProjectUsesCandidateVersionAndReleaseNotes()
    {
        var project =
            ReadAsset(
                "IndustrialControls.Avalonia.csproj");

        Assert.Contains(
            "<Version>1.2.0-dev.1</Version>",
            project);

        Assert.DoesNotContain(
            "<Version>1.0.0-rc.",
            project);

        Assert.Contains(
            "IndustrialControls.Avalonia 1.2.0-dev.1",
            project);
    }

    [Fact]
    public void ValidationGateUsesCandidateLabelAndDelegatesFromCmd()
    {
        var powerShell =
            ReadAsset(
                "validate.ps1");

        var command =
            ReadAsset(
                "validate.cmd");

        Assert.Contains("1.2.0-dev.1 VALIDATION PASSED", powerShell);
        Assert.DoesNotContain("1.0.0 VALIDATION PASSED", powerShell);
        Assert.Contains("validate.ps1", command);
        Assert.Contains("exit /b %ERRORLEVEL%", command);
        Assert.DoesNotContain("dotnet pack", command);
    }

    [Fact]
    public void CandidateDocumentationUsesCandidatePackage()
    {
        var readme =
            ReadAsset(
                "README.md");

        var usage = ReadAsset("PACKAGE_USAGE.md");

        var checklist =
            ReadAsset(
                "RELEASE_CHECKLIST.md");

        var changelog =
            ReadAsset(
                "CHANGELOG.md");

        Assert.Contains(
            "--version 1.2.0-dev.1",
            usage);
        Assert.Contains("1.2.0-dev.1", readme);
        Assert.Contains("](docs/PACKAGE_USAGE.md)", readme);

        Assert.DoesNotContain(
            "--version 1.0.0-rc.9",
            usage);
        Assert.DoesNotContain("--version 1.0.0-rc.9", readme);

        Assert.Contains(
            "IndustrialControls.Avalonia.1.2.0-dev.1.nupkg",
            checklist);

        Assert.Contains(
            "PACKAGE CONSUMER PASSED: 1.2.0-dev.1",
            checklist);

        Assert.Contains(
            "## 1.0.0",
            changelog);
    }

    [Fact]
    public void ReadmeDisplaysCompleteScreenshotCatalog()
    {
        var readme =
            ReadAsset(
                "README.md");

        var gallery = ReadAsset("CONTROL_GUIDE.md");
        Assert.Contains("](docs/CONTROL_GUIDE.md)", readme);
        var demo = XDocument.Parse(ReadAsset("DemoMainWindow.axaml"));
        XNamespace controls = "using:IndustrialControls.Avalonia.Controls";
        var controlNames = demo.Descendants()
            .Where(item => item.Name.Namespace == controls && !item.Name.LocalName.Contains('.'))
            .Select(item => item.Name.LocalName)
            .Distinct()
            .ToArray();
        var targets = demo.Descendants().Attributes("Tag").Select(tag => tag.Value).ToArray();
        Assert.NotEmpty(controlNames);
        Assert.Distinct(targets);
        // README is a curated visual abstract; Catalog.png remains mandatory in the full guide.
        var selected = Regex.Matches(readme, @"!\[[^\]]*\]\(([^)]+)\)")
            .Select(match => match.Groups[1].Value).ToArray();
        Assert.NotEmpty(selected);
        Assert.Distinct(selected);
        Assert.All(selected, path => Assert.Contains(path, targets.Append("Catalog").Select(name => $"screenshot/controls/{name}.png")));

        Assert.All(controlNames, name => Assert.Contains(name, targets));

        foreach (var name in targets.Append("Catalog"))
        {
            var screenshot = $"{name}.png";
            Assert.Contains($"](../screenshot/controls/{screenshot})", gallery);
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "screenshot", "controls", screenshot);

            Assert.True(
                File.Exists(path),
                $"Missing screenshot asset: {path}");

            var signature =
                File.ReadAllBytes(path)
                    .Take(8)
                    .ToArray();

            Assert.Equal(
                new byte[]
                {
                    0x89,
                    0x50,
                    0x4E,
                    0x47,
                    0x0D,
                    0x0A,
                    0x1A,
                    0x0A
                },
                signature);
        }
    }

    [Fact]
    public void StablePromotionDoesNotReintroducePaperSpeed()
    {
        var source =
            ReadAsset(
                "StripChartRecorder.cs");

        var readme =
            ReadAsset(
                "README.md");

        Assert.DoesNotContain(
            "PaperSpeed",
            source);

        Assert.DoesNotContain(
            "PaperSpeed",
            readme);
        Assert.DoesNotContain("PaperSpeed", ReadAsset("CONTROL_GUIDE.md"));
        Assert.DoesNotContain("PaperSpeed", ReadAsset("PACKAGE_USAGE.md"));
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
