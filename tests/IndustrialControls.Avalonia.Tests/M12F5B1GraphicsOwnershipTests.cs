using System.Reflection;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F5B1GraphicsOwnershipTests
{
    private static void CheckBrush(IBrush brush, string hex)
    {
        var solid = Assert.IsType<ImmutableSolidColorBrush>(brush);
        Assert.Equal(Color.Parse(hex), solid.Color);
        Assert.Equal(1d, solid.Opacity);
    }

    [Theory]
    [InlineData(typeof(TankDisplay))]
    [InlineData(typeof(ValveIndicator))]
    [InlineData(typeof(TankDial))]
    [InlineData(typeof(ValveDial))]
    [InlineData(typeof(IndustrialKnobDial))]
    [InlineData(typeof(IndustrialSwitchDial))]
    [InlineData(typeof(ToggleSwitchDial))]
    [InlineData(typeof(CounterDrumDial))]
    [InlineData(typeof(IndustrialSliderScale))]
    [InlineData(typeof(DeviationGaugeDial))]
    [InlineData(typeof(LevelMeterDial))]
    [InlineData(typeof(PidFaceplateBars))]
    [InlineData(typeof(PermissivePanelDial))]
    public Task FixedResourcesAreImmutable(Type type) => InWindow((_, _) =>
    {
        var fields = type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
        int checkedFields = 0;
        foreach (var field in fields)
        {
            if (typeof(IBrush).IsAssignableFrom(field.FieldType))
            {
                Assert.IsType<ImmutableSolidColorBrush>(field.GetValue(null));
                checkedFields++;
            }
            if (typeof(IPen).IsAssignableFrom(field.FieldType))
            {
                var pen = Assert.IsType<ImmutablePen>(field.GetValue(null));
                Assert.IsAssignableFrom<IImmutableBrush>(pen.Brush);
                checkedFields++;
            }
        }
        Assert.True(checkedFields > 0);
    });

    [Fact]
    public Task TankDefaultAndHostBrushAreIndependent() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var first = new TankDisplay { Width = 260, Height = 220, Value = 50 };
        var second = new TankDisplay { Width = 260, Height = 220, Value = 50 };
        host.Children.Add(first); host.Children.Add(second); window.UpdateLayout();
        CheckBrush(first.FillBrush, "#477E96");
        CheckBrush(second.FillBrush, "#477E96");
        var original = second.FillBrush;
        var supplied = new SolidColorBrush(Colors.Orange);
        first.FillBrush = supplied;
        window.UpdateLayout();
        var dial = Assert.Single(first.GetVisualDescendants().OfType<TankDial>());
        Assert.Same(supplied, first.FillBrush);
        Assert.Same(supplied, dial.FillBrush);
        supplied.Color = Colors.Blue;
        Assert.Same(supplied, dial.FillBrush);
        Assert.Equal(Colors.Blue, supplied.Color);
        Assert.Same(original, second.FillBrush);
        CheckBrush(second.FillBrush, "#477E96");
        first.ClearValue(TankDisplay.FillBrushProperty);
        window.UpdateLayout();
        CheckBrush(first.FillBrush, "#477E96");
        Assert.Same(first.FillBrush, dial.FillBrush);
    }, width: 500, height: 650);

    [Fact]
    public Task TankStateResourcesKeepColorsAndDoNotContaminateOtherInstance() => InWindow((_, _) =>
    {
        var first = new TankDisplay { Thresholds = new(10, 20, 80, 90, 2), Value = 50 };
        var second = new TankDisplay { Value = 50 };
        var normal = second.StatusBrush;
        CheckBrush(first.StatusBrush, "#58D46C");
        first.Value = 85; CheckBrush(first.StatusBrush, "#E3C83B");
        first.Value = 95; CheckBrush(first.StatusBrush, "#F14C4C");
        first.Quality = SignalQuality.Unavailable; CheckBrush(first.StatusBrush, "#A8ADA8");
        Assert.Equal(TankLevelState.Normal, second.LevelState);
        Assert.Same(normal, second.StatusBrush);
        CheckBrush(second.StatusBrush, "#58D46C");
    });

    [Fact]
    public Task ValveStateResourcesKeepColorsAndDoNotContaminateOtherInstance() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var first = new ValveIndicator { Width = 280, Height = 220, State = ValveState.Open };
        var second = new ValveIndicator { Width = 280, Height = 220, State = ValveState.Open };
        host.Children.Add(first); host.Children.Add(second); window.UpdateLayout();
        var dial = Assert.Single(first.GetVisualDescendants().OfType<ValveDial>());
        var normal = second.StatusBrush;
        CheckBrush(first.StatusBrush, "#58D46C");
        first.State = ValveState.Transit; CheckBrush(first.StatusBrush, "#E3C83B");
        first.State = ValveState.Fault; CheckBrush(first.StatusBrush, "#F14C4C");
        first.State = ValveState.Closed; CheckBrush(first.StatusBrush, "#A8ADA8");
        window.UpdateLayout();
        Assert.Same(first.StatusBrush, dial.StatusBrush);
        Assert.Same(normal, second.StatusBrush);
        CheckBrush(second.StatusBrush, "#58D46C");
    }, width: 500, height: 650);
}
