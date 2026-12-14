using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Layout;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Template-only channel readouts, arranged in actual DIP rather than scaled with the bar.</summary>
internal sealed class LevelMeterReadouts : StackPanel
{
    public static readonly StyledProperty<IReadOnlyList<LevelMeterReading>> ReadingsProperty =
        AvaloniaProperty.Register<LevelMeterReadouts, IReadOnlyList<LevelMeterReading>>(nameof(Readings), Array.Empty<LevelMeterReading>());
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<LevelMeterReadouts, string>(nameof(Unit), "%");
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<LevelMeterReadouts, int>(nameof(DecimalPlaces), 1);
    public IReadOnlyList<LevelMeterReading> Readings { get => GetValue(ReadingsProperty); set => SetValue(ReadingsProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    private static readonly IBrush BackgroundBrush = Brush.Parse("#060806"), Edge = Brush.Parse("#101213"),
        White = Brush.Parse("#E5E7DE"), Muted = Brush.Parse("#A8ADA8"), Amber = Brush.Parse("#E3C83B"), Red = Brush.Parse("#F14C4C");
    private readonly List<(TextBlock Label, SevenSegmentDial Number, LedMatrixDial Status)> _parts = [];
    static LevelMeterReadouts()
    {
        ReadingsProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
        UnitProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
        DecimalPlacesProperty.Changed.AddClassHandler<LevelMeterReadouts>((c, _) => c.Refresh());
    }
    public LevelMeterReadouts() { Spacing = 5; IsHitTestVisible = false; }
    private static Border Face(Control child, double height) => new()
    {
        Background = BackgroundBrush, BorderBrush = Edge, BorderThickness = new Thickness(1),
        Padding = new Thickness(4, 2), Height = height, ClipToBounds = true, Child = child
    };
    private void Refresh()
    {
        // Peak updates and incoming samples reuse the same visual children.
        if (_parts.Count != Readings.Count)
        {
            Children.Clear(); _parts.Clear();
            foreach (var _ in Readings)
            {
                var label = new TextBlock { Foreground = White, FontSize = 11, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                var number = new SevenSegmentDial { Brightness = 1, LedBrush = White, LimitToDigits = true, IsHitTestVisible = false };
                var status = new LedMatrixDial { MatrixSize = LedMatrixSize.Font7x9, Brightness = 1, IsHitTestVisible = false };
                var heading = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), ColumnSpacing = 6 };
                heading.Children.Add(label);
                var numberFace = Face(number, 40); Grid.SetColumn(numberFace, 1); heading.Children.Add(numberFace);
                var row = new StackPanel { Spacing = 3 }; row.Children.Add(heading); row.Children.Add(Face(status, 80));
                Children.Add(row); _parts.Add((label, number, status));
            }
        }
        for (var i = 0; i < Readings.Count; i++)
        {
            var reading = Readings[i]; var (label, number, status) = _parts[i];
            label.Text = reading.Label;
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
