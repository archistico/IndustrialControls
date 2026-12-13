using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Detached bitmap diagnostic; live per-monitor DPI and compositor are separate tests.
internal static class StateTimelineRasterBenchmark
{
    internal static void Run(string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        var size = new Size(960, 420);
        using var report = new StreamWriter(Path.Combine(outputDirectory, "state-timeline-raster.csv"));
        File.WriteAllText(Path.Combine(outputDirectory, "environment.txt"),
            $"{RuntimeInformation.FrameworkDescription}\n{RuntimeInformation.OSDescription}\n{RuntimeInformation.ProcessArchitecture}\nDetached visual; bitmap DPI only; render column scale fallback 1. No live compositor.\n");
        report.WriteLine("channels,dpi,mode,frames,elapsed_ms,allocated_current_thread_bytes,ms_per_frame");
        foreach (var channelCount in new[] { 1, 4 })
        {
            var channels = Enumerable.Range(0, channelCount).Select(c => new StateTimelineChannelSnapshot($"CH {c + 1}",
                Enumerable.Range(0, 100_000).Select(i => new StateTimelineEvent(i * 1000L,
                    i < 20_000 ? "STOP" : i < 80_000 ? ((i + c) % 2 == 0 ? "RUN" : "FAULT") : "RUN",
                    i >= 45_000 && i < 46_000 ? SignalQuality.Bad : SignalQuality.Good)), 100_000_000)).ToArray();
            var timeline = new StateTimeline { Title = "M10B4 RASTER", IsNavigationEnabled = true,
                Data = new StateTimelineData(channels, [new("STOP", "STOP", StateTimelineTone.Neutral), new("RUN", "RUN", StateTimelineTone.Green), new("FAULT", "FAULT", StateTimelineTone.Red)]) };
            timeline.Measure(size);
            timeline.Arrange(new Rect(size));
            foreach (var dpi in new[] { 96, 144, 192 })
            foreach (var mode in new[] { "dense-cached", "dense-pan", "zoomed" })
            {
                void SetFrame(int i)
                {
                    var offset = mode == "dense-pan" ? i * 1000L : 0L;
                    if (mode == "zoomed") timeline.SetWindow(50_000_000, 50_010_000);
                    else timeline.SetWindow(offset, 100_000_000 + offset);
                }
                using var bitmap = new RenderTargetBitmap(new PixelSize((int)(size.Width * dpi / 96),
                    (int)(size.Height * dpi / 96)), new Vector(dpi, dpi));
                for (var i = 0; i < 3; i++) { SetFrame(i); bitmap.Render(timeline); }
                const int frames = 10;
                var before = GC.GetAllocatedBytesForCurrentThread();
                var start = Stopwatch.GetTimestamp();
                for (var i = 0; i < frames; i++) { SetFrame(i + 3); bitmap.Render(timeline); }
                var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                report.WriteLine(FormattableString.Invariant($"{channelCount},{dpi},{mode},{frames},{elapsed:F3},{allocated},{elapsed / frames:F3}"));
                report.Flush();
                bitmap.Save(Path.Combine(outputDirectory, $"timeline-{channelCount}ch-{dpi}dpi-{mode}.png"));
            }
        }
    }
}
