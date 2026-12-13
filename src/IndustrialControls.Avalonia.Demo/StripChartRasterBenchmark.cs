using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Off-screen software/platform raster diagnostic, not a compositor or live-frame benchmark.
internal static class StripChartRasterBenchmark
{
    internal static void Run(string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        var size = new Size(960, 420);
        var block = new SignalSample[100_000];
        var colors = new[] { Colors.DarkGreen, Colors.SaddleBrown, Colors.SteelBlue, Colors.Purple };
        using var report = new StreamWriter(Path.Combine(outputDirectory, "strip-chart-raster.csv"));
        File.WriteAllText(Path.Combine(outputDirectory, "environment.txt"),
            $"{RuntimeInformation.FrameworkDescription}\n{RuntimeInformation.OSDescription}\n{RuntimeInformation.ProcessArchitecture}\nDetached visual; bitmap DPI only; no compositor or live DPI scaling.\n");
        report.WriteLine("channels,dpi,mode,frames,elapsed_ms,allocated_current_thread_bytes,ms_per_frame");
        foreach (var channels in new[] { 1, 4 })
        {
            var recorder = new StripChartRecorder { Title = "M9I4 RASTER", MaxSamplesPerSeries = block.Length,
                TimeWindowSeconds = 100, Maximum = 160 };
            for (var c = 0; c < channels; c++)
            {
                for (var i = 0; i < block.Length; i++)
                {
                    var quality = i >= 60_000 && i < 60_050 ? SignalQuality.Bad :
                        i >= 20_000 && i < 22_000 ? SignalQuality.Uncertain : SignalQuality.Good;
                    block[i] = new(i * .001, i == 51_111 ? 150 : 50 + c * 8 + 10 * Math.Sin(i * .002 + c), quality);
                }
                if (!recorder.AddSamples(recorder.AddSeries($"CH {c + 1}", "%", colors[c]), block).IsAccepted)
                    throw new InvalidOperationException("Raster fixture rejected.");
            }
            recorder.IsRunning = false;
            recorder.Measure(size);
            recorder.Arrange(new Rect(size));
            foreach (var dpi in new[] { 96, 144, 192 })
            foreach (var mode in new[] { "fixed-full", "auto-manual", "auto-adaptive-hold", "auto-traces" })
            {
                recorder.AutoScale = mode != "fixed-full";
                recorder.AutoScaleHoldSeconds = mode == "auto-adaptive-hold" ? 2 : 0;
                recorder.AdaptiveGrid = mode == "auto-adaptive-hold";
                recorder.ShowAxes = recorder.ShowGrid = recorder.ShowLegend = mode != "auto-traces";
                using var bitmap = new RenderTargetBitmap(new PixelSize((int)(size.Width * dpi / 96),
                    (int)(size.Height * dpi / 96)), new Vector(dpi, dpi));
                for (var i = 0; i < 3; i++) bitmap.Render(recorder);
                const int frames = 10;
                var before = GC.GetAllocatedBytesForCurrentThread();
                var start = Stopwatch.GetTimestamp();
                for (var i = 0; i < frames; i++) bitmap.Render(recorder);
                var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                report.WriteLine(FormattableString.Invariant($"{channels},{dpi},{mode},{frames},{elapsed:F3},{allocated},{elapsed / frames:F3}"));
                report.Flush();
                // Save one untimed frame of each configuration for manual inspection.
                bitmap.Save(Path.Combine(outputDirectory, $"strip-{channels}ch-{dpi}dpi-{mode}.png"));
            }
        }
    }
}
