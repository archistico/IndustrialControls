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

// B1 only: no host commands or live gesture simulation; all states are explicit fixtures.
internal static class CommandConfirmPreview
{
    private sealed record Scenario(string Id, CommandConfirmState State, bool Blocked = false, string Reason = "");
    private static readonly Scenario[] Scenarios =
    [
        new("ready", CommandConfirmState.Ready), new("armed", CommandConfirmState.Armed),
        new("unavailable", CommandConfirmState.Unavailable), new("dispatching", CommandConfirmState.Dispatching),
        new("blocked", CommandConfirmState.Unavailable, true, "HOST INTERLOCK"),
        new("long-reason", CommandConfirmState.Unavailable, true,
            "Host denies request: pressure feedback is unavailable; verify the independent sensor quality before issuing a new request. ΔP / 位置")
    ];

    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var geometry = new List<string> { "width_dip\tscenario\tface_height\tstatus_mode\tstatus_width\tstatus_height\tcontained\tnonoverlap\tfull_status" };
        var captures = new List<string> { "file\twidth_dip\tdpi\tpixel_width\tpixel_height" };
        foreach (var width in new[] { 280, 360, 480 })
        {
            var stack = new StackPanel { Spacing = 10, Margin = new Thickness(10) };
            var faces = new List<(Scenario Scenario, CommandConfirmFace Face)>();
            foreach (var group in Scenarios.Chunk(2))
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                foreach (var scenario in group)
                {
                    var face = new CommandConfirmFace { Title = "PUMP START REQUEST", Width = width,
                        PreviewState = scenario.State, IsBlocked = scenario.Blocked, InterlockReason = scenario.Reason,
                        VerticalAlignment = VerticalAlignment.Top };
                    faces.Add((scenario, face)); row.Children.Add(face);
                }
                stack.Children.Add(row);
            }
            var root = new Border { Width = width * 2 + 30, Background = Brush.Parse("#1C1F21"), Child = stack, VerticalAlignment = VerticalAlignment.Top };
            var window = new Window { Content = root, Width = root.Width, Height = 1150,
                ShowActivated = false, ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
            try
            {
                window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); window.UpdateLayout();
                root.Measure(new Size(root.Width, double.PositiveInfinity));
                var size = new Size(root.Width, Math.Ceiling(root.DesiredSize.Height));
                root.Arrange(new Rect(size));
                foreach (var (scenario, face) in faces)
                    geometry.Add(Geometry(width, scenario, face));
                foreach (var dpi in new[] { 96, 144, 192 })
                {
                    var pixels = PixelSize.FromSize(size, dpi / 96d);
                    var file = $"CommandConfirmButton-{width}dip-{dpi}dpi.png";
                    using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                    bitmap.Render(root); bitmap.Save(Path.Combine(directory, file));
                    captures.Add(FormattableString.Invariant($"{file}\t{width}\t{dpi}\t{pixels.Width}\t{pixels.Height}"));
                }
            }
            finally { window.Close(); }
        }
        File.WriteAllLines(Path.Combine(directory, "geometry.tsv"), geometry);
        File.WriteAllLines(Path.Combine(directory, "captures.tsv"), captures);
        File.WriteAllText(Path.Combine(directory, "summary.txt"),
            $"revision=M13B2 (R3 face)\nimages={captures.Count - 1}\nlayout_rows={geometry.Count - 1}\n" +
            $"library_sha256={Hash(typeof(CommandConfirmFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(CommandConfirmPreview).Assembly.Location)}\n" +
            "visual_approval=NOT_EVALUATED\npreview_only=true\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"M13B1 capture: {directory}");
    }

    private static string Geometry(int width, Scenario scenario, CommandConfirmFace face)
    {
        Control Part(string name) => face.GetVisualDescendants().OfType<Control>().Single(c => c.Name == name);
        Rect RectOf(string name)
        {
            var part = Part(name);
            return new Rect(part.TranslatePoint(default, face)!.Value, part.Bounds.Size);
        }
        var rects = new[] { "PART_Title", "PART_Arm", "PART_Execute", "PART_StatusWindow", "PART_Cancel", "PART_Reason" }.Select(RectOf).ToArray();
        var contained = rects.All(r => r.Width > 0 && r.Height > 0 && r.Left >= -.5 && r.Top >= -.5 && r.Right <= face.Bounds.Width + .5 && r.Bottom <= face.Bounds.Height + .5);
        var nonoverlap = rects[0].Bottom <= rects[1].Top + .5 && rects[1].Right <= rects[2].Left + .5 &&
            Math.Max(rects[1].Bottom, rects[2].Bottom) <= rects[3].Top + .5 && rects[3].Bottom <= rects[4].Top + .5 && rects[4].Bottom <= rects[5].Top + .5;
        var dial = (LedMatrixDial)Part("PART_Status");
        var fallback = (TextBlock)Part("PART_StatusFallback");
        var matrix = dial.IsEffectivelyVisible;
        var status = matrix ? dial.Bounds.Size : fallback.Bounds.Size;
        var layout = matrix ? LedMatrixLayout.CreateStandard(dial.Text.Length, dial.CharacterSpacing, status.Width, status.Height) : default;
        var full = matrix && !fallback.IsEffectivelyVisible && dial.Text == face.StatusText && layout.Cells == dial.Text.Length && !layout.IsTruncated && layout.Pitch == LedMatrixLayout.NominalPitch;
        return FormattableString.Invariant($"{width}\t{scenario.Id}\t{face.Bounds.Height:F2}\t{(matrix ? "matrix" : "text")}\t{status.Width:F2}\t{status.Height:F2}\t{contained}\t{nonoverlap}\t{full}");
    }

    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
