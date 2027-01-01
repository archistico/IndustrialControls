using System.Diagnostics;
using System.Globalization;
using System.Runtime;
using System.Security.Cryptography;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;

namespace IndustrialControls.Avalonia.Demo;

internal sealed class H1Diagram : IDiagramSymbolRenderer
{
    private readonly string[] _values = Enumerable.Range(0, 100)
        .Select(i => i.ToString(CultureInfo.InvariantCulture)).ToArray();
    internal DiagramDocument Document { get; } = new();
    internal int Draws { get; private set; }

    internal H1Diagram()
    {
        using var batch = Document.BeginUpdate();
        for (int i = 0; i < 32; i++)
            Document.Nodes.Add(new DiagramNode($"N{i}") { Label = $"N{i}", Symbol = DiagramSymbol.Pump,
                X = 180 + i % 8 * 200, Y = 180 + i / 8 * 180, Width = 160, Height = 120 });
        for (int i = 0; i < 31; i++) Link(i, i + 1);
        for (int i = 0; i < 5; i++) Link(i, i + 8);

        void Link(int from, int to) => Document.Connections.Add(new DiagramConnection($"C{from}-{to}")
            { SourceId = $"N{from}", TargetId = $"N{to}" });
    }

    internal void Apply(int index)
    {
        using var batch = Document.BeginUpdate();
        for (int i = 0; i < Document.Nodes.Count; i++)
            Document.Nodes[i].ValueText = _values[(index + i) % 100];
    }

    public bool Render(DrawingContext context, DiagramNode node, Rect iconBounds, IBrush stateBrush)
    {
        if (ReferenceEquals(node, Document.Nodes[0])) Draws++;
        return false;
    }
}

internal sealed class H1GaugeBatch
{
    private readonly DigitalGauge[] _gauges = new DigitalGauge[10];
    private readonly double[,] _values = new double[600, 10];
    private readonly bool _hostNames;
    internal UniformGrid Panel { get; } = new() { Columns = 5, Rows = 2, Width = 1600, Height = 260 };
    internal int ValueChanges { get; private set; }
    internal int HelpChanges { get; private set; }

    internal H1GaugeBatch(string scenario)
    {
        if (scenario is not ("L03-default" or "L03-override" or "L03-stable"))
            throw new ArgumentOutOfRangeException(nameof(scenario));
        _hostNames = scenario == "L03-override";
        for (int i = 0; i < _gauges.Length; i++)
        {
            var gauge = new DigitalGauge { Title = $"G{i}", Minimum = 0, Maximum = 100 };
            if (_hostNames) gauge.SetValue(AutomationProperties.NameProperty, $"Host {i}");
            _gauges[i] = gauge;
            Panel.Children.Add(gauge);
            for (int k = 0; k < 600; k++)
                _values[k, i] = scenario == "L03-stable" ? 50 : (k + i) % 100;
            gauge.PropertyChanged += (_, e) =>
            {
                if (e.Property == GaugeBase.ValueProperty) ValueChanges++;
                if (e.Property == AutomationProperties.HelpTextProperty) HelpChanges++;
            };
        }
    }

    internal void ResetCounters() => ValueChanges = HelpChanges = 0;

    internal void Apply(int index)
    {
        for (int i = 0; i < _gauges.Length; i++)
            _gauges[i].Value = _values[index, i];
    }

    internal bool Verify(int index)
    {
        for (int i = 0; i < _gauges.Length; i++)
            if (_gauges[i].Value != _values[index, i] ||
                AutomationProperties.GetName(_gauges[i]) != (_hostNames ? $"Host {i}" : $"G{i}"))
                return false;
        return true;
    }
}

