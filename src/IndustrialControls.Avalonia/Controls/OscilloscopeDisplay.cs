using System;
using System.Collections.Generic;
using System.Globalization;
using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Oscilloscopio industriale a singola traccia.
/// </summary>
public sealed class OscilloscopeDisplay : Control
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, string>(
            nameof(Title), string.Empty);

    public static readonly StyledProperty<double> VerticalMinimumProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, double>(
            nameof(VerticalMinimum), -1.0);

    public static readonly StyledProperty<double> VerticalMaximumProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, double>(
            nameof(VerticalMaximum), 1.0);

    public static readonly StyledProperty<double> TriggerLevelProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, double>(
            nameof(TriggerLevel), 0.0);

    public static readonly StyledProperty<double> TimebaseMillisecondsProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, double>(
            nameof(TimebaseMilliseconds),
            100.0,
            validate: value => value > 0);

    public static readonly StyledProperty<int> MaxSamplesProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, int>(
            nameof(MaxSamples),
            512,
            validate: value => value is >= 16 and <= 65_536);

    public static readonly StyledProperty<Color> TraceColorProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, Color>(
            nameof(TraceColor), Color.Parse("#58D46C"));

    public static readonly StyledProperty<SignalQuality> QualityProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, SignalQuality>(
            nameof(Quality), SignalQuality.Good);

    public static readonly DirectProperty<OscilloscopeDisplay, int> SampleCountProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, int>(
            nameof(SampleCount), control => control.SampleCount);

    public static readonly DirectProperty<OscilloscopeDisplay, double> LastValueProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, double>(
            nameof(LastValue), control => control.LastValue);

    public static readonly DirectProperty<OscilloscopeDisplay, ScopeAcquisitionMode> AcquisitionModeProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, ScopeAcquisitionMode>(
            nameof(AcquisitionMode), control => control.AcquisitionMode);

    public static readonly DirectProperty<OscilloscopeDisplay, double?> SampleRateHzProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, double?>(
            nameof(SampleRateHz), control => control.SampleRateHz);

    public static readonly StyledProperty<ScopeTriggerMode> TriggerModeProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, ScopeTriggerMode>(
            nameof(TriggerMode), ScopeTriggerMode.Roll, validate: value => Enum.IsDefined(value));

    public static readonly StyledProperty<ScopeTriggerEdge> TriggerEdgeProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, ScopeTriggerEdge>(
            nameof(TriggerEdge), ScopeTriggerEdge.Rising, validate: value => Enum.IsDefined(value));

    public static readonly StyledProperty<double> PretriggerFractionProperty =
        AvaloniaProperty.Register<OscilloscopeDisplay, double>(
            nameof(PretriggerFraction), 0.5, validate: value => double.IsFinite(value) && value is >= 0 and <= 1);

    public static readonly DirectProperty<OscilloscopeDisplay, ScopeCaptureState> CaptureStateProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, ScopeCaptureState>(
            nameof(CaptureState), control => control.CaptureState);

    public static readonly DirectProperty<OscilloscopeDisplay, ScopeTriggerFrame?> CapturedFrameProperty =
        AvaloniaProperty.RegisterDirect<OscilloscopeDisplay, ScopeTriggerFrame?>(
            nameof(CapturedFrame), control => control.CapturedFrame);

    private readonly ScopeTriggerEngine _trigger = new();
    private ScopeCaptureState _captureState;
    private ScopeTriggerFrame? _capturedFrame;

    private ScopeRing<double> _legacySamples = new();
    private readonly ScopeRing<ScopeSample> _timedSamples = new();
    private readonly IReadOnlyList<double> _samples;
    private ScopeAcquisitionMode _acquisitionMode;
    private double? _sampleRateHz;
    private long? _firstTimedIndex;
    private int _sampleCount;
    private double _lastValue;

    static OscilloscopeDisplay()
    {
        AffectsRender<OscilloscopeDisplay>(
            TitleProperty,
            VerticalMinimumProperty,
            VerticalMaximumProperty,
            TriggerLevelProperty,
            TimebaseMillisecondsProperty,
            TraceColorProperty,
            QualityProperty);

        TitleProperty.Changed.AddClassHandler<OscilloscopeDisplay>(
            (control, _) => control.RefreshAutomationMetadata());
        VerticalMinimumProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.RefreshAutomationMetadata());
        VerticalMaximumProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.RefreshAutomationMetadata());
        QualityProperty.Changed.AddClassHandler<OscilloscopeDisplay>(
            (control, _) => control.OnScopeQualityChanged());
        TriggerModeProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.OnTriggerConfigurationChanged());
        TriggerEdgeProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.OnTriggerConfigurationChanged());
        PretriggerFractionProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.OnTriggerConfigurationChanged());
        TriggerLevelProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.OnTriggerConfigurationChanged());
        TimebaseMillisecondsProperty.Changed.AddClassHandler<OscilloscopeDisplay>((control, _) => control.OnTriggerConfigurationChanged());

        MaxSamplesProperty.Changed.AddClassHandler<OscilloscopeDisplay>(
            (control, _) => control.OnMaxSamplesChanged());
    }

    public OscilloscopeDisplay()
    {
        _samples = new SampleValueView(this);
        RefreshAutomationMetadata();
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public double VerticalMinimum
    {
        get => GetValue(VerticalMinimumProperty);
        set => SetValue(VerticalMinimumProperty, value);
    }

    public double VerticalMaximum
    {
        get => GetValue(VerticalMaximumProperty);
        set => SetValue(VerticalMaximumProperty, value);
    }

    public double TriggerLevel
    {
        get => GetValue(TriggerLevelProperty);
        set => SetValue(TriggerLevelProperty, value);
    }

    public double TimebaseMilliseconds
    {
        get => GetValue(TimebaseMillisecondsProperty);
        set => SetValue(TimebaseMillisecondsProperty, value);
    }

    public int MaxSamples
    {
        get => GetValue(MaxSamplesProperty);
        set => SetValue(MaxSamplesProperty, value);
    }

    public Color TraceColor
    {
        get => GetValue(TraceColorProperty);
        set => SetValue(TraceColorProperty, value);
    }

    public SignalQuality Quality
    {
        get => GetValue(QualityProperty);
        set => SetValue(QualityProperty, value);
    }

    public int SampleCount
    {
        get => _sampleCount;
        private set => SetAndRaise(
            SampleCountProperty,
            ref _sampleCount,
            value);
    }

    public double LastValue
    {
        get => _lastValue;
        private set => SetAndRaise(
            LastValueProperty,
            ref _lastValue,
            value);
    }

    /// <summary>Live read-only view of the retained raw values, in acquisition order.</summary>
    public IReadOnlyList<double> Samples => _samples;

    /// <summary>Effective acquisition mode. Legacy is the default.</summary>
    public ScopeAcquisitionMode AcquisitionMode => _acquisitionMode;

    /// <summary>Host-declared sample frequency in Hz, or null in legacy mode.</summary>
    public double? SampleRateHz => _sampleRateHz;

    /// <summary>Live read-only view of retained indexed samples; empty in legacy mode.</summary>
    public IReadOnlyList<ScopeSample> TimedSamples => _timedSamples;

    /// <summary>Synchronization mode for Timed acquisition; legacy never synchronizes.</summary>
    public ScopeTriggerMode TriggerMode { get => GetValue(TriggerModeProperty); set => SetValue(TriggerModeProperty, value); }

    public ScopeTriggerEdge TriggerEdge { get => GetValue(TriggerEdgeProperty); set => SetValue(TriggerEdgeProperty, value); }

    /// <summary>Trigger horizontal position as a fraction of the window (0–1).</summary>
    public double PretriggerFraction { get => GetValue(PretriggerFractionProperty); set => SetValue(PretriggerFractionProperty, value); }

    /// <summary>Synchronization state. Updated after each accepted sample or batch.</summary>
    public ScopeCaptureState CaptureState => _captureState;

    /// <summary>Most recent complete synchronized snapshot, or null. Raw acquisition remains independent.</summary>
    public ScopeTriggerFrame? CapturedFrame => _capturedFrame;

    /// <summary>Arms Single mode for a new capture, retaining any historical frame until replaced.</summary>
    public bool Arm()
    {
        if (!_trigger.Arm(TriggerSettings(), LastTimedIndex)) return false;
        PublishAcquisition();
        return true;
    }

    /// <summary>Cancels a pending Single capture, retaining any completed historical frame.</summary>
    public bool Disarm()
    {
        if (!_trigger.Disarm(TriggerSettings(), LastTimedIndex)) return false;
        PublishAcquisition();
        return true;
    }

    private ScopeTriggerSettings TriggerSettings()
    {
        var valid = TryGetTimedTimebase(out var timebase);
        return new ScopeTriggerSettings(AcquisitionMode, TriggerMode, TriggerEdge, TriggerLevel,
            PretriggerFraction, Quality, MaxSamples, valid, timebase);
    }

    private void OnTriggerConfigurationChanged()
    {
        if (AcquisitionMode != ScopeAcquisitionMode.Timed) return;
        _trigger.Reset(TriggerSettings(), LastTimedIndex);
        PublishAcquisition();
    }

    private void OnScopeQualityChanged()
    {
        if (AcquisitionMode == ScopeAcquisitionMode.Timed)
        {
            _trigger.QualityChanged(TriggerSettings(), LastTimedIndex);
            PublishAcquisition();
        }
        else RefreshAutomationMetadata();
    }

    /// <summary>Starts a new timed session, even when the frequency is unchanged.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Frequency or its reciprocal is invalid.</exception>
    public void ConfigureTimedAcquisition(double sampleRateHz)
    {
        if (!ScopeTimebase.IsValidRate(sampleRateHz))
            throw new ArgumentOutOfRangeException(nameof(sampleRateHz));
        ResetAcquisition(ScopeAcquisitionMode.Timed, sampleRateHz);
    }

    /// <summary>Starts a new legacy session, clearing acquisition data.</summary>
    public void UseLegacyAcquisition() => ResetAcquisition(ScopeAcquisitionMode.LegacySampleIndex, null);

    public bool AddSample(double value)
    {
        if (AcquisitionMode != ScopeAcquisitionMode.LegacySampleIndex || !double.IsFinite(value))
            return false;
        _legacySamples.Add(value, MaxSamples);
        PublishAcquisition();
        return true;
    }

    public void SetSamples(IEnumerable<double> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (AcquisitionMode != ScopeAcquisitionMode.LegacySampleIndex)
            throw new InvalidOperationException("Use indexed samples in timed acquisition mode.");

        // Stage in bounded storage so even a self-view or large enumerable is safe.
        var replacement = new ScopeRing<double>();
        foreach (var sample in samples)
            if (double.IsFinite(sample)) replacement.Add(sample, MaxSamples);
        _legacySamples = replacement;
        PublishAcquisition();
    }

    /// <summary>Appends one indexed sample. Invalid input is rejected without mutation.</summary>
    public bool AddTimedSample(long sampleIndex, double value, SignalQuality quality = SignalQuality.Good)
    {
        var sample = new ScopeSample(sampleIndex, value, quality);
        if (AcquisitionMode != ScopeAcquisitionMode.Timed || !IsValidTimedSample(sample, LastTimedIndex))
            return false;
        AppendTimedValidated(sample, TriggerSettings());
        PublishAcquisition();
        return true;
    }

    /// <summary>Validates an entire block before appending each sample in acquisition order.</summary>
    /// <remarks>Empty blocks are a no-op in timed mode. Mutate on the UI dispatcher.</remarks>
    public bool AddTimedSamples(IEnumerable<ScopeSample> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (AcquisitionMode != ScopeAcquisitionMode.Timed) return false;
        var staged = new List<ScopeSample>();
        var previous = LastTimedIndex;
        foreach (var sample in samples)
        {
            if (!IsValidTimedSample(sample, previous)) return false;
            staged.Add(sample);
            previous = sample.Index;
        }
        if (staged.Count == 0) return true;
        var settings = TriggerSettings();
        foreach (var sample in staged) AppendTimedValidated(sample, settings);
        PublishAcquisition();
        return true;
    }

    private long? LastTimedIndex => _timedSamples.Count == 0 ? null : _timedSamples[^1].Index;

    private static bool IsValidTimedSample(ScopeSample sample, long? previous) =>
        sample.Index >= 0 && (!previous.HasValue || sample.Index > previous.Value) &&
        double.IsFinite(sample.Value) && Enum.IsDefined(sample.Quality);

    private void AppendTimedValidated(ScopeSample sample, ScopeTriggerSettings settings)
    {
        _firstTimedIndex ??= sample.Index;
        _timedSamples.Add(sample, MaxSamples);
        _trigger.Process(sample, _timedSamples, settings);
    }

    internal bool TryGetTimedTimebase(out ScopeTimebase timebase) =>
        ScopeTimebase.TryCreate(SampleRateHz ?? 0, TimebaseMilliseconds, out timebase);

    internal bool TryGetRollWindow(out ScopeTimeWindow window)
    {
        window = default;
        if (!_firstTimedIndex.HasValue || !LastTimedIndex.HasValue || !TryGetTimedTimebase(out var timebase))
            return false;
        window = timebase.RollWindow(_firstTimedIndex.Value, LastTimedIndex.Value);
        return true;
    }

    public void ClearSamples()
    {
        ClearAcquisitionData();
        _trigger.Reset(TriggerSettings(), null);
        PublishAcquisition();
    }

    private void ClearAcquisitionData()
    {
        _legacySamples.Clear();
        _timedSamples.Clear();
        _firstTimedIndex = null;
    }

    private void ResetAcquisition(ScopeAcquisitionMode mode, double? rate)
    {
        ClearAcquisitionData();
        SetAndRaise(AcquisitionModeProperty, ref _acquisitionMode, mode);
        SetAndRaise(SampleRateHzProperty, ref _sampleRateHz, rate);
        _trigger.Reset(TriggerSettings(), null);
        PublishAcquisition();
    }

    private void PublishAcquisition()
    {
        SampleCount = _samples.Count;
        LastValue = _samples.Count == 0 ? 0 : _samples[^1];
        SetAndRaise(CapturedFrameProperty, ref _capturedFrame, _trigger.Frame);
        SetAndRaise(CaptureStateProperty, ref _captureState, _trigger.State);
        RefreshAutomationMetadata();
        InvalidateVisual();
    }

    private sealed class SampleValueView(OscilloscopeDisplay owner) : IReadOnlyList<double>
    {
        public int Count => owner.AcquisitionMode == ScopeAcquisitionMode.Timed
            ? owner._timedSamples.Count : owner._legacySamples.Count;
        public double this[int index] => owner.AcquisitionMode == ScopeAcquisitionMode.Timed
            ? owner._timedSamples[index].Value : owner._legacySamples[index];
        public IEnumerator<double> GetEnumerator()
        {
            for (var i = 0; i < Count; i++) yield return this[i];
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static readonly IBrush FrameBrush = new ImmutableSolidColorBrush(Color.Parse("#07100C"));
    private static readonly IBrush PlotBrush = new ImmutableSolidColorBrush(Color.Parse("#06120B"));
    private static readonly IBrush LabelBrush = new ImmutableSolidColorBrush(Color.Parse("#BFE8C9"));
    private static readonly IImmutableBrush AmberBrush = new ImmutableSolidColorBrush(Color.Parse("#E3C83B"));
    private static readonly ImmutablePen OuterPen = new(new ImmutableSolidColorBrush(Color.Parse("#101312")), 6);
    private static readonly ImmutablePen InnerPen = new(new ImmutableSolidColorBrush(Color.Parse("#6C8177")), 1);
    private static readonly ImmutablePen MinorPen = new(new ImmutableSolidColorBrush(Color.Parse("#123323")), 1);
    private static readonly ImmutablePen MajorPen = new(new ImmutableSolidColorBrush(Color.Parse("#1A4A31")), 1);
    private static readonly ImmutablePen ReferencePen = new(AmberBrush, 1);
    private static readonly ImmutablePen UncertainPen = new(AmberBrush, 2);
    private ImmutablePen? _tracePen;
    private Color _tracePenColor;

    private ImmutablePen GetTracePen()
    {
        if (_tracePen is null || _tracePenColor != TraceColor)
        {
            _tracePenColor = TraceColor;
            _tracePen = new ImmutablePen(new ImmutableSolidColorBrush(TraceColor), 2);
        }
        return _tracePen;
    }

    internal readonly record struct TimedPresentation(IReadOnlyList<ScopeSample> Samples,
        ScopeTriggerFrame? Frame, ScopeTimeWindow? Window)
    {
        internal double Fraction(long index)
        {
            if (Frame is { } frame && frame.TryGetFraction(index, out var f)) return f;
            if (Window is { } window && window.TryGetFraction(index, out var w)) return w;
            return double.NaN;
        }
    }

    // Selection is read-only. In particular a frozen frame is never reconstructed
    // from live data, and Normal/Single never display an unsynchronized raw trace.
    internal TimedPresentation GetTimedPresentation()
    {
        if (AcquisitionMode == ScopeAcquisitionMode.Timed && CaptureState != ScopeCaptureState.ConfigInvalid)
        {
            if (CapturedFrame is { } frame) return new(frame.Samples, frame, null);
            if ((TriggerMode == ScopeTriggerMode.Roll ||
                (TriggerMode == ScopeTriggerMode.Auto && CaptureState is ScopeCaptureState.Filling or
                    ScopeCaptureState.FreeRun or ScopeCaptureState.BufferInsufficient)) &&
                TryGetRollWindow(out var window)) return new(TimedSamples, null, window);
        }
        return new(Array.Empty<ScopeSample>(), null, null);
    }

    internal string PresentationState(TimedPresentation presentation)
    {
        if (!ScopeTraceProjection.ValidRange(VerticalMinimum, VerticalMaximum)) return "CONFIG INVALID";
        if (AcquisitionMode == ScopeAcquisitionMode.LegacySampleIndex) return "SAMPLE INDEX / NO TIMEBASE";
        var state = CaptureState switch
        {
            ScopeCaptureState.SingleHold => "SINGLE HOLD",
            ScopeCaptureState.FreeRun => "FREE RUN",
            ScopeCaptureState.BufferInsufficient => "BUFFER INSUFFICIENT",
            ScopeCaptureState.ConfigInvalid => "CONFIG INVALID",
            ScopeCaptureState.QualityBlocked => "QUALITY BLOCKED",
            ScopeCaptureState.Roll when _firstTimedIndex is null || LastTimedIndex is null ||
                (TryGetTimedTimebase(out var t) && LastTimedIndex.GetValueOrDefault() - _firstTimedIndex.GetValueOrDefault() < t.SampleSpan) => "FILLING",
            _ => CaptureState.ToString().ToUpperInvariant()
        };
        if (presentation.Frame is { } frame)
        {
            if (CaptureState is not (ScopeCaptureState.Triggered or ScopeCaptureState.SingleHold)) state += " / HISTORY";
            if (frame.HasGaps) state += " / GAP";
            if (frame.HasNonGoodQuality) state += " / QUALITY";
        }
        return state;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (!double.IsFinite(Bounds.Width) || !double.IsFinite(Bounds.Height) || Bounds.Width < 100 || Bounds.Height < 80) return;
        var frame = new Rect(0, 0, Bounds.Width, Bounds.Height);
        using var frameClip = context.PushClip(frame);
        context.DrawRectangle(FrameBrush, OuterPen, frame);
        context.DrawRectangle(null, InnerPen, frame.Deflate(6));
        var plot = new Rect(38, 28, Bounds.Width - 52, Bounds.Height - 48);
        context.DrawRectangle(PlotBrush, null, plot);
        DrawGrid(context, plot);
        var presentation = GetTimedPresentation();
        if (ScopeTraceProjection.ValidRange(VerticalMinimum, VerticalMaximum))
        {
            using var clip = context.PushClip(plot);
            if (AcquisitionMode == ScopeAcquisitionMode.LegacySampleIndex)
            {
                DrawReference(context, plot, TriggerLevel);
                DrawLegacyTrace(context, plot);
            }
            else if (CaptureState != ScopeCaptureState.ConfigInvalid)
            {
                if (TriggerMode != ScopeTriggerMode.Roll)
                    DrawReference(context, plot, presentation.Frame?.TriggerLevel ?? TriggerLevel);
                DrawTimedTrace(context, plot, presentation);
                if (presentation.Frame is { } captured)
                {
                    var x = plot.Left + captured.PretriggerFraction * plot.Width;
                    context.DrawLine(ReferencePen, new Point(x, plot.Top), new Point(x, plot.Bottom));
                    // Inward marker at both edge positions (0 and 100 percent included).
                    var markerX = Math.Clamp(x, plot.Left + 4, plot.Right - 4);
                    context.DrawLine(ReferencePen, new Point(markerX - 4, plot.Top + 1), new Point(x, plot.Top + 6));
                    context.DrawLine(ReferencePen, new Point(markerX + 4, plot.Top + 1), new Point(x, plot.Top + 6));
                }
            }
        }
        DrawLabels(context, plot, presentation);
    }

    private static void DrawGrid(DrawingContext context, Rect plot)
    {
        for (var index = 0; index <= 10; index++)
        {
            var x = plot.Left + plot.Width * index / 10.0;
            context.DrawLine(index == 5 ? MajorPen : MinorPen, new Point(x, plot.Top), new Point(x, plot.Bottom));
        }
        for (var index = 0; index <= 8; index++)
        {
            var y = plot.Top + plot.Height * index / 8.0;
            context.DrawLine(index == 4 ? MajorPen : MinorPen, new Point(plot.Left, y), new Point(plot.Right, y));
        }
    }

    private void DrawReference(DrawingContext context, Rect plot, double level)
    {
        if (!double.IsFinite(level)) return;
        if (level < VerticalMinimum || level > VerticalMaximum)
        {
            DrawOverflow(context, plot, plot.Right - 7, level > VerticalMaximum, ReferencePen);
            return;
        }
        var y = ScopeTraceProjection.Map(plot, VerticalMinimum, VerticalMaximum, 0, level).Y;
        context.DrawLine(ReferencePen, new Point(plot.Left, y), new Point(plot.Right, y));
    }

    private static void DrawOverflow(DrawingContext context, Rect plot, double x, bool above, ImmutablePen ImmutablePen)
    {
        x = Math.Clamp(x, plot.Left + 3, plot.Right - 3);
        var y = above ? plot.Top + 1 : plot.Bottom - 1;
        var baseY = y + (above ? 5 : -5);
        context.DrawLine(ImmutablePen, new Point(x - 3, baseY), new Point(x, y));
        context.DrawLine(ImmutablePen, new Point(x, y), new Point(x + 3, baseY));
    }

    private void DrawLegacyTrace(DrawingContext context, Rect plot)
    {
        if (!ScopeTraceProjection.Usable(Quality)) return;
        var ImmutablePen = Quality == SignalQuality.Uncertain ? UncertainPen : GetTracePen();
        ScopeTraceVertex? previous = null;
        for (var i = 0; i < _samples.Count; i++)
        {
            var current = new ScopeTraceVertex(new ScopeSample(i, _samples[i], Quality),
                (double)i / Math.Max(1, _samples.Count - 1));
            if (previous is { } p && ScopeTraceProjection.TryClip(plot, VerticalMinimum, VerticalMaximum, p, current, out var from, out var to))
                context.DrawLine(ImmutablePen, from, to);
            DrawVertex(context, plot, current, ImmutablePen, _samples.Count == 1);
            previous = current;
        }
    }

    private void DrawTimedTrace(DrawingContext context, Rect plot, TimedPresentation presentation)
    {
        if (!ScopeTraceProjection.Usable(Quality)) return;
        var goodPen = GetTracePen();
        ImmutablePen PenFor(ScopeTraceVertex v) => Quality == SignalQuality.Uncertain || v.Sample.Quality == SignalQuality.Uncertain ? UncertainPen : goodPen;
        ScopeTraceVertex? previous = null;
        var previousConnected = false;
        var columns = StripChartDecimator.ColumnCount(plot.Width, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);
        ScopeTraceProjection.Walk(presentation.Samples, presentation.Fraction, columns, (current, connected) =>
        {
            if (previous is { } p)
            {
                if (connected)
                {
                    var ImmutablePen = PenFor(p) == UncertainPen || PenFor(current) == UncertainPen ? UncertainPen : goodPen;
                    if (ScopeTraceProjection.TryClip(plot, VerticalMinimum, VerticalMaximum, p, current, out var from, out var to))
                        context.DrawLine(ImmutablePen, from, to);
                }
                else if (!previousConnected) DrawVertex(context, plot, p, PenFor(p), true);
            }
            DrawVertex(context, plot, current, PenFor(current), false);
            previous = current;
            previousConnected = connected;
        });
        if (previous is { } last && !previousConnected) DrawVertex(context, plot, last, PenFor(last), true);
    }

    private void DrawVertex(DrawingContext context, Rect plot, ScopeTraceVertex vertex, ImmutablePen ImmutablePen, bool singleton)
    {
        if (vertex.X is < 0 or > 1) return;
        var point = ScopeTraceProjection.Map(plot, VerticalMinimum, VerticalMaximum, vertex.X, vertex.Sample.Value);
        if (vertex.Sample.Value < VerticalMinimum || vertex.Sample.Value > VerticalMaximum)
            DrawOverflow(context, plot, point.X, vertex.Sample.Value > VerticalMaximum, ImmutablePen);
        else if (singleton) context.DrawEllipse(ImmutablePen.Brush, null, point, 1.5, 1.5);
    }

    private void DrawLabels(DrawingContext context, Rect plot, TimedPresentation presentation)
    {
        var state = PresentationState(presentation);
        var timed = AcquisitionMode == ScopeAcquisitionMode.Timed;
        var validTime = timed && CaptureState != ScopeCaptureState.ConfigInvalid && TryGetTimedTimebase(out _);
        var scale = validTime ? TimebaseMilliseconds.ToString("G6", CultureInfo.InvariantCulture) + " ms/div" : timed ? "NO TIMEBASE" : "INDEX / REF";
        // Split header into non-overlapping title and scale regions. The footer
        // prioritizes state over quality details on very narrow controls.
        var scaleWidth = Math.Min(Bounds.Width - 24, 110);
        DrawLabel(context, Title, new Rect(12, 6, Math.Max(0, Bounds.Width - 24 - scaleWidth), 18), 11, false);
        DrawLabel(context, scale, new Rect(Bounds.Width - 12 - scaleWidth, 7, scaleWidth, 17), 9, true);
        var footer = state + " / " + Quality.ToString().ToUpperInvariant();
        if ((!timed || TriggerMode != ScopeTriggerMode.Roll) && double.IsFinite(TriggerLevel) &&
            (TriggerLevel < VerticalMinimum || TriggerLevel > VerticalMaximum)) footer += " / REF OUT OF RANGE";
        if (timed) footer += " / " + TriggerMode.ToString().ToUpperInvariant();
        if (timed && SampleRateHz is { } rate && validTime) footer += " / " + rate.ToString("G6", CultureInfo.InvariantCulture) + " Sa/s";
        DrawLabel(context, footer, new Rect(12, plot.Bottom + 2, Bounds.Width - 24, 16), 9, false);
    }

    private static void DrawLabel(DrawingContext context, string text, Rect bounds, double size, bool right)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        using var clip = context.PushClip(bounds);
        var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            Typeface.Default, size, LabelBrush);
        context.DrawText(formatted, new Point(right ? Math.Max(bounds.Left, bounds.Right - formatted.Width) : bounds.Left, bounds.Top));
    }

    private void RefreshAutomationMetadata()
    {
        var presentation = GetTimedPresentation();
        var time = AcquisitionMode == ScopeAcquisitionMode.Timed && TryGetTimedTimebase(out _) && CaptureState != ScopeCaptureState.ConfigInvalid
            ? $"; {TimebaseMilliseconds.ToString("G", CultureInfo.InvariantCulture)} ms/div; {SampleRateHz?.ToString("G", CultureInfo.InvariantCulture)} samples/s" : string.Empty;
        IndustrialAutomationMetadata.Apply(this, Title,
            string.Concat(SampleCount, " samples; last value ", LastValue.ToString("0.###", CultureInfo.InvariantCulture),
                "; quality ", Quality, "; ", PresentationState(presentation),
                AcquisitionMode == ScopeAcquisitionMode.Timed ? $"; timed acquisition, {TriggerMode}" : "; legacy acquisition", time,
                presentation.Frame is { } frame ? $"; displayed synchronized frame, {frame.Samples.Count} samples; last value refers to live acquisition" : string.Empty),
            "Oscilloscope");
    }

    private void OnMaxSamplesChanged()
    {
        if (AcquisitionMode == ScopeAcquisitionMode.Timed)
        {
            _timedSamples.Resize(MaxSamples);
            _trigger.Reset(TriggerSettings(), LastTimedIndex);
        }
        else
            _legacySamples.Resize(MaxSamples);
        PublishAcquisition();
    }
}
