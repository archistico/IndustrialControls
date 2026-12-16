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

// Explicit visual fixtures, never wired to a host request command.
internal static class KeySwitchPreview
{
    private sealed record Scenario(string Id, KeySwitchConfiguration? Configuration, KeySwitchObservation Observation,
        KeySwitchStatus Status, bool Remove = false, string Reason = "");
    private static readonly KeySwitchConfiguration Two = KeySwitchConfiguration.Default;
    private static readonly KeySwitchConfiguration Three = new([new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
    private static KeySwitchObservation Good(int index = 0) => new(index, SignalQuality.Good, KeyPresence.Inserted, SignalQuality.Good);
    private static readonly Scenario[] Scenarios =
    [
        new("two-local", Two, Good(), KeySwitchStatus.Ready, true),
        new("two-remote", Two, Good(1), KeySwitchStatus.Ready),
        new("three-local", Three, Good(), KeySwitchStatus.Ready, true),
        new("three-maint", Three, Good(1), KeySwitchStatus.Ready),
        new("three-remote", Three, Good(2), KeySwitchStatus.Ready),
        new("blocked", Three, Good(), KeySwitchStatus.Blocked, false, "HOST INTERLOCK"),
        new("no-auth", Three, Good(1), KeySwitchStatus.NoAuthorization),
        new("key-out", Three, Good() with { Presence = KeyPresence.Absent }, KeySwitchStatus.KeyOut),
        new("key-unknown", Three, Good(2) with { KeyQuality = SignalQuality.Uncertain }, KeySwitchStatus.KeyUnknown),
        new("no-data", Three, KeySwitchObservation.Empty, KeySwitchStatus.NoData),
        new("bad-signal", Three, Good(1) with { PositionQuality = SignalQuality.Bad }, KeySwitchStatus.BadSignal),
        new("invalid-cfg", null, Good(), KeySwitchStatus.InvalidConfiguration),
        new("unavailable", Three, Good(2), KeySwitchStatus.Unavailable),
        new("long-reason", Three, Good(), KeySwitchStatus.Blocked, false, "Host denies request: pressure feedback is unavailable; verify the independent sensor quality before issuing a new request. ΔP / 位置"),
        new("custom-label", new([new("LOCAL Δ / 位置", true), new("REMOTE", false)]), Good(), KeySwitchStatus.Ready, true)
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var geometry = new List<string> { "width_dip\tscenario\tface_height\tposition_mode\tposition_full\tstatus_full\tcontained\tnonoverlap\tpassive" };
        var captures = new List<string> { "file\twidth_dip\tdpi\tpixel_width\tpixel_height" };
        var passed = true;
        foreach (var width in new[] { 340, 360, 480 })
        {
            var stack = new StackPanel { Spacing = 10, Margin = new Thickness(10) };
            var faces = new List<(Scenario Scenario, KeySwitchFace Face)>();
            foreach (var group in Scenarios.Chunk(3))
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                foreach (var scenario in group)
                {
                    var face = new KeySwitchFace { Width = width, VerticalAlignment = VerticalAlignment.Top };
                    face.Present("MODE SELECT", scenario.Configuration, scenario.Observation, scenario.Status, scenario.Remove, scenario.Reason);
                    row.Children.Add(face); faces.Add((scenario, face));
                }
                stack.Children.Add(row);
            }
            var root = new Border { Width = width * 3 + 40, Background = Brush.Parse("#1C1F21"), Child = stack, VerticalAlignment = VerticalAlignment.Top };
            var window = new Window { Content = root, Width = root.Width, Height = 1900, ShowActivated = false,
                ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
            try
            {
                window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); window.UpdateLayout();
                root.Measure(new Size(root.Width, double.PositiveInfinity));
                var size = new Size(root.Width, Math.Ceiling(root.DesiredSize.Height)); root.Arrange(new Rect(size));
                foreach (var (scenario, face) in faces)
                {
                    var (line, ok) = Geometry(width, scenario, face); geometry.Add(line); passed &= ok;
                }
                foreach (var dpi in new[] { 96, 144, 192 })
                {
                    var pixels = PixelSize.FromSize(size, dpi / 96d);
                    var file = $"KeySwitch-{width}dip-{dpi}dpi.png";
                    using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                    bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                    captures.Add(FormattableString.Invariant($"{file}\t{width}\t{dpi}\t{pixels.Width}\t{pixels.Height}"));
                }
            }
            finally { window.Close(); }
        }
        File.WriteAllLines(Path.Combine(directory, "geometry.tsv"), geometry);
        File.WriteAllLines(Path.Combine(directory, "captures.tsv"), captures);
        File.WriteAllText(Path.Combine(directory, "summary.txt"), $"revision=M14B1\nimages={captures.Count - 1}\nlayout_rows={geometry.Count - 1}\ngeometry_pass={passed}\nlibrary_sha256={Hash(typeof(KeySwitchFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(KeySwitchPreview).Assembly.Location)}\nvisual_approval=NOT_EVALUATED\npreview_only=true\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"M14B1 capture: {directory}");
        if (!passed) throw new InvalidOperationException("M14B1 geometry failed; inspect geometry.tsv and PNGs.");
    }

    private static (string Line, bool Ok) Geometry(int width, Scenario scenario, KeySwitchFace face)
    {
        Control Part(string name) => face.GetVisualDescendants().OfType<Control>().Single(c => c.Name == name);
        Rect RectOf(string name) { var p = Part(name); return new Rect(p.TranslatePoint(default, face)!.Value, p.Bounds.Size); }
        var parts = new[] { "PART_Title", "PART_Legends", "PART_Dial", "PART_Readout", "PART_Remove", "PART_Reason" }.Select(RectOf).ToArray();
        var contained = parts.All(r => r.Width > 0 && r.Height > 0 && r.Left >= -.5 && r.Top >= -.5 && r.Right <= face.Bounds.Width + .5 && r.Bottom <= face.Bounds.Height + .5);
        var nonoverlap = Enumerable.Range(1, parts.Length - 1).All(i => parts[i - 1].Bottom <= parts[i].Top + .5);
        bool Full(string name, string expected)
        {
            var d = (LedMatrixDial)Part(name);
            var layout = LedMatrixLayout.CreateStandard(expected.Length, d.CharacterSpacing, d.Bounds.Width, d.Bounds.Height);
            return d.IsEffectivelyVisible && d.Text == expected && layout.Cells == expected.Length && !layout.IsTruncated && layout.Pitch == 3.2 && d.CharacterSpacing == 1;
        }
        var fallback = (TextBlock)Part("PART_PositionFallback");
        var position = scenario.Id == "custom-label" ? fallback.IsEffectivelyVisible && fallback.Text == face.PositionText && !Part("PART_Position").IsEffectivelyVisible : Full("PART_Position", face.PositionText) && !fallback.IsEffectivelyVisible;
        var status = Full("PART_Status", face.StatusText);
        var remove = (Button)Part("PART_Remove");
        var passive = !face.IsHitTestVisible && !face.Focusable && !remove.IsHitTestVisible && !remove.Focusable && remove.Command is null;
        return (FormattableString.Invariant($"{width}\t{scenario.Id}\t{face.Bounds.Height:F2}\t{(fallback.IsEffectivelyVisible ? "text" : "matrix")}\t{position}\t{status}\t{contained}\t{nonoverlap}\t{passive}"), position && status && contained && nonoverlap && passive);
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
