using System.Reflection;
using System.Xml.Linq;
using IndustrialControls.Avalonia;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9ReleaseCandidateTests
{
    private static string Asset(string name) => File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Assets", name));

    [Fact]
    public void PackageAndAssemblyMetadataAgree()
    {
        var properties = XDocument.Parse(Asset("IndustrialControls.Avalonia.csproj"))
            .Root!.Element("PropertyGroup")!;
        var assembly = typeof(IndustrialControlsRelease).Assembly;
        Assert.Equal(IndustrialControlsRelease.Version, (string?)properties.Element("Version"));
        Assert.Equal("1.2.0-dev.1", IndustrialControlsRelease.Version);
        Assert.Equal(new Version(1, 0, 0, 0), assembly.GetName().Version);
        Assert.Equal("1.0.0.0", (string?)properties.Element("AssemblyVersion"));
        Assert.Equal("1.2.0.0", (string?)properties.Element("FileVersion"));
        Assert.Equal("1.2.0.0", assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version);
        Assert.Equal(IndustrialControlsRelease.Version,
            assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]);
    }

    [Fact]
    public void ConsumerPinsExactCandidateAndChecksAssemblyIdentity()
    {
        var consumer = Asset("validate-package-consumer.ps1");
        Assert.Contains("Version=\"[$expectedVersion]\"", consumer);
        Assert.Contains("AssemblyFileVersionAttribute", consumer);
        Assert.Contains("AssemblyInformationalVersionAttribute", consumer);
        Assert.Contains("<packageSourceMapping>", consumer);
    }

    [Fact]
    public void FullGatePreservesEvidenceAndDoesNotPublish()
    {
        var gate = Asset("validate.ps1");
        Assert.Contains("'--no-incremental'", gate);
        Assert.Contains("m10-package-validation", gate);
        Assert.Contains("packages.sha256", gate);
        Assert.Contains("validate-package-consumer.ps1", gate);
        Assert.DoesNotContain("Remove-Item -Recurse", gate);
        Assert.DoesNotContain("'push'", gate);
        Assert.Contains("release approval pending", gate);
    }

    [Fact]
    public void DemoDoesNotClaimStableOrCompletedCandidate()
    {
        var demo = Asset("DemoMainWindow.axaml");
        Assert.Contains("INDUSTRIALCONTROLS.AVALONIA 1.2.0-DEV.1", demo);
        Assert.Contains("VALIDATION PENDING", demo);
        Assert.DoesNotContain("1.0.0-RC.3", demo);
    }
}
