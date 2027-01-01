using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

// Listen to the controls' actual notifications. Do not drive the animation from the sampler.
internal sealed class H1TimingProbe
{
    internal const string Message = "INDUSTRIAL90 0123456789";
    private const int Cells = 12;
    private const long Duration = 60 * TimeSpan.TicksPerSecond;
    private const double PerMs = TimeSpan.TicksPerMillisecond;
    private readonly record struct Sample(long Elapsed, long Pulse, string? Text);
    private readonly List<Sample>[] _samples;
    private readonly string?[] _initial;
    private readonly int[] _updates;
    private readonly SharedDispatcherClock _driver;
    private readonly Stopwatch _elapsed;
    private readonly int _baseline;
    private readonly long _period;
    private long _origin;
    private bool _recording, _attached, _detached;
    private int _after;
    internal UniformGrid Panel { get; }
    internal bool IsMarquee { get; }
    internal int Count => _samples.Length;
    internal int Interval { get; }
    internal static bool Supports(string id) => id is
        "L01-1" or "L01-10" or "L01-50" or
        "L02-220-1" or "L02-220-10" or "L02-220-50" or
        "L02-650-1" or "L02-650-10" or "L02-650-50";

    internal H1TimingProbe(string id, Stopwatch elapsed)
    {
        if (!Supports(id)) throw new ArgumentOutOfRangeException(nameof(id));
        _elapsed = elapsed;
        string[] fields = id.Split('-');
        IsMarquee = fields[0] == "L01";
        Interval = IsMarquee ? 180 : int.Parse(fields[1], CultureInfo.InvariantCulture);
        _period = Interval * TimeSpan.TicksPerMillisecond;
        int n = int.Parse(fields[^1], CultureInfo.InvariantCulture);
        int columns = Math.Min(5, n);
        Panel = new UniformGrid { Columns = columns, Rows = n / columns,
            Width = columns * 360, Height = n / columns * 96 };
        _driver = SharedDispatcherClock.For(Panel.Dispatcher);
        _baseline = _driver.ActiveCount;
        _samples = new List<Sample>[n];
        _initial = new string?[n];
        _updates = new int[n];
        for (int i = 0; i < n; i++)
        {
            int index = i;
            _samples[i] = new List<Sample>(400);
            if (IsMarquee)
            {
                var display = new LedMarqueeDisplay { Width = 352, Height = 80, Text = Message,
                    IsRunning = true, ScrollIntervalMilliseconds = Interval, VisibleCharacters = Cells,
                    AutoFitVisibleCharacters = false, MatrixSize = LedMatrixSize.Font7x9,
                    CharacterSpacing = 1, EndPauseCharacters = 0 };
                display.PropertyChanged += (_, e) =>
                {
                    if (e.Property == LedMarqueeDisplay.DisplayTextProperty) Record(index, display.DisplayText);
                };
                Panel.Children.Add(display);
            }
            else
            {
                var lamp = new IndustrialLamp { IsOn = true, ShowLabel = false, Width = 34, Height = 34,
                    State = Interval == 220 ? IndustrialLampState.BlinkingFast : IndustrialLampState.BlinkingSlow };
                lamp.PropertyChanged += (_, e) =>
                {
                    if (e.Property == IndustrialLamp.EffectiveOpacityProperty) Record(index, null);
                };
                Panel.Children.Add(lamp);
            }
        }
    }

    private void Record(int index, string? text)
    {
        if (!_recording) return;
        long ticks = _elapsed.Elapsed.Ticks;
        if (ticks < Duration) _samples[index].Add(new(ticks, _driver.NowTicks, text));
    }

    private int RasterCount(int index) =>
        Panel.Children[index].GetVisualDescendants().OfType<LedMatrixDial>().SingleOrDefault()?.RasterUpdates ?? -1;

    internal void Prepare()
    {
        _attached = _driver.ActiveCount == _baseline + Count && _driver.IsDriverRunning;
        for (int i = 0; IsMarquee && i < Count; i++)
        {
            var display = (LedMarqueeDisplay)Panel.Children[i];
            _initial[i] = display.DisplayText;
            _updates[i] = RasterCount(i);
            _attached &= display.EffectiveVisibleCharacters == Cells && _updates[i] >= 0;
        }
    }

