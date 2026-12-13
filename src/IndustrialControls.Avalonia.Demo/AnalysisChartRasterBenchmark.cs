using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Detached rendering only. Bitmap DPI does not set TopLevel.RenderScaling.
internal static class AnalysisChartRasterBenchmark
{
    internal static void Run(string outputDirectory)
    {
        outputDirectory = Path.Combine(outputDirectory, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(outputDirectory);
        var size = new Size(960, 640);
        File.WriteAllText(Path.Combine(outputDirectory, "environment.txt"),
            $"{RuntimeInformation.FrameworkDescription}\n{RuntimeInformation.OSDescription}\n{RuntimeInformation.ProcessArchitecture}\n100000 samples/channel, 960x640 DIP\nDetached visual; bitmap DPI only; render column scale fallback 1. No live compositor.\n");
        using var report = new StreamWriter(Path.Combine(outputDirectory, "analysis-chart-raster.csv"));
        report.WriteLine("channels,dpi,mode,frames,total_ms,mean_ms,p95_ms,max_ms,thread_alloc_bytes");
        foreach (int channels in new[] { 1, 4 })
        {
            var data = new AnalysisChartData(Enumerable.Range(0, channels).Select(c => new AnalysisChannelSource($"CH{c}", $"CHANNEL {c}", "V",
                Enumerable.Range(0, 100_000).Select(i => new MicrosecondSignalSample(i * 1000L,
                    i == 25_001 ? 20 : i == 75_001 ? -20 : Math.Sin(i * .01 + c),
                    i >= 45_000 && i < 50_000 ? SignalQuality.Unavailable : i % 101 == 0 ? SignalQuality.Uncertain : SignalQuality.Good)).ToArray(), 2000)).ToArray());
            var chart = new AnalysisChart { Data = data, Title = "M10E5 RASTER", ShowOverview = true, IsNavigationEnabled = true };
            chart.Measure(size); chart.Arrange(new Rect(size));
            foreach (int dpi in new[] { 96, 144, 192 })
            foreach (string mode in new[] { "cached", "cursor", "pan", "sparse" })
            {
                chart.SetCursors(null, null);
                chart.FitData();
                void SetFrame(int i)
                {
                    if (mode == "cursor") chart.SetCursors(25_000_000 + i * 1000L, 75_001_000);
                    else if (mode == "pan") chart.SetWindow(i * 1000L, 80_000_000 + i * 1000L);
                    else if (mode == "sparse") chart.SetWindow(25_000_000, 25_010_000);
                }
                using var bitmap = new RenderTargetBitmap(new PixelSize((int)(size.Width * dpi / 96), (int)(size.Height * dpi / 96)), new Vector(dpi, dpi));
                for (int i = 0; i < 3; i++) { SetFrame(i); bitmap.Render(chart); }
                const int frames = 20;
                var times = new double[frames];
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < frames; i++)
                { long t = Stopwatch.GetTimestamp(); SetFrame(i + 3); bitmap.Render(chart); times[i] = Stopwatch.GetElapsedTime(t).TotalMilliseconds; }
                long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                Array.Sort(times);
                report.WriteLine(FormattableString.Invariant($"{channels},{dpi},{mode},{frames},{times.Sum():F3},{times.Average():F3},{times[(int)Math.Ceiling(.95 * frames) - 1]:F3},{times[^1]:F3},{allocated}"));
                report.Flush();
                bitmap.Save(Path.Combine(outputDirectory, $"analysis-{channels}ch-{dpi}dpi-{mode}.png"));
            }
        }
    }
}
