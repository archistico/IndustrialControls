using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class CrtOpticsPreview
{
    internal static void Run(string directory, bool benchmarkProfiles = false)
    {
        directory = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var buffer = new CrtTerminalBuffer();
        if (benchmarkProfiles)
        {
            string ascii = new(Enumerable.Range(32, 95).Select(i => (char)i).ToArray());
            foreach (var style in new[] { CrtCellAttributes.None, CrtCellAttributes.Intense, CrtCellAttributes.Inverse })
            {
                void Line(string text) => buffer.WriteLine(text.PadRight(79), style);
                Line($"  CRT-640    /    {(style == CrtCellAttributes.None ? "NORMAL" : style.ToString().ToUpperInvariant())}    /    ASCII 32-126");
                Line("  0123456789   0OQ  8B  1Il|  2Z  5S  6G  9g   00.08   80.80   808080");
                Line("  " + ascii[..32] + "    " + ascii[32..64]);
                Line("  " + ascii[64..]);
                Line("  " + string.Join(" ", ascii.Take(32)));
                Line("  " + string.Join(" ", ascii.Skip(32).Take(32)));
                Line("  " + string.Join(" ", ascii.Skip(64)));
                Line("  CH 08    TEMP +080.08 C    RPM  1800    FLOW  08.80 L/min    [OK]");
                buffer.WriteLine("");
            }
            buffer.Write("0808".PadRight(76) + "8080");
        }
        else
        {
            buffer.WriteLine("CRT06 / 80 X 30 / STATIC OPTICS", CrtCellAttributes.Intense);
            for (int row = 1; row < 29; row++)
            {
                string line = $"{row:00}  ACQUISITION ACTIVE / CHANNEL {row % 8:00}";
                buffer.WriteLine(line.PadRight(79) + "|", row % 5 == 0 ? CrtCellAttributes.Inverse : CrtCellAttributes.None);
            }
            buffer.Write("29  LAST VISIBLE ROW".PadRight(79) + "|", CrtCellAttributes.Intense);
        }
        var size = new Size(712, 576);
        var face = new CrtFace { Width = size.Width, Height = size.Height };
        var window = new Window { Content = face, Width = size.Width, Height = size.Height, ShowActivated = false,
            ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000) };
        var rows = new List<string> { "scenario\tdpi\tphosphor\tcurvature\tscanline\tmask\tvignette\tpowered\tpixel_width\tpixel_height" };
        try
        {
            window.Show();
            void Capture(string name, CrtOptics optics, int dpi = 96, bool powered = true)
            {
                face.SetOptics(optics); face.Present(buffer.GetViewportSnapshot(), powered: powered);
                Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); face.Measure(size); face.Arrange(new Rect(size));
                if (Math.Abs(face.Geometry.Screen.Width / face.Geometry.Screen.Height - 4d / 3) > 1e-8)
                    throw new InvalidOperationException("CRT06 aspect ratio failed.");
                var pixels = PixelSize.FromSize(size, dpi / 96d);
                using var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
                bitmap.Render(face); bitmap.Save(Path.Combine(directory, $"{name}-{dpi}dpi.png"));
                rows.Add(FormattableString.Invariant($"{name}\t{dpi}\t{optics.Phosphor}\t{optics.Curvature}\t{optics.Scanline}\t{optics.PhosphorMask}\t{optics.Vignette}\t{powered}\t{pixels.Width}\t{pixels.Height}"));
            }
            Capture("neutral", default);
            if (benchmarkProfiles)
            {
                Capture("fast", CrtOptics.Fast());
                Capture("vignette", CrtOptics.Vignetted());
            }
            else
            {
                foreach (var phosphor in Enum.GetValues<CrtPhosphor>()) Capture($"clean-{phosphor.ToString().ToLowerInvariant()}", CrtOptics.Clean(phosphor));
                Capture("curvature-max", new(CrtPhosphor.Green, curvature: 1));
                Capture("scanline-mask", new(CrtPhosphor.Green, scanline: .3, phosphorMask: .5));
                Capture("clean-green", CrtOptics.Clean(), 144);
                Capture("clean-green", CrtOptics.Clean(), 192);
                Capture("off", CrtOptics.Clean(CrtPhosphor.Amber), powered: false);
            }
        }
        finally { window.Close(); }
        File.WriteAllLines(Path.Combine(directory, "optics.tsv"), rows);
        File.WriteAllText(Path.Combine(directory, "summary.txt"), $"revision={(benchmarkProfiles ? "CRT06A" : "CRT06")}\nimages={rows.Count - 1}\nbackend=SoftwareReference\nvisual_approval=NOT_EVALUATED\nlibrary_sha256={Hash(typeof(CrtFace).Assembly.Location)}\ndemo_sha256={Hash(typeof(CrtOpticsPreview).Assembly.Location)}\n");
        var files = Directory.EnumerateFiles(directory).OrderBy(p => Path.GetFileName(p), StringComparer.Ordinal).ToArray();
        File.WriteAllLines(Path.Combine(directory, "SHA256SUMS.txt"), files.Select(p => $"{Hash(p)}  {Path.GetFileName(p)}"));
        Console.WriteLine($"CRT06 capture: {directory}");
    }

    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
