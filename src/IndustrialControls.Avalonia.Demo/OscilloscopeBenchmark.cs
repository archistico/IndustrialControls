using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Detached visual raster diagnostic, not a live compositor or GPU throughput measurement.
internal static class OscilloscopeBenchmark
{
    private static OscilloscopeDisplay Create(int capacity, ScopeTriggerMode mode = ScopeTriggerMode.Roll)
    {
        var scope = new OscilloscopeDisplay { Title = "M12E5 SCOPE", MaxSamples = capacity,
            TimebaseMilliseconds = capacity / 20d, TriggerMode = mode };
        scope.ConfigureTimedAcquisition(1000);
        return scope;
    }

    private static ScopeSample[] Block(long start, int count)
    {
        var block = new ScopeSample[count];
        for (var i = 0; i < count; i++)
        {
            var index = start + i;
            block[i] = new(index, index % 257 == 130 ? 1.5 : .8 * Math.Sin(index * Math.PI / 20), SignalQuality.Good);
        }
        return block;
    }

    internal static void Run(string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        File.WriteAllText(Path.Combine(outputDirectory, "environment.txt"),
            $"{RuntimeInformation.FrameworkDescription}\n{RuntimeInformation.OSDescription}\n{RuntimeInformation.ProcessArchitecture}\nCPU logical: {Environment.ProcessorCount}\nDetached bitmap; DPI changes output size, not actual monitor scaling. No compositor.\n");
        using var acquisition = new StreamWriter(Path.Combine(outputDirectory, "scope-acquisition.csv"));
        using var raster = new StreamWriter(Path.Combine(outputDirectory, "scope-raster.csv"));
        acquisition.WriteLine("capacity,mode,samples,elapsed_ms,allocated_current_thread_bytes,ns_per_sample");
        raster.WriteLine("capacity,mode,dpi,frames,elapsed_ms,allocated_current_thread_bytes,ms_per_frame");
        foreach (var capacity in new[] { 512, 4096, 65536 })
        {
            var warm = Block(0, capacity);
            var measure = Block(capacity, capacity);
            foreach (var batch in new[] { false, true })
            {
                var scope = Create(capacity);
                Feed(scope, warm, batch);
                var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
                var start = Stopwatch.GetTimestamp();
                Feed(scope, measure, batch);
                var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
                if (scope.SampleCount != capacity || scope.TimedSamples[0].Index != capacity || scope.LastValue != measure[^1].Value)
                    throw new InvalidOperationException("Acquisition benchmark parity failed.");
                acquisition.WriteLine(FormattableString.Invariant($"{capacity},{(batch ? "batch" : "single")},{measure.Length},{elapsed:F6},{allocated},{elapsed * 1_000_000 / measure.Length:F3}"));
                acquisition.Flush();
            }
            foreach (var mode in new[] { "legacy", "roll", "single-hold" })
            {
                var scope = Create(capacity, mode == "single-hold" ? ScopeTriggerMode.Single : ScopeTriggerMode.Roll);
                if (mode == "legacy") { scope.UseLegacyAcquisition(); scope.SetSamples(warm.Select(s => s.Value)); }
                else
                {
                    if (mode == "single-hold") { scope.PretriggerFraction = 0; if (!scope.Arm()) throw new InvalidOperationException("Arm failed."); }
                    Feed(scope, warm, true);
                    if (mode == "single-hold" && scope.CaptureState != ScopeCaptureState.SingleHold)
                        throw new InvalidOperationException("Benchmark frame missing.");
                }
                var size = new Size(960, 420);
                scope.Measure(size); scope.Arrange(new Rect(size));
                foreach (var dpi in new[] { 96, 144, 192 })
                {
                    using var bitmap = new RenderTargetBitmap(new PixelSize((int)(size.Width * dpi / 96), (int)(size.Height * dpi / 96)), new Vector(dpi, dpi));
                    for (var i = 0; i < 3; i++) bitmap.Render(scope);
                    const int frames = 10;
                    var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
                    var start = Stopwatch.GetTimestamp();
                    for (var i = 0; i < frames; i++) bitmap.Render(scope);
                    var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
                    raster.WriteLine(FormattableString.Invariant($"{capacity},{mode},{dpi},{frames},{elapsed:F6},{allocated},{elapsed / frames:F6}"));
                    raster.Flush();
                    bitmap.Save(Path.Combine(outputDirectory, $"scope-{capacity}-{mode}-{dpi}dpi.png"));
                }
            }
        }
    }

    private static void Feed(OscilloscopeDisplay scope, ScopeSample[] block, bool batch)
    {
        if (batch)
        {
            if (!scope.AddTimedSamples(block)) throw new InvalidOperationException("Batch fixture rejected.");
        }
        else foreach (var sample in block)
            if (!scope.AddTimedSample(sample.Index, sample.Value, sample.Quality))
                throw new InvalidOperationException("Single fixture rejected.");
    }
}
