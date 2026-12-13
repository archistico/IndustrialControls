using System.Diagnostics;
using System.Runtime.InteropServices;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Benchmarks;

internal static partial class Program
{
    // Explicit invocation only. One dataset per process: avoids retaining successive large datasets.
    private static int RunAnalysisCommand(string[] args)
    {
        if (args.Length != 4 || args[0] != "--analysis-chart" ||
            !int.TryParse(args[2], out int count) || count < 10_000 || count > AnalysisChartData.MaxSamplesPerChannel ||
            !int.TryParse(args[3], out int channels) || channels is < 1 or > 4)
        {
            Console.Error.WriteLine("Usage: --analysis-chart OUTPUT SAMPLES_PER_CHANNEL CHANNELS (10000..10000000; 1..4)");
            return 2;
        }
        long payload = AnalysisChartData.EstimateChannelPayloadBytes(count) * channels;
        if (payload > AnalysisChartData.DefaultPayloadBudgetBytes) throw new InvalidOperationException("Payload budget exceeded.");
        long available = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        // Heuristic only: source plus copied dataset plus headroom. Not an allocation guarantee.
        if (available > 0 && payload * 2 + (256L << 20) > available)
        { Console.Error.WriteLine("Insufficient reported GC memory for source + copied payload + headroom."); return 3; }
        string output = Path.Combine(args[1], $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "environment.txt"),
            $"{RuntimeInformation.FrameworkDescription}\n{RuntimeInformation.OSDescription}\n{RuntimeInformation.ProcessArchitecture}\nCPU logical: {Environment.ProcessorCount}\nGC available bytes: {available}\nServer GC: {System.Runtime.GCSettings.IsServerGC}\nSamples/channel: {count}\nChannels: {channels}\nRetained array payload estimate: {payload}\nPeak working set is process lifetime, not a phase peak.\n");
        using var report = new StreamWriter(Path.Combine(output, "analysis-chart.csv"));
        report.WriteLine("scenario,columns,iterations,total_ms,mean_ms,p50_ms,p95_ms,max_ms,thread_alloc_bytes,alloc_per_op,heap_before_bytes,heap_after_bytes,process_peak_working_set_bytes,gen0,gen1,gen2");
        void Time(string name, int columns, int iterations, Action action, bool warm = true)
        {
            if (warm) action();
            var timings = new double[iterations];
            long heapBefore = GC.GetTotalMemory(false);
            int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2);
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < iterations; i++)
            { long t = Stopwatch.GetTimestamp(); action(); timings[i] = Stopwatch.GetElapsedTime(t).TotalMilliseconds; }
            allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
            long heapAfter = GC.GetTotalMemory(false);
            using var process = Process.GetCurrentProcess();
            Array.Sort(timings);
            double Percentile(double p) => timings[Math.Max(0, (int)Math.Ceiling(p * iterations) - 1)];
            report.WriteLine(FormattableString.Invariant($"{name},{columns},{iterations},{timings.Sum():F6},{timings.Average():F6},{Percentile(.5):F6},{Percentile(.95):F6},{timings[^1]:F6},{allocated},{(double)allocated / iterations:F2},{heapBefore},{heapAfter},{process.PeakWorkingSet64},{GC.CollectionCount(0)-g0},{GC.CollectionCount(1)-g1},{GC.CollectionCount(2)-g2}"));
            report.Flush(); Console.WriteLine($"{name} / {columns}: {timings.Average():F3} ms/op");
        }
        static AnalysisChannelSource[] Sources(int n, int ch) => Enumerable.Range(0, ch).Select(c =>
        {
            var samples = new MicrosecondSignalSample[n];
            for (int i = 0; i < n; i++) samples[i] = new(i * 1000L + c, i == n / 2 ? 10_000 : i == n / 3 ? -10_000 : Math.Sin(i * .01 + c),
                i % 997 == 0 && i != n / 2 && i != n / 3 ? SignalQuality.Bad : i % 101 == 0 ? SignalQuality.Uncertain : SignalQuality.Good);
            return new AnalysisChannelSource($"CH{c}", $"CHANNEL {c}", "V", samples, 2000);
        }).ToArray();
        _ = new AnalysisChartData(Sources(10_000, 1)); // small JIT warmup, not duplicate large allocation
        AnalysisChannelSource[] sources = [];
        Time("source-generation", 0, 1, () => sources = Sources(count, channels), false);
        AnalysisChartData data = AnalysisChartData.Empty;
        Time("copy-validate-index", 0, 1, () => data = new AnalysisChartData(sources), false);
        if (data.PayloadBytes != payload || data.SampleCount != (long)count * channels) throw new InvalidOperationException("Dataset mismatch.");
        sources = [];
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
        File.AppendAllText(Path.Combine(output, "environment.txt"), $"Approximate live managed heap after source release: {GC.GetTotalMemory(false)} bytes\nActual retained array payload: {data.PayloadBytes}\n");
        var chart = new AnalysisChart { Data = data }; chart.FitData();
        var full = chart.Window;
        int query = 0;
        Time("range-query-all-channels", 0, 1000, () =>
        {
            int a = query++ % (count / 2);
            foreach (var channel in data.Channels)
                if (channel.Summarize(a, a + count / 2).SampleCount != count / 2) throw new InvalidOperationException("Range mismatch.");
        });
        foreach (int columns in new[] { 900, 1350, 1800, 4096 })
        {
            chart.FitData();
            AnalysisPlotPlan[] plans = [];
            Time("cold-full-plan", columns, 10, () => plans = data.Channels.Select(c => AnalysisPlotPlan.Create(c, full, columns)).ToArray());
            foreach (var plan in plans)
                if (!plan.Dense || plan.Buckets.Length > columns || plan.Buckets.Sum(b => b.End - b.Start) != count ||
                    plan.Range.MinimumIndex != count / 3 || plan.Range.MaximumIndex != count / 2)
                    throw new InvalidOperationException("Dense plan lost extrema or coverage.");
            var cached = chart.GetPlans(columns);
            Time("cache-hit", columns, 1000, () =>
            { if (!ReferenceEquals(cached, chart.GetPlans(columns))) throw new InvalidOperationException("Cache miss."); });
            int cursor = 0;
            Time("cursor-pair-with-metadata", columns, 1000, () =>
            {
                long a = (count / 4 + cursor++ % 100) * 1000L;
                chart.SetCursors(a, a + 10_000);
                if (!ReferenceEquals(cached, chart.GetPlans(columns))) throw new InvalidOperationException("Cursor invalidated plan.");
            });
            chart.SetCursors(null, null);
            chart.SetWindow(0, full.EndMicroseconds / 2);
            Time("pan-and-plan", columns, 20, () => { chart.Pan(1000); _ = chart.GetPlans(columns); });
            bool inward = true;
            Time("zoom-and-plan", columns, 20, () => { chart.Zoom(inward ? .5 : 2); inward = !inward; _ = chart.GetPlans(columns); });
            long center = count / 2 * 1000L;
            chart.SetWindow(center - 5000, center + 5000);
            var sparse = chart.GetPlans(columns);
            if (sparse.Any(p => p.Dense || p.Range.SampleCount == 0)) throw new InvalidOperationException("Expected sparse plan.");
            Time("cold-sparse-plan", columns, 100, () => { foreach (var channel in data.Channels) _ = AnalysisPlotPlan.Create(channel, chart.Window, columns); });
        }
        GC.KeepAlive(data);
        return 0;
    }
}
