using System.Diagnostics;
using System.Globalization;
using System.Runtime;
using System.Security.Cryptography;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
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

internal sealed class H1LiveProbe(string scenario, string output)
{
    private readonly record struct Block(int Id, double Start, double End, long Bytes, int Skipped);
    private readonly List<Block> _blocks = new(600);
    private readonly List<double> _callbacks = new(24000);
    private readonly List<(double Ms, long Bytes)> _memory = new(62);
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
        if (!_timer.IsEnabled) return;
        double ms = _clock.Elapsed.TotalMilliseconds;
        if (_measuring && ms < 60000) _callbacks.Add(ms);
        _window.RequestAnimationFrame(Frame);
    }

    // Only the latest due block is applied. Never replay a backlog in a burst.
    internal static int Due(double ms) => ms is >= 0 and < 60000 ? (int)(ms / 100) : -1;

    private void Tick(object? sender, EventArgs e)
    {
        double ms = _clock.Elapsed.TotalMilliseconds;
        if (!_measuring && ms >= 10000)
        {
            _client = _window.ClientSize;
            _scale = _window.RenderScaling;
            _lostFocus = !_window.IsActive;
            _draws = _diagram?.Draws ?? 0;
            _revision = _diagram?.Document.Revision ?? 0;
            _next = 0;
            _process.Refresh();
            _memory.Add((0, _process.WorkingSet64));
            for (int i = 0; i < 3; i++) _gc[i] = GC.CollectionCount(i);
            _cpu = _process.TotalProcessorTime;
            _utc = DateTime.UtcNow;
            _measuring = true;
            _clock.Restart();
            ms = 0;
        }
        if (ms >= 60000)
        {
            _timer.Stop();
            Save(ms);
            _window.Close();
            return;
        }
        int id = Due(ms);
        if (_diagram != null && id >= _next)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            double start = _clock.Elapsed.TotalMilliseconds;
            _diagram.Apply(id);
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
        _process.Refresh();
        var cpu = (_process.TotalProcessorTime - _cpu).TotalMilliseconds;
        _memory.Add((duration, _process.WorkingSet64));
        for (int i = 0; i < 3; i++) _gc[i] = GC.CollectionCount(i) - _gc[i];
        var draws = (_diagram?.Draws ?? 0) - _draws;
        var valid = _diagram == null || (_blocks.Count == 600 && _blocks[^1].Id == 599 && _blocks[^1].End <= 60000 &&
            _diagram.Document.Revision - _revision == 600 && _diagram.Document.Validate().Count == 0 && draws > 0);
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
            lost_focus = _lostFocus, resized = _resized, process_cpu_ms = cpu, gc = _gc, server_gc = GCSettings.IsServerGC,
            culture = CultureInfo.CurrentCulture.Name, runtime = Environment.Version.ToString(),
            working_set_peak_sampled = _memory.Max(m => m.Bytes), ui_callbacks = _callbacks.Count,
            draws_node_0 = draws, blocks = costs.Length, missed = _diagram == null ? 0 : 600 - costs.Length,
            p95_apply_ms = costs.Length == 0 ? (double?)null : costs[(int)Math.Ceiling(.95 * costs.Length) - 1],
            input_sha256 = File.Exists("SHA256SUMS.txt") ? Hash("SHA256SUMS.txt") : null,
            demo_sha256 = Hash(typeof(H1LiveProbe).Assembly.Location), library_sha256 = Hash(typeof(IndustrialDiagram).Assembly.Location)
        }, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllLines(PathFor("SHA256SUMS.txt"), Directory.GetFiles(output).Order(StringComparer.Ordinal)
            .Select(path => $"{Hash(path)}  {Path.GetFileName(path)}").ToArray());
    }
}
