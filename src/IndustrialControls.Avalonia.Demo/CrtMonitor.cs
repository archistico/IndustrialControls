using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

internal static class CrtMonitor
{
    private const int Rate = 60, Warmup = 10, Duration = 120, Interval = 5;

    internal static void Run(string directory, string profile)
    {
        var face = new CrtFace { Width = 712, Height = 576 };
        face.SetOptics(profile switch
        {
            "fast" => CrtOptics.Fast(),
            "vignette" => CrtOptics.Vignetted(),
            _ => throw new ArgumentException("Expected fast or vignette.", nameof(profile))
        });
        Directory.CreateDirectory(directory);
        using var csv = new StreamWriter(Path.Combine(directory, profile + ".csv")) { AutoFlush = true };
        csv.WriteLine("elapsed_s,interval_s,lines,updates,bitmaps,cpu_core_pct,working_set_bytes,private_bytes,managed_bytes,allocated_bytes,gen0,gen1,gen2,paused_ms,handles");
        var buffer = new CrtTerminalBuffer();
        for (int i = 0; i < CrtTerminalBuffer.DefaultScrollbackCapacity + 30; i++)
            buffer.WriteLine($"PRELOAD {i:D6} / CHANNEL {i % 8:D2}");
        var window = new Window
        {
            Content = face, Width = 712, Height = 576, ShowActivated = false,
            ShowInTaskbar = false, Position = new PixelPoint(-32000, -32000)
        };
        using var done = new CancellationTokenSource();
        using var process = Process.GetCurrentProcess();
        window.Show();
        var clock = Stopwatch.StartNew();
        int lines = 0, updates = 0, next = Warmup;
        Sample? previous = null;
        void Tick(int target)
        {
            while (lines < target)
            {
                lines++;
                buffer.WriteLine($"UPDATE {lines:D6} / CHANNEL {lines % 8:D2}");
            }
            face.Present(buffer.GetViewportSnapshot());
            updates++;
            if (target < next * Rate) return;
            process.Refresh();
            var now = new Sample(clock.Elapsed.TotalSeconds, lines, updates, face.BitmapUpdates,
                process.TotalProcessorTime.TotalSeconds, GC.GetTotalAllocatedBytes(),
                GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2), GC.GetTotalPauseDuration().TotalMilliseconds);
            if (previous is { } p)
            {
                double dt = now.Time - p.Time;
                csv.WriteLine(FormattableString.Invariant($"{now.Time - Warmup:F3},{dt:F3},{lines - p.Lines},{updates - p.Updates},{now.Bitmaps - p.Bitmaps},{100 * (now.Cpu - p.Cpu) / dt:F3},{process.WorkingSet64},{process.PrivateMemorySize64},{GC.GetTotalMemory(false)},{now.Allocated - p.Allocated},{now.G0 - p.G0},{now.G1 - p.G1},{now.G2 - p.G2},{now.Paused - p.Paused:F3},{process.HandleCount}"));
                if (now.Bitmaps == p.Bitmaps) throw new InvalidOperationException("No CRT bitmap produced in sample interval.");
            }
            previous = now;
            next += Interval;
        }

        // Pace on a worker so sleeping never blocks Avalonia. Coalesce overdue lines.
        var worker = Task.Run(() =>
        {
            try
            {
                const int total = (Warmup + Duration) * Rate;
                int sent = 0;
                while (sent < total)
                {
                    double wait = (sent + 1) * 1000d / Rate - clock.Elapsed.TotalMilliseconds;
                    if (wait > 0) Thread.Sleep((int)Math.Ceiling(wait));
                    int target = Math.Min(total, (int)(clock.Elapsed.TotalSeconds * Rate));
                    if (target <= sent) continue;
                    Dispatcher.UIThread.Invoke(() => Tick(target));
                    sent = target;
                }
            }
            finally { done.Cancel(); }
        });
        try
        {
            Dispatcher.UIThread.MainLoop(done.Token);
            worker.GetAwaiter().GetResult();
            if (next != Warmup + Duration + Interval) throw new InvalidOperationException("Incomplete CRT monitor run.");
        }
        finally { window.Close(); }
    }

    private readonly record struct Sample(double Time, int Lines, int Updates, long Bitmaps,
        double Cpu, long Allocated, int G0, int G1, int G2, double Paused);
}
