using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.Immutable;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Offscreen comparison of the actual FIX1 row implementations. No production switch,
// no duplicate vector algorithm and no reflection in the timed loop.
internal static class MatrixRasterBenchmark
{
    private const int Warmup = 12;
    private const int Frames = 60;
    private const int Width = 320;
    private const int Height = 30;
    private const int RowStep = 32;
    private const int Spacing = 1;
    private const double Top = (Height - 9 * LedMatrixLayout.NominalPitch) / 2;
    private const double Brightness = .9;
    private static readonly Color Ink = Color.Parse("#F14C4C");
    private static readonly Color PremultiplyInput = Color.FromArgb((byte)Math.Round(255 * Brightness), Ink.R, Ink.G, Ink.B);
    private static readonly IBrush Background = new ImmutableSolidColorBrush(Color.Parse("#1C1F21"));
    private delegate void DrawVectorRow(LedMatrixDial dial, DrawingContext context, string text, LedMatrixLayout layout, double top);

    internal static void Run(string parentDirectory)
    {
        var output = Path.Combine(parentDirectory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(output);
        var status = Path.Combine(output, "status.txt");
        File.WriteAllText(status, "INCOMPLETE\n");
        var drawVector = typeof(LedMatrixDial).GetMethod("DrawRow", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.CreateDelegate<DrawVectorRow>() ?? throw new InvalidOperationException("FIX1 vector row method not found; review the comparison before running.");
        var layout = LedMatrixLayout.CreateStandard(12, Spacing, Width, Height);
        if (layout.Cells != 12 || layout.IsTruncated) throw new InvalidOperationException("Benchmark layout changed.");
        using var process = Process.GetCurrentProcess();
        string Hash(Assembly assembly) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant();
        File.WriteAllLines(Path.Combine(output, "environment.txt"), [
            $"utc={DateTime.UtcNow:O}", $"machine={Environment.MachineName}",
            $"cpu={Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "not supplied"}",
            $"logical_processors={Environment.ProcessorCount}", $"runtime={RuntimeInformation.FrameworkDescription}",
            $"os={RuntimeInformation.OSDescription}", $"architecture={RuntimeInformation.ProcessArchitecture}",
            $"library_sha256={Hash(typeof(LedMatrixDial).Assembly)}", $"demo_sha256={Hash(typeof(MatrixRasterBenchmark).Assembly)}",
            "backend=Avalonia desktop RenderTargetBitmap, explicit DPI transform (not live TopLevel.RenderScaling)",
            $"warmup_frames={Warmup}", $"measured_frames={Frames}", "width_dip=320", "height_dip=30", "cells=12", "spacing=1",
            "scope=actual row drawing + raster Update/Draw, excludes control layout, timer, compositor and PNG encoding",
            "cpu_ms=whole process CPU during measured frames; allocations=current thread managed only",
            "bitmap_copy_bytes=logical BGRA payload of actual WriteableBitmap updates, not GPU transfer or padded stride",
            "marquee=precomputed windows from actual LedMarqueeDisplay.AdvanceForDiagnostics; generation excluded equally" ]);
        try
        {
            using var report = new StreamWriter(Path.Combine(output, "matrix-benchmark.csv"));
            report.WriteLine("dpi,displays,scenario,mode,frames,mean_ms,median_ms,p95_ms,max_ms,process_cpu_ms,thread_alloc_bytes,bitmap_updates,bitmap_copy_bytes");
            var cases = 0;
            foreach (int dpi in new[] { 96, 120, 144, 192 })
            foreach (int displays in new[] { 1, 10, 50 })
            foreach (string scenario in new[] { "cached", "digit", "marquee" })
            {
                var texts = MakeFrames(scenario);
                // Alternate order across pairs to reduce systematic first/second backend bias.
                foreach (bool raster in cases % 2 == 0 ? new[] { true, false } : new[] { false, true })
                {
                    var scale = dpi / 96d;
                    var origin = Math.Floor(Top * scale);
                    var grid = new LedMatrixRaster.Grid(layout.GridColumns, layout.Columns + layout.Spacing, scale, Top * scale - origin);
                    if (grid.Width * grid.Height > LedMatrixRaster.MaxPixels) throw new InvalidOperationException("Invalid raster benchmark size.");
                    var dials = Enumerable.Range(0, displays).Select(_ => new LedMatrixDial { LedBrush = new SolidColorBrush(Ink), Brightness = Brightness }).ToArray();
                    var rasters = new List<LedMatrixRaster>(displays);
                    try
                    {
                        if (raster) for (int i = 0; i < displays; i++) rasters.Add(new LedMatrixRaster(grid));
                        using var bitmap = new RenderTargetBitmap(PixelSize.FromSize(new Size(Width, displays * RowStep), scale), new Vector(96, 96));
                        void Render(string text)
                        {
                            using var context = bitmap.CreateDrawingContext();
                            using var transform = context.PushTransform(Matrix.CreateScale(scale, scale));
                            context.FillRectangle(Background, new Rect(0, 0, Width, displays * RowStep));
                            for (int i = 0; i < displays; i++)
                            {
                                using var translate = context.PushTransform(Matrix.CreateTranslation(0, i * RowStep));
                                using var clip = context.PushClip(new Rect(0, 0, Width, Height));
                                if (raster)
                                {
                                    rasters[i].Update(text, layout, PremultiplyInput, true);
                                    rasters[i].Draw(context, origin / scale);
                                }
                                else drawVector(dials[i], context, text, layout, Top);
                            }
                        }
                        for (int i = 0; i < Warmup; i++) Render(texts[i]);
                        var initialUpdates = rasters.Sum(x => x.Updates);
                        var times = new double[Frames];
                        var cpuBefore = process.TotalProcessorTime;
                        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
                        for (int i = 0; i < Frames; i++)
                        {
                            var start = Stopwatch.GetTimestamp();
                            Render(texts[Warmup + i]);
                            times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                        }
                        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
                        var cpu = (process.TotalProcessorTime - cpuBefore).TotalMilliseconds;
                        var updates = rasters.Sum(x => x.Updates) - initialUpdates;
                        if (raster && (scenario == "cached" ? updates != 0 : updates <= 0))
                            throw new InvalidOperationException($"Unexpected raster updates for {scenario}: {updates}");
                        Array.Sort(times);
                        var median = (times[Frames / 2 - 1] + times[Frames / 2]) / 2;
                        var p95 = times[(int)Math.Ceiling(Frames * .95) - 1];
                        var mode = raster ? "raster" : "vector";
                        report.WriteLine(FormattableString.Invariant($"{dpi},{displays},{scenario},{mode},{Frames},{times.Average():F6},{median:F6},{p95:F6},{times[^1]:F6},{cpu:F3},{allocated},{updates},{(long)updates * grid.Width * grid.Height * sizeof(int)}"));
                        report.Flush();
                        if (displays == 1) bitmap.Save(Path.Combine(output, $"matrix-{dpi}dpi-{scenario}-{mode}.png"));
                    }
                    finally { foreach (var item in rasters) item.Dispose(); }
                }
                cases++;
            }
            if (cases != 36) throw new InvalidOperationException("Incomplete benchmark matrix.");
            report.Dispose();
            File.WriteAllText(status, "COMPLETE - 72 measurements, 24 paired PNGs; review timings and images; no live DPI or performance acceptance implied.\n");
            File.WriteAllLines(Path.Combine(output, "SHA256SUMS.txt"), Directory.GetFiles(output)
                .OrderBy(x => Path.GetFileName(x), StringComparer.Ordinal)
                .Select(x => $"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x))).ToLowerInvariant()}  {Path.GetFileName(x)}").ToArray());
        }
        catch (Exception ex)
        {
            File.WriteAllText(status, $"FAILED - {ex.Message}\n");
            throw;
        }
    }

    private static string[] MakeFrames(string scenario)
    {
        var result = new string[Warmup + Frames];
        var marquee = new LedMarqueeDisplay { IsRunning = false, AutoFitVisibleCharacters = false, VisibleCharacters = 12,
            EndPauseCharacters = 0, Text = "INDUSTRIAL90 MATRIX DISPLAY 1234567890 READY RUNNING " };
        for (int i = 0; i < result.Length; i++)
        {
            if (scenario == "marquee") marquee.AdvanceForDiagnostics();
            result[i] = scenario switch
            {
                "cached" => "READY 123456",
                "digit" => "READY 12345" + (i % 10).ToString(CultureInfo.InvariantCulture),
                "marquee" => marquee.DisplayText,
                _ => throw new ArgumentOutOfRangeException(nameof(scenario))
            };
            if (result[i].Length != 12) throw new InvalidOperationException("Frame length changed.");
        }
        return result;
    }
}
