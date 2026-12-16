using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive multichannel level indicator with a shared engineering scale and independent peaks.</summary>
public sealed class LevelMeter : TemplatedControl
{
    public static readonly StyledProperty<bool> IsCompactProperty = AvaloniaProperty.Register<LevelMeter, bool>(nameof(IsCompact));
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<LevelMeter, string>(nameof(Title), "LEVEL METER");
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(Minimum), 0);
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(Maximum), 100);
    public static readonly StyledProperty<double> WarningThresholdProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(WarningThreshold), double.NaN);
    public static readonly StyledProperty<double> ErrorThresholdProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(ErrorThreshold), double.NaN);
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<LevelMeter, string>(nameof(Unit), "%");
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<LevelMeter, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 6);
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<LevelMeter, Orientation>(nameof(Orientation), Orientation.Vertical, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<LevelMeterStyle> MeterStyleProperty = AvaloniaProperty.Register<LevelMeter, LevelMeterStyle>(nameof(MeterStyle), LevelMeterStyle.Segmented, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<int> SegmentCountProperty = AvaloniaProperty.Register<LevelMeter, int>(nameof(SegmentCount), 20, validate: v => v is >= 2 and <= 100);
    public static readonly StyledProperty<bool> ShowInactiveSegmentsProperty = AvaloniaProperty.Register<LevelMeter, bool>(nameof(ShowInactiveSegments), true);
    public static readonly StyledProperty<bool> ShowPeakProperty = AvaloniaProperty.Register<LevelMeter, bool>(nameof(ShowPeak), true);
    public static readonly StyledProperty<double> PeakHoldSecondsProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(PeakHoldSeconds), 1, validate: v => double.IsFinite(v) && v >= 0);
    public static readonly StyledProperty<double> PeakDecayPerSecondProperty = AvaloniaProperty.Register<LevelMeter, double>(nameof(PeakDecayPerSecond), 30, validate: v => double.IsFinite(v) && v > 0);
    public static readonly StyledProperty<LevelMeterChannelCollection?> ChannelsProperty = AvaloniaProperty.Register<LevelMeter, LevelMeterChannelCollection?>(nameof(Channels), null);
    public static readonly DirectProperty<LevelMeter, IReadOnlyList<LevelMeterReading>> ReadingsProperty = AvaloniaProperty.RegisterDirect<LevelMeter, IReadOnlyList<LevelMeterReading>>(nameof(Readings), c => c.Readings);
    private IReadOnlyList<LevelMeterReading> _readings = Array.Empty<LevelMeterReading>();
    private readonly Dictionary<LevelMeterChannel, LevelMeterPeak> _peaks = new();
    private readonly HashSet<LevelMeterChannel> _observed = new();
    private LevelMeterChannelCollection? _subscribed;
    private readonly SharedControlTimer _timer;
    private bool _attached;
    private long _lastTick;

    static LevelMeter()
    {
        ChannelsProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.Connect());
        MinimumProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        MaximumProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        WarningThresholdProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        ErrorThresholdProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        ShowPeakProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        PeakHoldSecondsProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        PeakDecayPerSecondProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.ResetPeaks());
        TitleProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.Publish());
        UnitProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.Publish());
        DecimalPlacesProperty.Changed.AddClassHandler<LevelMeter>((c, _) => c.Publish());
    }
    public LevelMeter()
    {
        Focusable = false;
        _timer = new SharedControlTimer(Dispatcher) { Interval = TimeSpan.FromMilliseconds(50) };
        _timer.Tick += (_, _) => { SyncClock(); Publish(); };
        SetCurrentValue(ChannelsProperty, new LevelMeterChannelCollection());
    }
    /// <summary>Hide the numeric and status readouts for all channels.</summary>
    public bool IsCompact { get => GetValue(IsCompactProperty); set => SetValue(IsCompactProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double WarningThreshold { get => GetValue(WarningThresholdProperty); set => SetValue(WarningThresholdProperty, value); }
    public double ErrorThreshold { get => GetValue(ErrorThresholdProperty); set => SetValue(ErrorThresholdProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public LevelMeterStyle MeterStyle { get => GetValue(MeterStyleProperty); set => SetValue(MeterStyleProperty, value); }
    public int SegmentCount { get => GetValue(SegmentCountProperty); set => SetValue(SegmentCountProperty, value); }
    public bool ShowInactiveSegments { get => GetValue(ShowInactiveSegmentsProperty); set => SetValue(ShowInactiveSegmentsProperty, value); }
    public bool ShowPeak { get => GetValue(ShowPeakProperty); set => SetValue(ShowPeakProperty, value); }
    public double PeakHoldSeconds { get => GetValue(PeakHoldSecondsProperty); set => SetValue(PeakHoldSecondsProperty, value); }
    public double PeakDecayPerSecond { get => GetValue(PeakDecayPerSecondProperty); set => SetValue(PeakDecayPerSecondProperty, value); }
    public LevelMeterChannelCollection? Channels { get => GetValue(ChannelsProperty); set => SetValue(ChannelsProperty, value); }
    public IReadOnlyList<LevelMeterReading> Readings { get => _readings; private set => SetAndRaise(ReadingsProperty, ref _readings, value); }
    private LevelMeterScale Scale => new(Minimum, Maximum, WarningThreshold, ErrorThreshold);

    // Weak listener targets avoid retaining this control through externally owned channels/collections.
    private NotifyCollectionChangedEventHandler? _collectionHandler;
    private EventHandler<AvaloniaPropertyChangedEventArgs>? _channelHandler;
    private void Connect()
    {
        if (_subscribed is not null && _collectionHandler is not null) _subscribed.CollectionChanged -= _collectionHandler;
        if (_channelHandler is not null) foreach (var channel in _observed) channel.PropertyChanged -= _channelHandler;
        _observed.Clear(); _peaks.Clear(); _samples.Clear();
        _subscribed = Channels;
        var weak = new WeakReference<LevelMeter>(this);
        _collectionHandler = (_, _) => { if (weak.TryGetTarget(out var meter)) meter.Reconcile(); };
        _channelHandler = (sender, args) => { if (weak.TryGetTarget(out var meter) && sender is LevelMeterChannel channel) meter.ChannelChanged(channel, args); };
        if (_subscribed is not null) _subscribed.CollectionChanged += _collectionHandler;
        Reconcile();
    }
    private void Reconcile()
    {
        SyncClock();
        var current = Channels?.OfType<LevelMeterChannel>().ToHashSet() ?? new HashSet<LevelMeterChannel>();
        foreach (var channel in _observed.Except(current).ToArray())
        {
            channel.PropertyChanged -= _channelHandler;
            _observed.Remove(channel); _peaks.Remove(channel); _samples.Remove(channel);
        }
        foreach (var channel in current.Except(_observed))
        {
            _observed.Add(channel); channel.PropertyChanged += _channelHandler;
            Observe(channel);
        }
        Publish();
    }
    private void ChannelChanged(LevelMeterChannel channel, AvaloniaPropertyChangedEventArgs args)
    {
        // Advance against the preceding sample before accepting the new one.
        if (args.Property == LevelMeterChannel.ValueProperty || args.Property == LevelMeterChannel.QualityProperty)
        {
            SyncClock();
            Observe(channel);
        }
        Publish();
    }
    private readonly Dictionary<LevelMeterChannel, double?> _samples = new();
    private double? Sample(LevelMeterChannel channel) => ShowPeak && Scale.IsValid && channel.Quality == SignalQuality.Good && double.IsFinite(channel.Value)
        ? Math.Clamp(channel.Value, Minimum, Maximum) : null;
    private void Observe(LevelMeterChannel channel)
    {
        var sample = Sample(channel);
        var previous = _samples.GetValueOrDefault(channel);
        var peak = _peaks.GetValueOrDefault(channel);
        if (sample is double v && peak.Value is double p && previous == p && v < p)
            peak = new LevelMeterPeak(p, PeakHoldSeconds);
        _samples[channel] = sample;
        _peaks[channel] = peak.Observe(sample, PeakHoldSeconds);
    }
    private void ResetPeaks()
    {
        _peaks.Clear(); _samples.Clear();
        foreach (var channel in _observed) Observe(channel);
        _lastTick = Stopwatch.GetTimestamp();
        Publish();
    }
    /// <summary>Advance the peak model explicitly (for detached meters, simulations and deterministic tests).</summary>
    public void AdvanceTime(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(elapsed));
        if (_attached) throw new InvalidOperationException("Attached meters use the dispatcher clock.");
        AdvanceCore(elapsed.TotalSeconds);
        Publish();
    }
    private void AdvanceCore(double seconds)
    {
        if (seconds <= 0) return;
        foreach (var channel in _observed)
            _peaks[channel] = _peaks.GetValueOrDefault(channel).Advance(_samples.GetValueOrDefault(channel), seconds, PeakDecayPerSecond);
    }
    private void SyncClock()
    {
        if (!_attached) return;
        var now = Stopwatch.GetTimestamp();
        if (_lastTick != 0) AdvanceCore(Stopwatch.GetElapsedTime(_lastTick, now).TotalSeconds);
        _lastTick = now;
    }
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true; _lastTick = Stopwatch.GetTimestamp(); Publish();
    }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        SyncClock(); _attached = false; _timer.Stop(); Publish();
        base.OnDetachedFromVisualTree(e);
    }
    private void Publish()
    {
        var scale = Scale;
        var readings = Channels?.OfType<LevelMeterChannel>().Select(channel => scale.Read(channel.Label ?? "", channel.Value, channel.Quality,
            ShowPeak ? _peaks.GetValueOrDefault(channel).Value : null)).ToArray() ?? Array.Empty<LevelMeterReading>();
        Readings = Array.AsReadOnly(readings);
        IndustrialAutomationMetadata.Apply(this, Title, readings.Length == 0 ? "NO CHANNELS" : string.Join("; ", readings.Select((r, i) =>
            (string.IsNullOrWhiteSpace(r.Label) ? $"CH {i + 1}" : r.Label) + ": " + Format(r, DecimalPlaces, Unit) + " " + StatusLabel(r))), "LevelMeter");
        var active = _attached && ShowPeak && _observed.Any(c => _peaks.GetValueOrDefault(c).Value is double peak && _samples.GetValueOrDefault(c) is double value && peak > value);
        if (active && !_timer.IsEnabled) _timer.Start();
        else if (!active && _timer.IsEnabled) _timer.Stop();
    }
    internal static string Format(LevelMeterReading reading, int decimals, string? unit) =>
        (reading.Fraction.HasValue ? reading.Value.ToString("F" + decimals, CultureInfo.InvariantCulture) : "--") + (string.IsNullOrEmpty(unit) ? "" : " " + unit);
    internal static string StatusLabel(LevelMeterReading reading)
    {
        var label = ReadoutStrings.Level(reading.Status);
        return reading.Quality == SignalQuality.Good ? label : label + " / " + (Enum.IsDefined(reading.Quality) ? ReadoutStrings.Quality(reading.Quality) : reading.Quality.ToString().ToUpperInvariant());
    }
}
