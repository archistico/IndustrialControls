using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Real static Avalonia captures, separate from the registered live catalog.
internal static class StackLightPreview
{
    private sealed record Scenario(string Id, StackLightSnapshot Snapshot, bool ShowLegend = true);
    private static StackLightModule Module(string id, string label, IndustrialLampColor color, StackLightMode mode,
        SignalQuality quality = SignalQuality.Good) => new(id, label, color, mode, quality);
    private static readonly Scenario[] Scenarios =
    [
        new("one", new([Module("r", "TRIP", IndustrialLampColor.Red, StackLightMode.Fault)])),
        new("two", new([Module("y", "WARN", IndustrialLampColor.Yellow, StackLightMode.FlashFast),
            Module("b", "SERVICE", IndustrialLampColor.Blue, StackLightMode.Unknown)])),
        new("approved-three", new([Module("r", "TRIP", IndustrialLampColor.Red, StackLightMode.Off),
            Module("a", "WARNING", IndustrialLampColor.Amber, StackLightMode.Steady),
            Module("g", "RUN", IndustrialLampColor.Green, StackLightMode.Steady)])),
        new("four", new([Module("w", "READY", IndustrialLampColor.White, StackLightMode.Steady, SignalQuality.Uncertain),
            Module("r", "TRIP", IndustrialLampColor.Red, StackLightMode.Steady, SignalQuality.Bad),
            Module("g", "RUN", IndustrialLampColor.Green, StackLightMode.Steady, SignalQuality.Unavailable),
            Module("a", "WARN", IndustrialLampColor.Amber, StackLightMode.FlashSlow)])),
        new("five", new([Module("r", "TRIP", IndustrialLampColor.Red, StackLightMode.Steady),
            Module("a", "WARN", IndustrialLampColor.Amber, StackLightMode.Steady),
            Module("g", "RUN", IndustrialLampColor.Green, StackLightMode.Steady),
            Module("b", "SERVICE", IndustrialLampColor.Blue, StackLightMode.Steady),
            Module("w", "READY", IndustrialLampColor.White, StackLightMode.Steady)])),
        new("long-label", new([Module("a", "Maintenance observation Δ / 位置 — verify independent signal quality before use", IndustrialLampColor.Amber, StackLightMode.Off)])),
        new("no-legend", new([Module("y", "WARN", IndustrialLampColor.Yellow, StackLightMode.Off),
            Module("b", "SERVICE", IndustrialLampColor.Blue, StackLightMode.Steady)]), false)
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var geometry = new List<string> { "orientation\tscenario\tcount\twidth\theight\tcontained\tlegend_complete\tpassive\tmechanical_size" };
        var captures = new List<string> { "file\torientation\tdpi\tpixel_width\tpixel_height" };
        var passed = true;
        foreach (var orientation in new[] { Orientation.Vertical, Orientation.Horizontal })
        {
            var stack = new StackPanel { Spacing = 10, Margin = new Thickness(10) };
            var faces = new List<(Scenario Scenario, StackLightFace Face)>();
            foreach (var group in Scenarios.Chunk(3))
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                foreach (var scenario in group)
                {
                    var face = new StackLightFace { Width = 360, VerticalAlignment = VerticalAlignment.Top };
                    face.Present(scenario.Id.ToUpperInvariant(), scenario.Snapshot, orientation, scenario.ShowLegend);
                    row.Children.Add(face); faces.Add((scenario, face));
                }
                stack.Children.Add(row);
            }
            var root = new Border { Width = 1120, Background = Brush.Parse("#1C1F21"), Child = stack, VerticalAlignment = VerticalAlignment.Top };
            var window = new Window { Content = root, Width = root.Width, Height = 1600, ShowActivated = false,
                ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
            try
            {
                window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); window.UpdateLayout();
                root.Measure(new Size(root.Width, double.PositiveInfinity));
                var size = new Size(root.Width, Math.Ceiling(root.DesiredSize.Height)); root.Arrange(new Rect(size));
                foreach (var (scenario, face) in faces)
                {
                    var (line, ok) = Geometry(orientation, scenario, face); geometry.Add(line); passed &= ok;
                }
                foreach (var dpi in new[] { 96, 144, 192 })
                {
                    var pixels = PixelSize.FromSize(size, dpi / 96d);
                    var file = $"StackLight-{orientation.ToString().ToLowerInvariant()}-{dpi}dpi.png";
                    using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                    bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                    captures.Add(FormattableString.Invariant($"{file}\t{orientation}\t{dpi}\t{pixels.Width}\t{pixels.Height}"));
                }
            }
            finally { window.Close(); }
        }
        File.WriteAllLines(Path.Combine(directory, "geometry.tsv"), geometry);
        File.WriteAllLines(Path.Combine(directory, "captures.tsv"), captures);
        File.WriteAllText(Path.Combine(directory, "summary.txt"), $"revision=M15B1\nimages={captures.Count - 1}\nlayout_rows={geometry.Count - 1}\ngeometry_pass={passed}\nlibrary_sha256={Hash(typeof(StackLightFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(StackLightPreview).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\npreview_only=true\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"M15B1 capture: {directory}");
        if (!passed) throw new InvalidOperationException("M15B1 geometry failed; inspect geometry.tsv and PNGs.");
    }

    private static (string Line, bool Ok) Geometry(Orientation orientation, Scenario scenario, StackLightFace face)
    {
        Rect Relative(Control part) => new(part.TranslatePoint(default, face)!.Value, part.Bounds.Size);
        var parts = face.Legends.Cast<Control>().Append(face.Dial).Append(face.TitlePart!).Select(Relative).ToArray();
        var contained = parts.All(r => r.Width > 0 && r.Height > 0 && r.Left >= -.5 && r.Top >= -.5 &&
            r.Right <= face.Bounds.Width + .5 && r.Bottom <= face.Bounds.Height + .5);
        var complete = face.Legends.Count == (scenario.ShowLegend ? scenario.Snapshot.Modules.Count : 0) &&
            face.Legends.Select((legend, i) => ((TextBlock)legend.Children[0]).Text ==
                (face.LegendBelow ? $"{i + 1}. " : "") + scenario.Snapshot.Modules[i].Label &&
                ((TextBlock)legend.Children[1]).Text == scenario.Snapshot.Modules[i].StatusText).All(x => x);
        var body = Relative(face.Dial);
        var separate = face.Legends.All(l => orientation == Orientation.Horizontal || face.LegendBelow
            ? Relative(l).Top >= body.Bottom - .5 : Relative(l).Left >= body.Right - .5);
        contained &= separate;
        var passive = !face.IsHitTestVisible && !face.Focusable && !face.Dial.IsHitTestVisible && !face.Dial.Focusable;
        var length = 52 * scenario.Snapshot.Modules.Count + 20;
        var expected = orientation == Orientation.Vertical ? new Size(80, length) : new Size(length, 80);
        var mechanical = face.Dial.Bounds.Size == expected;
        return (FormattableString.Invariant($"{orientation}\t{scenario.Id}\t{scenario.Snapshot.Modules.Count}\t{face.Bounds.Width:F2}\t{face.Bounds.Height:F2}\t{contained}\t{complete}\t{passive}\t{mechanical}"), contained && complete && passive && mechanical);
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
