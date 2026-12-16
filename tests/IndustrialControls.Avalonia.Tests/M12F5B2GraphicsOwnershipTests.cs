using System.Reflection;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F5B2GraphicsOwnershipTests
{
    private const BindingFlags StaticFields = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static void CheckPen(object? value)
    {
        var pen = Assert.IsType<ImmutablePen>(value);
        var brush = Assert.IsType<ImmutableSolidColorBrush>(pen.Brush);
        Assert.Equal(1d, brush.Opacity);
        // Compare default stroke semantics with the previous mutable Pen constructor.
        IPen original = new Pen(new SolidColorBrush(brush.Color), pen.Thickness);
        IPen current = pen;
        Assert.Equal(original.LineCap, current.LineCap);
        Assert.Equal(original.LineJoin, current.LineJoin);
        Assert.Equal(original.MiterLimit, current.MiterLimit);
        Assert.Equal(original.DashStyle, current.DashStyle);
    }

    [Theory]
    [InlineData(typeof(AnalysisChart))]
    [InlineData(typeof(TrendChart))]
    [InlineData(typeof(StripChartRecorder))]
    [InlineData(typeof(StateTimeline))]
    [InlineData(typeof(KeySwitchDial))]
    [InlineData(typeof(KeySwitchFace))]
    [InlineData(typeof(StackLightFace))]
    public Task FixedResourcesAreImmutable(Type type) => InWindow((_, _) =>
    {
        int checkedFields = 0;
        foreach (var field in type.GetFields(StaticFields))
        {
            if (typeof(IBrush).IsAssignableFrom(field.FieldType))
            {
                var brush = Assert.IsType<ImmutableSolidColorBrush>(field.GetValue(null));
                Assert.Equal(1d, brush.Opacity);
                checkedFields++;
            }
            else if (typeof(IPen).IsAssignableFrom(field.FieldType))
            {
                CheckPen(field.GetValue(null));
                checkedFields++;
            }
            else if (field.FieldType.IsArray && typeof(IPen).IsAssignableFrom(field.FieldType.GetElementType()!))
            {
                var pens = Assert.IsType<ImmutablePen[]>(field.GetValue(null));
                Assert.NotEmpty(pens);
                foreach (var pen in pens) CheckPen(pen);
                checkedFields++;
            }
        }
        Assert.True(checkedFields > 0);
    });

    [Theory]
    [InlineData(0, "#58D46C")]
    [InlineData(1, "#57A8E8")]
    [InlineData(2, "#D0B060")]
    [InlineData(3, "#D6A0DE")]
    public Task AnalysisTracePaletteAndWidthAreUnchanged(int index, string color) => InWindow((_, _) =>
    {
        var field = typeof(AnalysisChart).GetField("Traces", StaticFields)!;
        var pens = Assert.IsType<ImmutablePen[]>(field.GetValue(null));
        Assert.Equal(4, pens.Length);
        Assert.Equal(1.4, pens[index].Thickness);
        Assert.Equal(Color.Parse(color), Assert.IsType<ImmutableSolidColorBrush>(pens[index].Brush).Color);
    });

    [Fact]
    public Task ValveGeometryIsIndependentAndReusedAcrossRenders() => InWindow((window, host) =>
    {
        var first = new ValveDial { Width = 180, Height = 136, Kind = ValveKind.Butterfly };
        var second = new ValveDial { Width = 180, Height = 136, Kind = ValveKind.Control };
        host.Children.AddRange([first, second]);
        window.UpdateLayout();
        Assert.True(first.Bounds.Width > 0 && first.Bounds.Height > 0);
        Assert.True(second.Bounds.Width > 0 && second.Bounds.Height > 0);
        var field = typeof(ValveDial).GetField("_shapes", BindingFlags.Instance | BindingFlags.NonPublic)!;
        using var surface = new RenderTargetBitmap(new PixelSize(220, 220));
        using (var context = surface.CreateDrawingContext())
        {
            first.Render(context);
            second.Render(context);
        }
        var firstShapes = field.GetValue(first);
        var secondShapes = field.GetValue(second);
        Assert.NotNull(firstShapes);
        Assert.NotNull(secondShapes);
        Assert.NotSame(firstShapes, secondShapes);
        var fields = firstShapes!.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.Equal(4, fields.Length);
        foreach (var shape in fields)
        {
            var a = Assert.IsAssignableFrom<Geometry>(shape.GetValue(firstShapes));
            var b = Assert.IsAssignableFrom<Geometry>(shape.GetValue(secondShapes));
            Assert.NotSame(a, b);
            Assert.Equal(a.Bounds, b.Bounds);
        }
        first.Orientation = Orientation.Vertical;
        first.Width = 120;
        first.Height = 196;
        window.UpdateLayout();
        using (var context = surface.CreateDrawingContext())
        {
            second.Render(context);
            first.Render(context);
        }
        Assert.Same(firstShapes, field.GetValue(first));
        Assert.Same(secondShapes, field.GetValue(second));
    }, height: 500);

    [Fact]
    public Task SeparateThemeScopesAndHostOverrideRemainSupported() => InWindow((window, host) =>
    {
        var firstScope = new StackPanel();
        var secondScope = new StackPanel();
        firstScope.Styles.Add(new IndustrialControlsTheme());
        secondScope.Styles.Add(new IndustrialControlsTheme());
        var first = new IndustrialPanel { Header = "A" };
        var second = new IndustrialPanel { Header = "B" };
        firstScope.Children.Add(first);
        secondScope.Children.Add(second);
        host.Children.AddRange([firstScope, secondScope]);
        window.UpdateLayout();
        Assert.Equal(Color.Parse("#454A4E"), Assert.IsAssignableFrom<ISolidColorBrush>(first.Background).Color);
        Assert.Equal(Color.Parse("#454A4E"), Assert.IsAssignableFrom<ISolidColorBrush>(second.Background).Color);
        var supplied = new SolidColorBrush(Colors.Orange);
        firstScope.Resources["Industrial90.PanelBrush"] = supplied;
        window.UpdateLayout();
        Assert.Same(supplied, first.Background);
        Assert.Equal(Color.Parse("#454A4E"), Assert.IsAssignableFrom<ISolidColorBrush>(second.Background).Color);
        var explicitBrush = new SolidColorBrush(Colors.Blue);
        first.Background = explicitBrush;
        window.UpdateLayout();
        Assert.Same(explicitBrush, first.Background);
        Assert.Equal(Color.Parse("#454A4E"), Assert.IsAssignableFrom<ISolidColorBrush>(second.Background).Color);
    });

    [Fact]
    public void DiagramLimitDiagnosticReportsUtf16CodeUnits()
    {
        var error = Assert.Throws<JsonException>(() => DiagramJson.Deserialize(new string('é', 8_000_001)));
        Assert.Equal("Diagram exceeds the 8,000,000 UTF-16 code unit document limit.", error.Message);
    }
}
