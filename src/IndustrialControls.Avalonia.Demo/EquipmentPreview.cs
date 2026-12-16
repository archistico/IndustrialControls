using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Standalone real B1 captures. No changes to the live MainWindow catalog.
internal static class EquipmentPreview
{
    private sealed record Scenario(string Id, string Title, EquipmentKind Kind, EquipmentSnapshot Snapshot, bool ShowSpeed = true);
    private static EquipmentSnapshot S(EquipmentState state, SignalQuality quality, double? speed, SignalQuality speedQuality = SignalQuality.Good)
        => new(state, quality, speed, speedQuality);
    private static readonly Scenario[] Scenarios =
    [
        new("motor-running", "M-101 / MOTOR", EquipmentKind.Motor, S(EquipmentState.Running, SignalQuality.Good, 1450)),
        new("pump-stopped", "P-202 / PUMP", EquipmentKind.Pump, S(EquipmentState.Stopped, SignalQuality.Good, 0)),
        new("fan-starting", "F-303 / FAN", EquipmentKind.Fan, S(EquipmentState.Starting, SignalQuality.Good, 320)),
        new("motor-fault", "M-104 / MOTOR", EquipmentKind.Motor, S(EquipmentState.Fault, SignalQuality.Good, 1450, SignalQuality.Bad)),
        new("pump-uncertain", "P-205 / PUMP", EquipmentKind.Pump, S(EquipmentState.Stopping, SignalQuality.Uncertain, 250, SignalQuality.Uncertain)),
        new("fan-unavailable", "F-306 / FAN", EquipmentKind.Fan, EquipmentSnapshot.Default),
        new("overflow", "M-107 / MOTOR", EquipmentKind.Motor, S(EquipmentState.Running, SignalQuality.Bad, 100000)),
        new("hidden-speed", "P-208 / PUMP", EquipmentKind.Pump, S(EquipmentState.Stopping, SignalQuality.Good, 0), false),
        new("long-title", "F-309 / FAN — maintenance observation / verify independent equipment state and speed quality", EquipmentKind.Fan,
            S(EquipmentState.Unknown, SignalQuality.Good, null))
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var geometry = new List<string> { "scenario\tkind\twidth\theight\tcontained\tmatrix_capacity\tpassive\tsemantic" };
        var captures = new List<string> { "file\tdpi\tpixel_width\tpixel_height" };
        var stack = new StackPanel { Spacing = 10, Margin = new Thickness(10) };
        var faces = new List<(Scenario Scenario, EquipmentFace Face)>();
        foreach (var group in Scenarios.Chunk(3))
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            foreach (var scenario in group)
            {
                var face = new EquipmentFace { VerticalAlignment = VerticalAlignment.Top };
                face.Present(scenario.Title, scenario.Kind, scenario.Snapshot, scenario.ShowSpeed);
                row.Children.Add(face); faces.Add((scenario, face));
            }
            stack.Children.Add(row);
        }
        var root = new Border { Width = 1216, Background = new SolidColorBrush(Color.Parse("#24292B")), Child = stack, VerticalAlignment = VerticalAlignment.Top };
        var window = new Window { Content = root, Width = root.Width, Height = 1400, ShowActivated = false,
            ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
        var passed = true;
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); window.UpdateLayout();
            root.Measure(new Size(root.Width, double.PositiveInfinity));
            var size = new Size(root.Width, Math.Ceiling(root.DesiredSize.Height)); root.Arrange(new Rect(size));
            foreach (var (scenario, face) in faces)
            {
                var (line, ok) = Geometry(scenario, face); geometry.Add(line); passed &= ok;
            }
            foreach (var dpi in new[] { 96, 144, 192 })
            {
                var pixels = PixelSize.FromSize(size, dpi / 96d);
                var file = $"EquipmentIndicator-{dpi}dpi.png";
                using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                captures.Add(FormattableString.Invariant($"{file}\t{dpi}\t{pixels.Width}\t{pixels.Height}"));
            }
        }
        finally { window.Close(); }
        File.WriteAllLines(Path.Combine(directory, "geometry.tsv"), geometry);
        File.WriteAllLines(Path.Combine(directory, "captures.tsv"), captures);
        File.WriteAllText(Path.Combine(directory, "summary.txt"), $"revision=M16B1\nimages={captures.Count - 1}\nlayout_rows={geometry.Count - 1}\ngeometry_pass={passed}\nlibrary_sha256={Hash(typeof(EquipmentFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(EquipmentPreview).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\npreview_only=true\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"M16B1 capture: {directory}");
        if (!passed) throw new InvalidOperationException("M16B1 geometry failed; inspect geometry.tsv and PNGs.");
    }

    private static (string Line, bool Ok) Geometry(Scenario scenario, EquipmentFace face)
    {
        var parts = new List<Control> { face.TitlePart, face.Dial, face.Pilot, face.State, face.StateQuality };
        var matrices = new List<LedMatrixDial> { face.State, face.StateQuality };
        if (scenario.ShowSpeed) { parts.Add(face.Speed); parts.Add(face.SpeedQuality); matrices.Add(face.SpeedQuality); }
        var contained = parts.All(part => part.TranslatePoint(default, face) is Point p &&
            part.Bounds.Width > 0 && part.Bounds.Height > 0 && p.X >= -.5 && p.Y >= -.5 &&
            p.X + part.Bounds.Width <= face.Bounds.Width + .5 && p.Y + part.Bounds.Height <= face.Bounds.Height + .5);
        contained &= face.Dial.Bounds.Size == EquipmentDial.NominalSize;
        var capacity = matrices.All(m => { var l = LedMatrixLayout.CreateStandard(11, m.CharacterSpacing, m.Bounds.Width, m.Bounds.Height); return l.Cells == 11 && !l.IsTruncated && l.Pitch == 3.2; });
        var passive = !face.Focusable && !face.IsHitTestVisible && !face.Dial.Focusable && !face.Pilot.IsHitTestVisible;
        var semantic = face.Dial.Kind == scenario.Kind && face.Pilot.Pilot == scenario.Snapshot.Pilot && face.Pilot.Marker == scenario.Snapshot.Marker &&
            face.State.Text == scenario.Snapshot.StateText && face.StateQuality.Text == scenario.Snapshot.StateQualityText &&
            face.SpeedQuality.Text == scenario.Snapshot.SpeedQualityText && face.Speed.Text == scenario.Snapshot.SpeedText.PadLeft(5) + " rpm" &&
            face.SpeedGroup.IsVisible == scenario.ShowSpeed && face.SpeedQualityGroup.IsVisible == scenario.ShowSpeed;
        return (FormattableString.Invariant($"{scenario.Id}\t{scenario.Kind}\t{face.Bounds.Width:F2}\t{face.Bounds.Height:F2}\t{contained}\t{capacity}\t{passive}\t{semantic}"), contained && capacity && passive && semantic);
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