    internal void Begin()
    {
        _origin = _driver.NowTicks;
        _recording = true;
    }

    internal void Detach()
    {
        _recording = false;
        _attached &= _driver.ActiveCount == _baseline + Count && _driver.IsDriverRunning;
        for (int i = 0; IsMarquee && i < Count; i++) _updates[i] = RasterCount(i) - _updates[i];
        Panel.Children.Clear();
        _after = _driver.ActiveCount;
        _detached = DriverRestored;
    }

    internal void ObserveDetach() => _detached &= DriverRestored;

    internal bool DriverRestored => _driver.ActiveCount == _baseline && _driver.IsDriverRunning == (_baseline > 0);

    // Every 12-character viewport is unique, including the single all-space viewport.
    internal static int Position(string? window)
    {
        if (window?.Length != Cells) return -1;
        string source = new string(' ', Cells) + Message;
        return (source + source[..(Cells - 1)]).IndexOf(window, StringComparison.Ordinal);
    }

    internal static int Skipped(int previous, int current)
    {
        int cycle = Message.Length + Cells;
        return (current - previous + cycle - 1) % cycle;
    }

    internal static double? P95(List<double> values)
    {
        if (values.Count == 0) return null;
        values.Sort();
        return values[(int)Math.Ceiling(.95 * values.Count) - 1];
    }

    internal static long ExpectedChanges(long start, long period) =>
        (start + Duration - 1) / period - start / period;

    internal bool Save(string output, double observationMs)
    {
        bool valid = _attached && _detached && DriverRestored && observationMs >= 5000;
        using var raw = new StreamWriter(Path.Combine(output, "events.csv"));
        using var summary = new StreamWriter(Path.Combine(output, "instances.csv"));
        raw.WriteLine("instance,elapsed_ms,shared_pulse_ticks,position_or_phase,interval_ms,lateness_ms");
        summary.WriteLine("instance,events,p95_interval_ms,p95_lateness_ms,skipped_characters,missed_phases,raster_updates");
        static string Number(double? x) => x?.ToString("F6", CultureInfo.InvariantCulture) ?? "";
        for (int i = 0; i < Count; i++)
        {
            var intervals = new List<double>();
            var delays = new List<double>();
            int position = Position(_initial[i]), skips = 0;
            long previous = -1, phase = _origin / _period;
            if (IsMarquee) valid &= position >= 0;
            foreach (var sample in _samples[i])
            {
                double? interval = null, delay = null;
                if (previous >= 0)
                {
                    interval = (sample.Elapsed - previous) / PerMs;
                    intervals.Add(interval.Value);
                }
                previous = sample.Elapsed;
                if (IsMarquee)
                {
                    int next = Position(sample.Text);
                    valid &= next >= 0;
                    if (next >= 0 && position >= 0) skips += Skipped(position, next);
                    position = next;
                }
                else
                {
                    long next = sample.Pulse / _period;
                    valid &= next > phase;
                    phase = next;
                    // NowTicks is frozen at pulse start. Include dispatch within that pulse.
                    delay = Math.Max(0, (_origin + sample.Elapsed - phase * _period) / PerMs);
                    delays.Add(delay.Value);
                }
                raw.WriteLine(FormattableString.Invariant(
                    $"{i},{sample.Elapsed / PerMs:F6},{sample.Pulse},{(IsMarquee ? position : phase)},{Number(interval)},{Number(delay)}"));
            }
            int count = _samples[i].Count;
            long missed = ExpectedChanges(_origin, _period) - count;
            valid &= count >= 2 && (IsMarquee ? skips == 0 && _updates[i] > 0 : missed >= 0);
            string tail = IsMarquee ? $"{skips},,{_updates[i]}" : $",{missed},";
            summary.WriteLine($"{i},{count},{Number(P95(intervals))},{Number(P95(delays))},{tail}");
        }
        File.WriteAllLines(Path.Combine(output, "driver.txt"), new[] {
            $"instances={Count}", $"period_ms={Interval}", $"origin_ticks={_origin}",
            $"baseline={_baseline}", $"attached_ok={_attached}", $"after_detach={_after}",
            $"after_observation={_driver.ActiveCount}", $"driver_running={_driver.IsDriverRunning}",
            $"observation_ms={Number(observationMs)}", $"restored={_detached && DriverRestored}" });
        return valid;
    }
}
