using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class CrtPreview
{
    internal static void Run(string directory)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var buffer = new CrtTerminalBuffer();
        for (int i = 1; i < 30; i++) buffer.WriteLine($"{i:000}  ACQUISITION ACTIVE / CHANNEL {i % 8:00}");
        buffer.Write("030  LAST VISIBLE ROW", CrtCellAttributes.Intense);
        var face = new CrtFace { Width = 712, Height = 576 };
        var window = new Window { Content = face, Width = 712, Height = 576, ShowActivated = false,
            ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
        var report = new List<string> { "scenario\tdpi\tpixel_width\tpixel_height\tscreen_width_dip\tscreen_height_dip\thistory_count" };
        try
        {
            window.Show();
            void Capture(string name, int dpi, Size size, bool powered = true)
            {
                face.Width = size.Width; face.Height = size.Height;
                face.Present(buffer.GetViewportSnapshot(), powered: powered);
                Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
                face.Measure(size); face.Arrange(new Rect(size));
                var geometry = face.Geometry;
                if (Math.Abs(geometry.Screen.Width / geometry.Screen.Height - 4d / 3) > 1e-8)
                    throw new InvalidOperationException("CRT04 aspect ratio failed.");
                var pixels = PixelSize.FromSize(size, dpi / 96d);
                using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                bitmap.Render(face); bitmap.Save(Path.Combine(directory, $"{name}-{dpi}dpi.png"));
                report.Add(FormattableString.Invariant($"{name}\t{dpi}\t{pixels.Width}\t{pixels.Height}\t{geometry.Screen.Width}\t{geometry.Screen.Height}\t{buffer.HistoryCount}"));
            }
            var nominal = new Size(712, 576);
            foreach (int dpi in new[] { 96, 144, 192 }) Capture("full", dpi, nominal);
            buffer.Write("\n031  NEW ROW RECEIVED", CrtCellAttributes.Intense);
            var snapshot = buffer.GetViewportSnapshot();
            if (buffer.HistoryCount != 1 || snapshot[0, 29].Character != '0' || snapshot[2, 29].Character != '1' || snapshot[2, 28].Character != '0')
                throw new InvalidOperationException("CRT04 scroll regression failed.");
            Capture("scrolled", 96, nominal);
            Capture("half", 96, new Size(356, 288));
            Capture("off", 96, nominal, false);
        }
        finally { window.Close(); }
        File.WriteAllLines(Path.Combine(directory, "geometry.tsv"), report);
        File.WriteAllText(Path.Combine(directory, "summary.txt"), $"revision=CRT04\nimages=6\nvisual_approval=NOT_EVALUATED\nlibrary_sha256={Hash(typeof(CrtFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(CrtPreview).Assembly.Location)}\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"CRT04 capture: {directory}");
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
