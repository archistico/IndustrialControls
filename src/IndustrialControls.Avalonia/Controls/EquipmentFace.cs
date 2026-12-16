using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Internal static B1 face, with independent host observation readouts.</summary>
internal sealed class EquipmentFace : Border
{
    private static readonly ImmutableSolidColorBrush PanelBrush = new(Color.Parse("#383E40"));
    private static readonly ImmutableSolidColorBrush EdgeBrush = new(Color.Parse("#697174"));
    private static readonly ImmutableSolidColorBrush Recess = new(Color.Parse("#121817"));
    private static readonly ImmutableSolidColorBrush Ivory = new(Color.Parse("#E5E7DE"));
    private static readonly ImmutableSolidColorBrush NeutralText = new(Color.Parse("#C4CBC7"));
    private static readonly ImmutableSolidColorBrush SpeedBrush = new(Color.Parse("#D6EDBB"));
    internal EquipmentDial Dial { get; } = new();
    internal EquipmentPilotDial Pilot { get; } = new();
    internal TextBlock TitlePart { get; } = new() { FontSize = 14, FontWeight = FontWeight.Bold, Foreground = Ivory, TextWrapping = TextWrapping.Wrap, MinHeight = 19 };
    internal SevenSegmentDial Speed { get; } = new()
    {
        Digits = 5, LimitToDigits = true, Unit = "rpm", Height = 35, LedBrush = SpeedBrush,
        ShowInactiveSegments = true, IsHitTestVisible = false, Focusable = false
    };
    internal LedMatrixDial State { get; } = Matrix();
    internal LedMatrixDial StateQuality { get; } = Matrix();
    internal LedMatrixDial SpeedQuality { get; } = Matrix();
    internal StackPanel SpeedGroup { get; }
    internal StackPanel SpeedQualityGroup { get; }
    internal EquipmentSnapshot Snapshot { get; private set; } = EquipmentSnapshot.Default;
    internal string StatusSummary => Snapshot.StatusSummary;

    public EquipmentFace()
    {
        Width = 392; MinWidth = 392; HorizontalAlignment = HorizontalAlignment.Left;
        Focusable = false; IsHitTestVisible = false;
        Background = PanelBrush; BorderBrush = EdgeBrush; BorderThickness = new Thickness(2);
        CornerRadius = new CornerRadius(5); Padding = new Thickness(10);
        var root = new StackPanel { Spacing = 4 };
        root.Children.Add(new Border { Background = Recess, Padding = new Thickness(8, 4), Child = TitlePart });
        var mechanical = new Grid { ColumnDefinitions = new ColumnDefinitions("200,*"), Height = 112 };
        mechanical.Children.Add(Dial);
        var right = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
        right.Children.Add(Pilot);
        SpeedGroup = Band("SPEED", Speed);
        right.Children.Add(SpeedGroup); Grid.SetColumn(right, 1); mechanical.Children.Add(right);
        root.Children.Add(mechanical);
        root.Children.Add(Band("STATE", State)); root.Children.Add(Band("STATE QUALITY", StateQuality));
        SpeedQualityGroup = Band("SPEED QUALITY", SpeedQuality); root.Children.Add(SpeedQualityGroup);
        Child = root;
        Present("", EquipmentKind.Motor, EquipmentSnapshot.Default, true);
    }

    private static LedMatrixDial Matrix() => new()
    {
        MatrixSize = LedMatrixSize.Font7x9, CharacterSpacing = 1, MinHeight = 30,
        HorizontalAlignment = HorizontalAlignment.Stretch, LedBrush = Ivory,
        IsHitTestVisible = false, Focusable = false
    };
    private static StackPanel Band(string label, Control readout)
    {
        var band = new StackPanel { Spacing = 1 };
        band.Children.Add(new TextBlock { Text = label, FontSize = 10, Foreground = Ivory });
        band.Children.Add(new Border { Background = Recess, BorderBrush = EdgeBrush, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(2), Padding = new Thickness(5, 1), Child = readout });
        return band;
    }

    internal void Present(string title, EquipmentKind kind, EquipmentSnapshot snapshot, bool showSpeed)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        EquipmentSnapshot.ValidateKind(kind);
        Snapshot = snapshot;
        TitlePart.Text = title ?? "";
        Dial.Present(kind); Pilot.Present(snapshot);
        // Fixed five cells: blank leading glyphs do not invent zeros or change segment scale.
        Speed.Text = snapshot.SpeedText.PadLeft(5) + " rpm";
        State.Text = snapshot.StateText; StateQuality.Text = snapshot.StateQualityText;
        SpeedQuality.Text = snapshot.SpeedQualityText;
        State.LedBrush = snapshot.EffectiveStateQuality == SignalQuality.Good && snapshot.Pilot != EquipmentPilot.Neutral
            ? new ImmutableSolidColorBrush(Pilot.LensColor) : NeutralText;
        StateQuality.LedBrush = NeutralText; SpeedQuality.LedBrush = NeutralText;
        SpeedGroup.IsVisible = showSpeed; SpeedQualityGroup.IsVisible = showSpeed;
        MinHeight = showSpeed ? 324 : 270;
    }
}
