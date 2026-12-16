using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Benchmarks;

internal static partial class Program
{
    private static int RunCrt06A(string directory)
    {
        Directory.CreateDirectory(directory);
        (string Name, CrtOptics Optics)[] profiles =
        [
            ("Neutral", default), ("Fast", CrtOptics.Fast()),
            ("Vignette", CrtOptics.Vignetted())
        ];
        using var process = Process.GetCurrentProcess();
        File.WriteAllLines(Path.Combine(directory, "environment.txt"),
        ["revision=CRT06A", $"utc={DateTime.UtcNow:O}", $"runtime={RuntimeInformation.FrameworkDescription}",
            $"os={RuntimeInformation.OSDescription}", $"architecture={RuntimeInformation.ProcessArchitecture}",
            $"logical_processors={Environment.ProcessorCount}", $"cpu={Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "unknown"}",
            $"server_gc={System.Runtime.GCSettings.IsServerGC}", $"library_sha256={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(CrtOpticalPlan).Assembly.Location))).ToLowerInvariant()}",
            $"benchmark_sha256={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(Program).Assembly.Location))).ToLowerInvariant()}",
            "scope=managed CPU, no bitmap upload, no Avalonia compositor or GPU"]);
        using var csv = new StreamWriter(Path.Combine(directory, "benchmark.csv"));
        csv.WriteLine("profile,backend,scenario,target_lines_s,iterations,mean_ms,p50_ms,p95_ms,max_ms,allocated_bytes_per_update,wall_ms,process_cpu_ms,late_updates,lookup_bytes");
        using var setup = new StreamWriter(Path.Combine(directory, "setup.csv"));
        setup.WriteLine("profile,mean_setup_ms,lookup_bytes,mean_allocated_bytes");
        foreach (var (name, optics) in profiles)
        {
            var buffer = FilledBuffer(); var renderer = new CrtTextRenderer();
            var frame = renderer.Render(buffer.GetViewportSnapshot());
            var plan = new CrtOpticalPlan(optics);
            if (!CrtOpticalRenderer.RenderReference(frame, optics).AsSpan().SequenceEqual(plan.Render(frame)))
                throw new InvalidOperationException($"Pixel parity failed: {name}");
            var beginSetup = Stopwatch.GetTimestamp(); long allocSetup = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 10; i++) GC.KeepAlive(new CrtOpticalPlan(optics));
            setup.WriteLine(FormattableString.Invariant($"{name},{Stopwatch.GetElapsedTime(beginSetup).TotalMilliseconds / 10:F4},{plan.LookupBytes},{(GC.GetAllocatedBytesForCurrentThread() - allocSetup) / 10}"));
            setup.Flush();
            foreach (bool optimized in new[] { false, true })
            {
                string backend = optimized ? "Plan" : "CRT06";
                var output = optimized ? new byte[CrtTextFrame.PixelCount * 4] : Array.Empty<byte>();
                byte[] Compose()
                {
                    if (!optimized) return CrtOpticalRenderer.RenderReference(frame, optics);
                    plan.RenderInto(frame.Pixels, output);
                    return output;
                }
                // Isolate JIT and warmup from steady-state measurements.
                for (int i = 0; i < 30; i++) GC.KeepAlive(Compose());
                Measure(name, backend, "compose", 0, 100, optimized ? plan.LookupBytes : 0, _ => Compose());
                foreach (int rate in new[] { 10, 30, 60 })
                {
                    var stream = FilledBuffer(); var text = new CrtTextRenderer();
                    byte[] Update()
                    {
                        var snapshot = stream.GetViewportSnapshot();
                        if (!optimized) return CrtOpticalRenderer.RenderReference(text.Render(snapshot), optics);
                        text.Present(snapshot);
                        text.ComposeInto(plan, output);
                        return output;
                    }
                    var lines = Enumerable.Range(0, rate * 2 + 10).Select(i => $"UPDATE {i:D6} / CHANNEL {i % 8:D2}").ToArray();
                    for (int i = 0; i < 10; i++) { stream.WriteLine(lines[i]); GC.KeepAlive(Update()); }
                    Measure(name, backend, "scroll_pipeline", rate, rate * 2, optimized ? plan.LookupBytes : 0, i =>
                    {
                        stream.WriteLine(lines[i + 10]);
                        return Update();
                    });
                }
            }
            Console.WriteLine($"CRT06A {name}: pixel parity OK; measurements written.");
        }
        Console.WriteLine($"CRT06A benchmark: {directory}");
        return 0;

        void Measure(string name, string backend, string scenario, int rate, int count, int lookup, Func<int, byte[]> update)
        {
            var times = new double[count];
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            TimeSpan cpu = process.TotalProcessorTime;
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            long wall = Stopwatch.GetTimestamp(); int late = 0;
            for (int i = 0; i < count; i++)
            {
                if (rate > 0)
                {
                    double delay = i * 1000d / rate - Stopwatch.GetElapsedTime(wall).TotalMilliseconds;
                    if (delay > 0) Thread.Sleep(TimeSpan.FromMilliseconds(delay));
                }
                long start = Stopwatch.GetTimestamp();
                GC.KeepAlive(update(i));
                times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                if (rate > 0 && Stopwatch.GetElapsedTime(wall).TotalMilliseconds > (i + 1) * 1000d / rate) late++;
            }
            // Include the final scheduled interval in the paced CPU/wall denominator.
            if (rate > 0)
            {
                double remaining = count * 1000d / rate - Stopwatch.GetElapsedTime(wall).TotalMilliseconds;
                if (remaining > 0) Thread.Sleep(TimeSpan.FromMilliseconds(remaining));
            }
            double elapsed = Stopwatch.GetElapsedTime(wall).TotalMilliseconds;
            double cpuMs = (process.TotalProcessorTime - cpu).TotalMilliseconds;
            long bytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
            Array.Sort(times);
            double Percentile(double p) => times[(int)Math.Ceiling(p * count) - 1];
            csv.WriteLine(FormattableString.Invariant($"{name},{backend},{scenario},{rate},{count},{times.Average():F4},{Percentile(.5):F4},{Percentile(.95):F4},{times[^1]:F4},{bytes / count},{elapsed:F3},{cpuMs:F3},{late},{lookup}"));
            csv.Flush();
        }
    }

    private static CrtTerminalBuffer FilledBuffer()
    {
        var buffer = new CrtTerminalBuffer();
        for (int i = 0; i < 30; i++) buffer.WriteLine($"{i:D4} / ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789".PadRight(79) + "|", (CrtCellAttributes)(i % 8));
        return buffer;
    }
}
