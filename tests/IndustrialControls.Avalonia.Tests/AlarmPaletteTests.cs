using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class AlarmPaletteTests
{
    [Theory]
    [InlineData(AlarmPriority.Advisory, DiagramAlarmSeverity.Advisory, "#57A8E8")]
    [InlineData(AlarmPriority.Caution, DiagramAlarmSeverity.Caution, "#F2DD4B")]
    [InlineData(AlarmPriority.Warning, DiagramAlarmSeverity.Warning, "#FFB238")]
    [InlineData(AlarmPriority.Critical, DiagramAlarmSeverity.Critical, "#F14C4C")]
    public Task PriorityChangesUseTheSameColorAcrossViews(
        AlarmPriority priority, DiagramAlarmSeverity severity, string hex) => InWindow((_, _) =>
    {
        var indicator = new BacklitAlarmIndicator();
        var annunciator = new AlarmAnnunciator();
        var brush = Assert.IsAssignableFrom<ISolidColorBrush>(AlarmPalette.For(severity));
        Assert.Equal(Color.Parse(hex), brush.Color);
        indicator.Priority = annunciator.Priority = priority;
        Assert.Equal(brush.Color, Assert.IsType<SolidColorBrush>(indicator.DisplayBrush).Color);
        Assert.Same(brush, annunciator.PriorityBrush);
        Assert.Equal(brush.Color, annunciator.PriorityColor);
        indicator.Priority = annunciator.Priority = AlarmPriority.Warning;
        Assert.Same(AlarmPalette.For(DiagramAlarmSeverity.Warning), annunciator.PriorityBrush);
        Assert.Equal(annunciator.PriorityColor, Assert.IsType<SolidColorBrush>(indicator.DisplayBrush).Color);
    });

    [Fact]
    public Task DiagramRendersAllPrioritiesAndClearsWithoutChangingAcknowledgment() =>
        InWindow((window, host) =>
        {
            var document = new DiagramDocument();
            var node = new DiagramNode("pump") { X = 10, Y = 10, Width = 180, Height = 90 };
            document.Nodes.Add(node);
            var diagram = new IndustrialDiagram { Document = document, Width = 240, Height = 140 };
            host.Children.Add(diagram);
            window.UpdateLayout();
            using var surface = new RenderTargetBitmap(new PixelSize(240, 140));
            foreach (var acknowledged in new[] { false, true })
            {
                node.IsAlarmAcknowledged = acknowledged;
                foreach (var severity in Enum.GetValues<DiagramAlarmSeverity>().Reverse())
                {
                    node.AlarmSeverity = severity;
                    using var context = surface.CreateDrawingContext();
                    diagram.Render(context);
                    Assert.Equal(acknowledged, node.IsAlarmAcknowledged);
                }
            }
            Assert.Null(AlarmPalette.For(DiagramAlarmSeverity.None));
        });
}