internal sealed class H1LiveProbe(string scenario, string output)
{
    private readonly record struct Block(int Id, double Start, double End, long Bytes, int Skipped);
    private readonly List<Block> _blocks = new(600);
    private readonly List<double> _callbacks = new(24000);
    private readonly List<(double Ms, long Bytes)> _memory = new(62);
    private H1ChartProbe? _chart;
    private H1TimingProbe? _timing;
    private double _duration, _cpuMs;
    private Stopwatch? _observation;
    private H1GaugeBatch? _gauges;
    private readonly H1Diagram? _diagram = scenario == "L08" ? new() : null;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(10) };
    private readonly Stopwatch _clock = new();
    private Process _process = null!;
    private Window _window = null!;
    private DateTime _utc;
    private TimeSpan _cpu;
    private Size _client;
    private double _scale;
    private int _next, _draws;
    private long _revision;
    private readonly int[] _gc = new int[3];
    private bool _measuring, _lostFocus, _resized;
    internal bool Completed { get; private set; }

    internal Window CreateWindow()
    {
        Directory.CreateDirectory(output);
        if (Directory.EnumerateFileSystemEntries(output).Any())
            throw new IOException("H1 requires an empty output directory.");
        using (File.Open(Path.Combine(output, "started.txt"), FileMode.CreateNew)) { }
        _process = Process.GetCurrentProcess();
        _window = new Window { Title = $"Industrial90 H1 {scenario}", WindowState = WindowState.FullScreen };
        if (_diagram != null)
            _window.Content = new IndustrialDiagram { Document = _diagram.Document,
                IsAnimationEnabled = false, SymbolRenderer = _diagram };
        if (scenario.StartsWith("L03-", StringComparison.Ordinal))
        {
            _gauges = new H1GaugeBatch(scenario);
            _window.Content = _gauges.Panel;
        }
        if (H1ChartProbe.Supports(scenario))
        {
            _chart = new H1ChartProbe(scenario);
            _window.Content = _chart.View;
        }
        if (H1TimingProbe.Supports(scenario))
        {
            _timing = new H1TimingProbe(scenario, _clock);
            _window.Content = _timing.Panel;
        }
        _window.Opened += (_, _) =>
        {
            _clock.Start();
            _timer.Tick += Tick;
            _timer.Start();
            _window.RequestAnimationFrame(Frame);
        };
        _window.Deactivated += (_, _) => _lostFocus |= _measuring;
        _window.Closed += (_, _) => { _timer.Stop(); _process.Dispose(); };
        return _window;
    }

    private void Frame(TimeSpan _)
    {
        if (!_timer.IsEnabled || _observation != null) return;
        double ms = _clock.Elapsed.TotalMilliseconds;
        if (_measuring && ms < 60000) _callbacks.Add(ms);
        _window.RequestAnimationFrame(Frame);
    }

    // Only the latest due block is applied. Never replay a backlog in a burst.
    internal static int Due(double ms) => ms is >= 0 and < 60000 ? (int)(ms / 100) : -1;

    private void Tick(object? sender, EventArgs e)
    {
        double ms = _clock.Elapsed.TotalMilliseconds;
        if (_observation != null)
        {
            _timing!.ObserveDetach();
            _resized |= _client != _window.ClientSize || _scale != _window.RenderScaling;
            if (_observation.ElapsedMilliseconds < 5000) return;
            _timer.Stop();
            Save(_duration);
            _window.Close();
            return;
        }
        if (!_measuring && ms >= 10000)
        {
            _client = _window.ClientSize;
            _scale = _window.RenderScaling;
            _lostFocus = !_window.IsActive;
            _draws = _diagram?.Draws ?? 0;
            _revision = _diagram?.Document.Revision ?? 0;
            _chart?.Reset();
            _gauges?.ResetCounters();
            _timing?.Prepare();
            _next = 0;
            _process.Refresh();
            _memory.Add((0, _process.WorkingSet64));
            for (int i = 0; i < 3; i++) _gc[i] = GC.CollectionCount(i);
            _cpu = _process.TotalProcessorTime;
            _utc = DateTime.UtcNow;
            _measuring = true;
            _clock.Restart();
            _timing?.Begin();
            ms = 0;
        }
        if (ms >= 60000)
        {
            _duration = ms;
            _process.Refresh();
            _cpuMs = (_process.TotalProcessorTime - _cpu).TotalMilliseconds;
            _memory.Add((ms, _process.WorkingSet64));
            for (int i = 0; i < 3; i++) _gc[i] = GC.CollectionCount(i) - _gc[i];
            if (_timing != null)
            {
                _timing.Detach();
                _observation = Stopwatch.StartNew();
                return;
            }
            _timer.Stop();
            Save(ms);
            _window.Close();
            return;
        }
        int id = Due(ms);
        if ((_diagram != null || _gauges != null || _chart != null) && id >= _next)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            double start = _clock.Elapsed.TotalMilliseconds;
            if (_chart != null) _chart.Apply(id);
            else if (_gauges != null) _gauges.Apply(id);
            else _diagram!.Apply(id);
            double end = _clock.Elapsed.TotalMilliseconds;
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            if (_measuring) _blocks.Add(new(id, start, end, bytes, id - _next));
            _next = id + 1;
        }
        if (!_measuring) return;
        _resized |= _client != _window.ClientSize || _scale != _window.RenderScaling;
        if (ms >= _memory.Count * 1000)
        {
            _process.Refresh();
            _memory.Add((ms, _process.WorkingSet64));
        }
    }

    private void Save(double duration)
    {
        var draws = (_diagram?.Draws ?? 0) - _draws;
        bool hasBlocks = _diagram != null || _gauges != null || _chart != null;
        bool valid = !hasBlocks || (_blocks.Count == 600 && _blocks[^1].Id == 599 && _blocks[^1].End <= 60000);
        if (_diagram != null)
            valid &= _diagram.Document.Revision - _revision == 600 && _diagram.Document.Validate().Count == 0 && draws > 0;
        if (_gauges != null)
            valid &= _gauges.Verify(599) && _gauges.ValueChanges == (scenario == "L03-stable" ? 0 : 6000);
        if (_timing != null)
            valid &= _timing.Save(output, _observation!.Elapsed.TotalMilliseconds);
        bool? chartValid = _chart?.Verify();
        if (_chart != null)
            valid &= chartValid == true && _chart.View.Bounds.Width >= _chart.View.Width &&
                _chart.View.Bounds.Height >= _chart.View.Height && _client.Width >= _chart.View.Width &&
                _client.Height >= _chart.View.Height;
        var allocations = _blocks.Select(b => b.Bytes).Order().ToArray();
        string PathFor(string name) => Path.Combine(output, name);
        static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        File.WriteAllLines(PathFor("blocks.csv"), _blocks.Select(b => FormattableString.Invariant(
            $"{b.Id},{b.Id * 100},{b.Start:F6},{b.End:F6},{b.Start - b.Id * 100:F6},{b.End - b.Start:F6},{b.Bytes},{b.Skipped}"))
            .Prepend("id,due_ms,start_ms,end_ms,lateness_ms,apply_ms,ui_alloc_bytes,skipped"));
        File.WriteAllLines(PathFor("callbacks.csv"), _callbacks.Select(t => t.ToString("F6", CultureInfo.InvariantCulture)).Prepend("ui_ms"));
        File.WriteAllLines(PathFor("memory.csv"), _memory.Select(m => FormattableString.Invariant(
            $"{m.Ms:F6},{m.Bytes}")).Prepend("ms,working_set_bytes"));
        Completed = valid && !_lostFocus && !_resized && _callbacks.Count > 1 &&
            _window.WindowState == WindowState.FullScreen && _window.IsActive;
        var costs = _blocks.Select(b => b.End - b.Start).Order().ToArray();
        File.WriteAllText(PathFor("summary.json"), JsonSerializer.Serialize(new
        {
            scenario, status = Completed ? "OPEN" : "INVALID", profile = "Unverified display, backend and presentation",
            utc = _utc, duration_ms = duration, width = _client.Width, height = _client.Height, scaling = _scale,
            lost_focus = _lostFocus, resized = _resized, process_cpu_ms = _cpuMs, gc = _gc, server_gc = GCSettings.IsServerGC,
            culture = CultureInfo.CurrentCulture.Name, runtime = Environment.Version.ToString(),
            working_set_peak_sampled = _memory.Max(m => m.Bytes), ui_callbacks = _callbacks.Count,
            chart_operation = _chart?.Operation, chart_verified = chartValid,
            chart_width = _chart?.View.Bounds.Width, chart_height = _chart?.View.Bounds.Height,
            timing_instances = _timing?.Count, period_ms = _timing?.Interval,
            draws_node_0 = draws, blocks = costs.Length, missed = hasBlocks ? 600 - costs.Length : 0,
            value_changes = _gauges?.ValueChanges, help_changes = _gauges?.HelpChanges,
            p95_ui_alloc_bytes_batch = allocations.Length == 0 ? (long?)null :
                allocations[(int)Math.Ceiling(.95 * allocations.Length) - 1],
            p95_apply_ms = costs.Length == 0 ? (double?)null : costs[(int)Math.Ceiling(.95 * costs.Length) - 1],
            input_sha256 = File.Exists("SHA256SUMS.txt") ? Hash("SHA256SUMS.txt") : null,
            demo_sha256 = Hash(typeof(H1LiveProbe).Assembly.Location), library_sha256 = Hash(typeof(IndustrialDiagram).Assembly.Location)
        }, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllLines(PathFor("SHA256SUMS.txt"), Directory.GetFiles(output).Order(StringComparer.Ordinal)
            .Select(path => $"{Hash(path)}  {Path.GetFileName(path)}").ToArray());
    }
}
