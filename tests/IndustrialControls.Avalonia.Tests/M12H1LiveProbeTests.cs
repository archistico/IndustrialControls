using Avalonia.Headless;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12H1LiveProbeTests
{
    [Theory]
    [InlineData("L00")]
    [InlineData("L08")]
    public async Task EarlyCloseDoesNotCertifyAnIncompleteWindow(string scenario)
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            var dir = Directory.CreateTempSubdirectory();
            var probe = new H1LiveProbe(scenario, dir.FullName);
            var window = probe.CreateWindow();
            try
            {
                window.Show();
                if (scenario == "L00") Assert.Null(window.Content);
                else Assert.IsType<IndustrialDiagram>(window.Content);
            }
            finally
            {
                window.Close();
                File.Delete(Path.Combine(dir.FullName, "started.txt"));
                dir.Delete();
            }
            Assert.False(probe.Completed);
        }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public void DiagramHasFixedGridAndTopology()
    {
        var document = new H1Diagram().Document;
        Assert.Empty(document.Validate());
        Assert.Equal(32, document.Nodes.Count);
        Assert.Equal(36, document.Connections.Count);
        for (int i = 0; i < 32; i++)
        {
            Assert.Equal(180 + i % 8 * 200, document.Nodes[i].X);
            Assert.Equal(180 + i / 8 * 180, document.Nodes[i].Y);
        }
        for (int i = 0; i < 36; i++)
        {
            int from = i < 31 ? i : i - 31;
            Assert.Equal($"N{from}", document.Connections[i].SourceId);
            Assert.Equal($"N{from + (i < 31 ? 1 : 8)}", document.Connections[i].TargetId);
        }
    }

    [Fact]
    public void EachBlockPublishesOneRevisionWithNoGeometryChange()
    {
        var fixture = new H1Diagram();
        var doc = fixture.Document;
        var revision = doc.Revision;
        var geometry = doc.GeometryRevision;
        for (int k = 0; k < 600; k++)
        {
            fixture.Apply(k);
            Assert.Equal(revision + k + 1, doc.Revision);
        }
        Assert.Equal(geometry, doc.GeometryRevision);
        Assert.Equal("99", doc.Nodes[0].ValueText);
        Assert.Equal("0", doc.Nodes[1].ValueText);
        Assert.Equal("30", doc.Nodes[31].ValueText);
        Assert.Empty(doc.Validate());
    }

    [Fact]
    public void DeadlinesFollowElapsedTimeWithoutReplayingMissedTicks()
    {
        Assert.Equal(0, H1LiveProbe.Due(0));
        Assert.Equal(0, H1LiveProbe.Due(99.999));
        Assert.Equal(1, H1LiveProbe.Due(100));
        Assert.Equal(8, H1LiveProbe.Due(850));
        Assert.Equal(599, H1LiveProbe.Due(59999.99));
        Assert.Equal(-1, H1LiveProbe.Due(60000));
    }

    [Fact]
    public void ProbeRejectsExistingEvidenceBeforeCreatingWindow()
    {
        var dir = Directory.CreateTempSubdirectory();
        var path = Path.Combine(dir.FullName, "summary.json");
        try
        {
            File.WriteAllText(path, "old");
            Assert.Throws<IOException>(() => new H1LiveProbe("L00", dir.FullName).CreateWindow());
            Assert.Equal("old", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
            dir.Delete();
        }
    }
}
