using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly double[] _scopeSamples = new double[192];

    private readonly SignalTraceSeries _powerSeries;
    private readonly SignalTraceSeries _pressureSeries;
    private readonly SignalTraceSeries _frequencySeries;
    private readonly SignalTraceSeries _levelSeries;
    private readonly SignalTraceSeries _valveSeries;

    private double _simulationTime;
    private int _qualityIndex;
    private int _timerTicks;
    private WindowState _beforeFullScreen = WindowState.Normal;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || e.KeyModifiers != KeyModifiers.None) return;
        if (e.Key == Key.F11 || (e.Key == Key.Escape && WindowState == WindowState.FullScreen))
        {
            if (WindowState == WindowState.FullScreen)
                WindowState = _beforeFullScreen;
            else
            {
                _beforeFullScreen = WindowState;
                WindowState = WindowState.FullScreen;
            }
            e.Handled = true;
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        ConfirmDemoContent.Content = CommandConfirmDemo.CreateContent();
        KeySwitchDemoContent.Content = KeySwitchDemo.CreateContent();
        InitializeScopeLab();
        foreach (var knob in new[] { KnobSpeedDemo, KnobVoltageDemo, KnobDiscreteDemo })
        {
            knob.ValueRequested += (_, request) =>
            {
                var apply = KnobDemoAccept.IsChecked == true;
                KnobDemoLog.Text = $"{knob.Title}: {request.PreviousValue:G6} → {request.Value:G6} ({request.Origin}) / " +
                    (apply ? "HOST APPLIED" : "HOST DID NOT APPLY");
                if (apply) knob.Value = request.Value;
            };
        }
        KnobDemoPvUpdate.Click += (_, _) => KnobSpeedDemo.FeedbackValue =
            KnobSpeedDemo.FeedbackValue is double pv && pv < 95 ? pv + 5 : 20;
        KnobDemoPvQuality.Click += (_, _) => KnobSpeedDemo.FeedbackQuality =
            (SignalQuality)(((int)KnobSpeedDemo.FeedbackQuality + 1) % 4);
        KnobDemoSpQuality.Click += (_, _) => KnobSpeedDemo.ValueQuality =
            (SignalQuality)(((int)KnobSpeedDemo.ValueQuality + 1) % 4);
        KnobDemoInterlock.Click += (_, _) => KnobSpeedDemo.IsInterlocked = !KnobSpeedDemo.IsInterlocked;
        FeedbackDemoPosition.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                FeedbackDemoSlider.FeedbackValue = FeedbackDemoPosition.Value;
        };
        var commandCount = 0;
        CommitDemoSlider.ValueCommitted += (_, e) =>
            CommitDemoLog.Text = $"COMMITS {++commandCount} — {e.PreviousValue:0.0} → {e.Value:0.0} ({e.Origin})";
        CommitDemoExternal.Click += (_, _) => CommitDemoSlider.Value = 95;
        CommitDemoLock.Click += (_, _) => CommitDemoSlider.IsInterlocked = !CommitDemoSlider.IsInterlocked;
        CommitDemoFeedback.Click += (_, _) => CommitDemoSlider.FeedbackValue = CommitDemoSlider.Value;
        InitializePlantDiagram();
        InitializeLevelMeters();
        var tankThresholds = new TankThresholds(10, 20, 80, 90, 2);
        var demoTanks = new[] { TankCircular, TankVertical, TankHorizontal,
            TankCompactCircular, TankCompactVertical, TankCompactHorizontal };
        foreach (var tank in demoTanks)
            tank.Thresholds = tankThresholds;
        TankHighOnly.Thresholds = TankThresholds.CreateOptional(high: 80, highHigh: 90, hysteresis: 2);
        TankLowOnly.Thresholds = TankThresholds.CreateOptional(lowLow: 10, hysteresis: 2);
        TankNoLimits.Thresholds = TankThresholds.CreateOptional();
        TankDemoLevel.PropertyChanged += (_, e) =>
        {
            if (e.Property != RangeBase.ValueProperty) return;
            foreach (var tank in demoTanks)
                tank.Value = TankDemoLevel.Value;
        };

        _powerSeries = ProcessTrend.AddSeries(
            "POWER",
            "MWe",
            Color.Parse("#58D46C"));

        _pressureSeries = ProcessTrend.AddSeries(
            "PRESSURE",
            "MPa",
            Color.Parse("#57A8E8"));

        _frequencySeries = ProcessTrend.AddSeries(
            "FREQUENCY Δ",
            "Hz",
            Color.Parse("#E3C83B"));

        var dense = DenseTrend.AddSeries("DENSE", "%", Color.Parse("#58D46C"));
        for (var index = 0; index < 2000; index++)
        {
            var time = index < 1000 ? index * 0.01 : 35 + (index - 1000) * 0.01;
            var value = index == 413 ? 95 : index == 627 ? 5 : 50 + 4 * Math.Sin(time * 2);
            var quality = index switch
            {
                1250 => SignalQuality.Bad,
                1750 => SignalQuality.Unavailable,
                >= 1450 and <= 1550 => SignalQuality.Uncertain,
                _ => SignalQuality.Good
            };
            DenseTrend.AddSample(dense, time, value, quality);
        }

        foreach (var chart in new[] { WindowAutoTrend, HoldAutoTrend })
        {
            var trace = chart.AddSeries("LEVEL", "%", Color.Parse("#58D46C"));
            chart.AddSample(trace, 0, 1000);
            chart.AddSample(trace, 1, 50);
            _ = chart.GetEffectiveRange(); // establish the previously displayed range
            chart.AddSample(trace, 11, 48);
            chart.AddSample(trace, 12, 52);
            chart.AddSample(trace, 14, 50);
            _ = chart.GetEffectiveRange(); // first observation of contraction
        }

        PresentationTrend.AcquisitionTimeOrigin = new DateTimeOffset(2026, 12, 14, 23, 59, 50, TimeSpan.FromHours(1));
        var presentationColors = new[] { "#58D46C", "#57A8E8", "#E3C83B", "#C98BE6", "#D9B18A", "#7FD4D4", "#EC87A1", "#A8ADA8" };
        for (var channel = 0; channel < presentationColors.Length; channel++)
        {
            var trace = PresentationTrend.AddSeries(channel == 7 ? "OLD CHANNEL" : $"PROCESS {channel + 1}", "%", Color.Parse(presentationColors[channel]));
            if (channel == 7) { PresentationTrend.AddSample(trace, 0, 42); continue; }
            for (var i = 0; i <= 20; i++)
            {
                var time = 10 + i * .5;
                var value = channel == 0 ? 50 + 85 * Math.Sin(i * .35) : 14 + channel * 9 + 3 * Math.Sin(i * .25 + channel);
                PresentationTrend.AddSample(trace, time, value);
            }
        }

        _levelSeries = Recorder.AddSeries(
            "DRUM LEVEL",
            "%",
            Color.Parse("#2D6F3F"));

        _valveSeries = Recorder.AddSeries(
            "VALVE POSITION",
            "%",
            Color.Parse("#8C4D2C"));

        InitializeM4ReferenceRecorder();
        InitializeBatchReferenceRecorder();
        InitializeAxisRecorders();
        InitializeStateTimelines();
        InitializePermissives();
        InitializeCounters();
        InitializeAnalysisCharts();
        InitializePidFaceplates();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };

        _timer.Tick += OnSimulationTick;
        _timer.Start();

        AddSimulationSamples();
    }

    private void InitializeM4ReferenceRecorder()
    {
        var reference = M4ReferenceRecorder.AddSeries("REFERENCE", "%", Color.Parse("#2D6F3F"));
        var samples = new MicrosecondSignalSample[10_000];
        for (var index = 0; index < samples.Length; index++)
        {
            var value = index switch { 2517 => 95.0, 7523 => 5.0, _ => 50.0 };
            var quality = index is >= 6000 and < 6400 ? SignalQuality.Bad
                : index is >= 4000 and < 4500 ? SignalQuality.Uncertain : SignalQuality.Good;
            samples[index] = new(index * 1000L, value, quality);
        }
        var result = M4ReferenceRecorder.AddSamplesMicroseconds(reference, samples);
        if (!result.IsAccepted) throw new InvalidOperationException($"M4 demo batch rejected: {result}");
        M4ReferenceRecorder.IsRunning = false;
    }

    private void InitializeBatchReferenceRecorder()
    {
        BatchReferenceRecorder.MaximumGapSeconds = 0.5;
        var series = BatchReferenceRecorder.AddSeries("BATCH", "%", Color.Parse("#2D6F3F"));
        var first = Enumerable.Range(0, 40).Select(i =>
            new MicrosecondSignalSample(i * 100_000L, 30 + i % 10)).ToArray();
        var second = Enumerable.Range(0, 40).Select(i =>
            new MicrosecondSignalSample(6_000_000L + i * 100_000L,
                i == 15 ? double.NaN : 65 + i % 10,
                i == 15 ? SignalQuality.Unavailable : SignalQuality.Good)).ToArray();
        var a = BatchReferenceRecorder.AddSamplesMicroseconds(series, first);
        var b = BatchReferenceRecorder.AddSamplesMicroseconds(series, second, allowNonFiniteDropouts: true);
        if (!a.IsAccepted || !b.IsAccepted || b.EvictedCount != 10)
            throw new InvalidOperationException("Batch recorder demo contract failed.");
        BatchReferenceRecorder.IsRunning = false;
    }

    private void InitializeAxisRecorders()
    {
        var a = WindowScaleRecorder.AddSeries("FEED", "bar", Color.Parse("#2D6F3F"));
        var b = WindowScaleRecorder.AddSeries("RETURN", "bar", Color.Parse("#8C4D2C"));
        var hidden = WindowScaleRecorder.AddSeries("HIDDEN", "bar", Colors.Blue);
        var first = new SignalSample[201];
        var second = new SignalSample[201];
        for (var i = 0; i < first.Length; i++)
        {
            var t = i / 10.0;
            first[i] = new(t, i == 30 ? 1000 : 42 + Math.Sin(t * 2) * 2, SignalQuality.Good);
            second[i] = new(t, 38 + Math.Cos(t) * 2,
                i is >= 130 and <= 140 ? SignalQuality.Uncertain : SignalQuality.Good);
        }
        if (!WindowScaleRecorder.AddSamples(a, first).IsAccepted ||
            !WindowScaleRecorder.AddSamples(b, second).IsAccepted ||
            !WindowScaleRecorder.AddSample(hidden, 20, 2000))
            throw new InvalidOperationException("Window autoscale demo contract failed.");
        WindowScaleRecorder.SetSeriesVisibility(hidden.Name, false);
        WindowScaleRecorder.IsRunning = false;

        var channel = AbsoluteAxisRecorder.AddSeries("REFERENCE", "%", Color.Parse("#2D6F3F"));
        var samples = Enumerable.Range(0, 101).Select(i =>
            new SignalSample(100 + i / 10.0, 50 + 25 * Math.Sin(i / 10.0), SignalQuality.Good)).ToArray();
        if (!AbsoluteAxisRecorder.AddSamples(channel, samples).IsAccepted)
            throw new InvalidOperationException("Acquisition axis demo contract failed.");
        AbsoluteAxisRecorder.IsRunning = false;
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        _timer.Tick -= OnSimulationTick;
        base.OnClosed(e);
    }

    private SignalQuality CurrentQuality =>
        _qualityIndex switch
        {
            1 => SignalQuality.Uncertain,
            2 => SignalQuality.Bad,
            3 => SignalQuality.Unavailable,
            _ => SignalQuality.Good
        };

    private void OnSimulationTick(
        object? sender,
        EventArgs e)
    {
        _simulationTime += 0.1;
        _timerTicks++;
        AddSimulationSamples();
    }

    private void AddSimulationSamples()
    {
        var quality = CurrentQuality;

        var power =
            5.0 +
            (0.55 * Math.Sin(_simulationTime * 0.32)) +
            (0.08 * Math.Sin(_simulationTime * 1.7));

        var pressure =
            6.8 +
            (0.25 * Math.Sin(
                (_simulationTime * 0.21) + 0.9));

        var frequencyDeviation =
            5.0 +
            (0.35 * Math.Sin(
                (_simulationTime * 0.75) + 1.5));

        ProcessTrend.AddSample(
            _powerSeries,
            _simulationTime,
            power,
            quality);

        ProcessTrend.AddSample(
            _pressureSeries,
            _simulationTime,
            pressure,
            quality == SignalQuality.Bad
                ? SignalQuality.Uncertain
                : quality);

        ProcessTrend.AddSample(
            _frequencySeries,
            _simulationTime,
            frequencyDeviation,
            SignalQuality.Good);

        Recorder.AddSample(
            _levelSeries,
            _simulationTime,
            52.0 +
            (8.0 * Math.Sin(_simulationTime * 0.18)),
            quality);

        Recorder.AddSample(
            _valveSeries,
            _simulationTime,
            48.0 +
            (12.0 * Math.Sin(
                (_simulationTime * 0.24) + 1.1)),
            SignalQuality.Good);

        for (var index = 0;
             index < _scopeSamples.Length;
             index++)
        {
            var phase =
                index /
                (double)(_scopeSamples.Length - 1);

            _scopeSamples[index] =
                (0.72 * Math.Sin(
                    (phase * Math.PI * 6.0) +
                    _simulationTime)) +
                (0.12 * Math.Sin(
                    (phase * Math.PI * 18.0) -
                    _simulationTime));
        }

        Scope.SetSamples(_scopeSamples);
        Scope.Quality = quality;
    }

    private void OnApplyInterlock(
        object? sender,
        RoutedEventArgs e)
    {
        SetInterlockState(true);

        ControlInterlock.IsInterlocked = true;
        ControlInterlock.SatisfiedPermissiveCount = 2;
        ControlInterlock.RequiredPermissiveCount = 4;
        ControlInterlock.Reason =
            "SYNCHRONISM AND PROTECTION PERMISSIVES NOT SATISFIED";
    }

    private void OnClearInterlock(
        object? sender,
        RoutedEventArgs e)
    {
        SetInterlockState(false);

        ControlInterlock.IsInterlocked = false;
        ControlInterlock.SatisfiedPermissiveCount = 4;
        ControlInterlock.RequiredPermissiveCount = 4;
        ControlInterlock.Reason =
            "ALL REQUIRED PERMISSIVES SATISFIED";
    }

    private void SetInterlockState(bool isInterlocked)
    {
        StartPushButton.IsInterlocked = isInterlocked;
        FeedwaterSlider.IsInterlocked = isInterlocked;
        ValveSlider.IsInterlocked = isInterlocked;
        LoadKnob.IsInterlocked = isInterlocked;
        ModeSelector.IsInterlocked = isInterlocked;
        BreakerSwitch.IsInterlocked = isInterlocked;
        PumpSwitch.IsInterlocked = isInterlocked;
        SpeedTrimSwitch.IsInterlocked = isInterlocked;
    }

    private void OnToggleRun(
        object? sender,
        RoutedEventArgs e)
    {
        Recorder.IsRunning = !Recorder.IsRunning;

        TrendStatusDisplay.Text = Recorder.IsRunning
            ? "STRIP-CHART RECORDER RUNNING"
            : "STRIP-CHART RECORDER PAUSED";

        TrendStatusDisplay.LedColor = Recorder.IsRunning
            ? LedDisplayColor.Green
            : LedDisplayColor.Amber;
    }

    private void OnCycleQuality(
        object? sender,
        RoutedEventArgs e)
    {
        _qualityIndex = (_qualityIndex + 1) % 4;
        var quality = CurrentQuality;

        PowerQuality.Quality = quality;
        PressureQuality.Quality =
            quality == SignalQuality.Bad
                ? SignalQuality.Uncertain
                : quality;

        FrequencyQuality.Quality = SignalQuality.Good;
        Scope.Quality = quality;

        TrendStatusDisplay.Text =
            string.Concat(
                "POWER SIGNAL QUALITY: ",
                quality.ToString().ToUpperInvariant());

        TrendStatusDisplay.LedColor = quality switch
        {
            SignalQuality.Good => LedDisplayColor.Green,
            SignalQuality.Uncertain => LedDisplayColor.Amber,
            SignalQuality.Bad => LedDisplayColor.Red,
            _ => LedDisplayColor.Blue
        };
    }

    private void OnCursorLeft(
        object? sender,
        RoutedEventArgs e)
    {
        ProcessTrend.CursorFraction =
            Math.Max(
                0,
                ProcessTrend.CursorFraction - 0.05);
    }

    private void OnCursorRight(
        object? sender,
        RoutedEventArgs e)
    {
        ProcessTrend.CursorFraction =
            Math.Min(
                1,
                ProcessTrend.CursorFraction + 0.05);
    }

    private void OnClearHistory(
        object? sender,
        RoutedEventArgs e)
    {
        ProcessTrend.ClearSamples();
        Recorder.ClearSamples();
        Scope.ClearSamples();

        TrendStatusDisplay.Text =
            "ALL SIGNAL HISTORY CLEARED";

        TrendStatusDisplay.LedColor =
            LedDisplayColor.Red;
    }

    private void OnRaiseAlarms(
        object? sender,
        RoutedEventArgs e)
    {
        AlarmPanel.Activate("STEAM_LOW");
        AlarmPanel.Activate("VACUUM_LOW");
        AlarmPanel.Activate("PUMP_TRIP");
        AlarmPanel.Activate("FEED_LOW");
        AlarmPanel.Activate("GRID_DEVIATION");
        AlarmPanel.Activate("OIL_PRESSURE");

        var pending = AlarmPanel.UnacknowledgedCount;
        UpdateAlarmStatus(
            pending > 0 ? $"ACK REQUIRED — {pending} ALARM INDICATORS" : "ACTIVE ALARMS ALREADY ACKNOWLEDGED",
            pending > 0 ? LedDisplayColor.Red : LedDisplayColor.Amber);
    }

    private void OnAcknowledgeAll(
        object? sender,
        RoutedEventArgs e)
    {
        var count = AlarmPanel.AcknowledgeAll();

        UpdateAlarmStatus(
            count > 0
                ? $"ACKNOWLEDGED {count} ALARM INDICATORS"
                : "NO ALARMS TO ACKNOWLEDGE",
            AlarmPanel.LatchedAlarmCount > 0
                ? LedDisplayColor.Amber
                : LedDisplayColor.Green);
    }

    private void OnClearConditions(
        object? sender,
        RoutedEventArgs e)
    {
        var count = AlarmPanel.ClearAllConditions();

        UpdateAlarmStatus(
            count > 0
                ? $"CONDITIONS RETURNED — {AlarmPanel.LatchedAlarmCount} LATCHED"
                : "NO ACTIVE CONDITIONS",
            AlarmPanel.LatchedAlarmCount > 0
                ? LedDisplayColor.Amber
                : LedDisplayColor.Green);
    }

    private void OnResetAll(
        object? sender,
        RoutedEventArgs e)
    {
        var count = AlarmPanel.ResetAll();

        UpdateAlarmStatus(
            count > 0
                ? $"RESET {count} LATCHED ALARMS"
                : "RESET NOT PERMITTED OR NOTHING LATCHED",
            AlarmPanel.LatchedAlarmCount == 0
                ? LedDisplayColor.Green
                : LedDisplayColor.Red);
    }

    private void UpdateAlarmStatus(
        string text,
        LedDisplayColor color)
    {
        AlarmStatusDisplay.Text = text;
        AlarmStatusDisplay.LedColor = color;
    }
}
