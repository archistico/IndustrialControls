using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12F4F1VesselReadoutTests
{
    [Theory]
    [InlineData("HH — HIGH HIGH", 14, "HH — HIGH HIGH", "")]
    [InlineData("INVALID CONFIG / UNAVAILABLE", 14, "INVALID CONFIG", "UNAVAILABLE")]
    [InlineData("UNKNOWN / BAD", 12, "UNKNOWN", "BAD")]
    [InlineData("ENDPOINT MISMATCH", 12, "ENDPOINT", "MISMATCH")]
    [InlineData("UNCERTAIN POSITION", 12, "UNCERTAIN", "POSITION")]
    [InlineData("NO POSITION / UNAVAILABLE", 12, "NO POSITION", "UNAVAILABLE")]
    public void StatusRowsPreserveWordsAndReserveCells(string input, int cells, string first, string second)
    {
        var rows = VesselReadoutPresentation.Lines(input, cells);
        Assert.Equal(first.PadRight(cells), rows.Primary);
        Assert.Equal(second.PadRight(cells), rows.Secondary);
    }

    [Theory]
    [InlineData(160, 205, 1)]
    [InlineData(160, 205, 8)]
    [InlineData(280, 260, 1)]
    [InlineData(280, 260, 8)]
    public Task TankReadoutPreservesLevelFillAndQuality(double width, double height, int precision) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var tank = new TankDisplay { Width = width, Height = height, Unit = "cm", DecimalPlaces = precision,
            Value = 0, FillBrush = Brushes.SteelBlue, Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90) };
        host.Children.Add(tank); window.UpdateLayout();
        var number = Part<SevenSegmentDial>(tank, "PART_TankReadout");
        var dial = Assert.Single(tank.GetVisualDescendants().OfType<TankDial>());
        var bounds = number.Bounds;
        Assert.True(number.IsGaugeReadout);
        foreach (var (value, quality, state) in new[] { (0d, SignalQuality.Good, SevenSegmentState.Numeric),
            (95d, SignalQuality.Good, SevenSegmentState.Numeric), (42d, SignalQuality.Uncertain, SevenSegmentState.Numeric),
            (42d, SignalQuality.Unavailable, SevenSegmentState.Placeholder), (1e20, SignalQuality.Good, SevenSegmentState.Overflow) })
        {
            tank.Value = value; tank.Quality = quality; window.UpdateLayout();
            Assert.Equal(tank.FormattedValue, number.Text);
            Assert.Equal(state, number.Frame().State);
            Assert.Equal("cm", number.Frame().Unit);
            Assert.Equal(bounds, number.Bounds);
            Assert.Same(tank.Reading, dial.Reading);
            Assert.Same(tank.FillBrush, dial.FillBrush);
            CheckPair(tank, "PART_TankStatusPrimary", "PART_TankStatusSecondary",
                tank.StatusText.Split(" / ")[0], quality.ToString().ToUpperInvariant());
        }
        CheckOrder(tank, dial, Part<Border>(tank, "PART_TankReadoutWindow"), Part<Border>(tank, "PART_TankStatusWindow"));
    }, width: 600, height: 500);

    [Theory]
    [InlineData(140, 190, Orientation.Horizontal)]
    [InlineData(140, 190, Orientation.Vertical)]
    [InlineData(240, 220, Orientation.Horizontal)]
    [InlineData(240, 220, Orientation.Vertical)]
    public Task ValveStateAndAnalogPositionStayIndependent(double width, double height, Orientation orientation) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var valve = new ValveIndicator { Width = width, Height = height, Orientation = orientation, State = ValveState.Open,
            Position = 0, CheckEndPositions = true };
        host.Children.Add(valve); window.UpdateLayout();
        var number = Part<SevenSegmentDial>(valve, "PART_ValveReadout");
        var dial = Assert.Single(valve.GetVisualDescendants().OfType<ValveDial>());
        var bounds = number.Bounds;
        foreach (var (value, stateQuality, positionQuality) in new[] { (0d, SignalQuality.Good, SignalQuality.Good),
            (100d, SignalQuality.Bad, SignalQuality.Good), (42d, SignalQuality.Good, SignalQuality.Uncertain),
            (42d, SignalQuality.Good, SignalQuality.Unavailable), (112d, SignalQuality.Good, SignalQuality.Good) })
        {
            valve.Position = value; valve.StateQuality = stateQuality; valve.PositionQuality = positionQuality; window.UpdateLayout();
            Assert.Equal(valve.PositionText, number.Text);
            Assert.Equal(positionQuality == SignalQuality.Unavailable ? SevenSegmentState.Placeholder : SevenSegmentState.Numeric, number.Frame().State);
            Assert.Equal("%", number.Frame().Unit);
            Assert.Equal(bounds, number.Bounds);
            Assert.Same(valve.Reading, dial.Reading);
            Assert.Equal(ValveState.Open, valve.State);
            var position = positionQuality switch
            {
                SignalQuality.Uncertain => "UNCERTAIN",
                SignalQuality.Unavailable => "UNAVAILABLE",
                _ when valve.Reading.EndpointMismatch => "MISMATCH",
                _ => valve.PositionStatusText
            };
            CheckPair(valve, "PART_ValveStatePrimary", "PART_ValvePositionPrimary",
                valve.Reading.DisplayState.ToString().ToUpperInvariant(), position);
        }
        CheckOrder(valve, dial, Part<Border>(valve, "PART_ValveReadoutWindow"), Part<Border>(valve, "PART_ValveStateWindow"));
    }, width: 600, height: 500);

    [Fact]
    public Task HiddenPositionHidesEntireReadoutAndPreservesModel() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var valve = new ValveIndicator { Width = 180, Height = 190, State = ValveState.Closed, Position = 42 };
        host.Children.Add(valve); window.UpdateLayout();
        valve.ShowPosition = false; window.UpdateLayout();
        Assert.False(Part<StackPanel>(valve, "PART_ValvePositionGroup").IsVisible);
        Assert.False(Assert.Single(valve.GetVisualDescendants().OfType<ValveDial>()).ShowPosition);
        Assert.Equal(164d, valve.MinHeight);
        Assert.Equal(42d, valve.Position);
        valve.ShowPosition = true; window.UpdateLayout();
        Assert.True(Part<StackPanel>(valve, "PART_ValvePositionGroup").IsVisible);
        Assert.Equal(218d, valve.MinHeight);
        Assert.Equal("42.0 %", Part<SevenSegmentDial>(valve, "PART_ValveReadout").Text);
    });

    private static void CheckPair(Control owner, string firstName, string secondName, string primary, string secondary)
    {
        var first = Part<LedMatrixDial>(owner, firstName);
        var second = Part<LedMatrixDial>(owner, secondName);
        Assert.Equal(2, owner.GetVisualDescendants().OfType<LedMatrixDial>().Count());
        Assert.Equal(primary, first.Text.TrimEnd());
        Assert.Equal(secondary, second.Text.TrimEnd());
        var gap = second.TranslatePoint(default, first)!.Value.Y - 9 * LedMatrixLayout.NominalPitch;
        Assert.InRange(gap, 0, 4);
        foreach (var dial in new[] { first, second })
        {
            Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize);
            var layout = LedMatrixLayout.CreateStandard(dial.Text.TrimEnd().Length, dial.CharacterSpacing,
                dial.Bounds.Width, dial.Bounds.Height);
            Assert.Equal(dial.Text.TrimEnd().Length, layout.Cells);
            Assert.False(layout.IsTruncated);
        }
    }

    private static void CheckOrder(Control owner, params Control[] parts)
    {
        double previousBottom = 0;
        foreach (var part in parts)
        {
            var rect = new Rect(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
            Assert.True(rect.Width > 0 && rect.Height > 0);
            Assert.True(rect.Top >= previousBottom - .5 && rect.Bottom <= owner.Bounds.Height + .5);
            previousBottom = rect.Bottom;
        }
    }

    private static T Part<T>(Control parent, string name) where T : Control =>
        Assert.Single(parent.GetVisualDescendants().OfType<T>(), c => c.Name == name);
}
