using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Numeric and status readouts for each channel.</summary>
internal sealed class LevelMeterReadouts : UniformGrid
{
    public static readonly StyledProperty<IReadOnlyList<LevelMeterReading>> ReadingsProperty =
        AvaloniaProperty.Register<LevelMeterReadouts, IReadOnlyList<LevelMeterReading>>(nameof(Readings), Array.Empty<LevelMeterReading>());
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<LevelMeterReadouts, string>(nameof(Unit), "%");
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<LevelMeterReadouts, int>(nameof(DecimalPlaces), 1);
    public IReadOnlyList<LevelMeterReading> Readings { get => GetValue(ReadingsProperty); set => SetValue(ReadingsProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    private static IBrush BrushOf(string color) => new ImmutableSolidColorBrush(Color.Parse(color));
    private static readonly IBrush BackgroundBrush = BrushOf("#060806"), Edge = BrushOf("#101213"),
        White = BrushOf("#E5E7DE"), Muted = BrushOf("#A8ADA8"), Amber = BrushOf("#E3C83B"), Red = BrushOf("#F14C4C");
    private readonly List<(SevenSegmentDial Number, LedMatrixDial Status)> _parts = [];
    static LevelMeterReadouts()
    {
        ReadingsProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
        UnitProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
        DecimalPlacesProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
    }
    private static readonly int StatusCells = "OVER RANGE".Length;
    internal static readonly double HorizontalWidth = Math.Ceiling(
        LedMatrixLayout.ContentColumns(StatusCells, 7, 0) * LedMatrixLayout.NominalPitch) + 12;

    internal void SetHorizontal(bool horizontal)
    {
        foreach (var (_, status) in _parts)
            status.ScrollCells = horizontal ? StatusCells : 0;
    }

    internal const int ChannelHeight = 76;
    internal const int Gap = 4;

    public LevelMeterReadouts()
    {
        RowSpacing = ColumnSpacing = Gap;
        IsHitTestVisible = false;
    }

    private void Refresh()
    {
        // Peak updates and incoming samples reuse the same visual children.
        if (_parts.Count != Readings.Count)
        {
            Children.Clear(); _parts.Clear();
            foreach (var _ in Readings)
            {
                var number = new SevenSegmentDial { Height = 39, Brightness = 1, LedBrush = White, LimitToDigits = true };
                var status = new LedMatrixDial { CharacterSpacing = 0, Brightness = 1 };
                var lines = new StackPanel { Spacing = 3 };
                lines.Children.Add(number);
                lines.Children.Add(status);
                Children.Add(new Border
                {
                    Background = BackgroundBrush, BorderBrush = Edge, BorderThickness = new Thickness(1),
                    Padding = new Thickness(4, 1), MinHeight = ChannelHeight, ClipToBounds = true,
                    VerticalAlignment = VerticalAlignment.Center, Child = lines
                });
                _parts.Add((number, status));
            }
        }
        for (var i = 0; i < Readings.Count; i++)
        {
            var reading = Readings[i];
            var (number, status) = _parts[i];
            number.Digits = GaugeReadoutPresentation.Digits(DecimalPlaces);
            number.Unit = Unit;
            number.Text = LevelMeter.Format(reading, DecimalPlaces, Unit);
            status.Text = LevelMeter.StatusLabel(reading);
            status.LedBrush = !reading.Fraction.HasValue ? (reading.Quality == SignalQuality.Bad ? Red : Muted) :
                reading.Status is LevelMeterStatus.Overload or LevelMeterStatus.AboveRange ? Red :
                reading.Status is LevelMeterStatus.Warning or LevelMeterStatus.BelowRange || reading.Quality == SignalQuality.Uncertain ? Amber : White;
        }
    }
}

/// <summary>Reserve room for the bars even when a long diagnostic arrives in a narrow host.</summary>
internal sealed class LevelMeterPanel : DockPanel
{
    // The Viewbox measures its child with infinite space. Use the actual host width for docking.
    public static readonly StyledProperty<double> HostWidthProperty =
        AvaloniaProperty.Register<LevelMeterPanel, double>(nameof(HostWidth));
    public double HostWidth { get => GetValue(HostWidthProperty); set => SetValue(HostWidthProperty, value); }
    static LevelMeterPanel() => AffectsMeasure<LevelMeterPanel>(HostWidthProperty);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 2 && Children[0] is LevelMeterReadouts readouts && Children[1] is LevelMeterDial dial)
        {
            var horizontal = dial.Orientation == Orientation.Horizontal;
            var side = horizontal && HostWidth >= 600;
            readouts.SetHorizontal(horizontal && readouts.IsVisible);
            readouts.Columns = dial.Orientation == Orientation.Vertical ? Math.Max(1, dial.Readings.Count) : 1;
            SetDock(readouts, side ? Dock.Right : Dock.Bottom);
            // Stable design widths keep the scale unchanged when the status text changes.
            readouts.Width = horizontal ? LevelMeterReadouts.HorizontalWidth :
                250 * readouts.Columns + LevelMeterReadouts.Gap * (readouts.Columns - 1);
        }
        return base.MeasureOverride(availableSize);
    }
}
