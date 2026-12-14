using System.Globalization;
using Avalonia.Controls;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private long _scopeLabNextIndex;
    private double _scopeLabFrequencyHz = 25;
    private double _scopeLabSignalAmplitude = .8;
    private bool _scopeLabIsDc;
    private bool _scopeLabHasFaults;
    private const double ScopeLabRate = 1000;

    private static double ScopeLabNumber(ComboBox selection) =>
        double.Parse((string)((ComboBoxItem)selection.SelectedItem!).Content!, CultureInfo.InvariantCulture);

    private void InitializeScopeLab()
    {
        ScopeLabApply.Click += (_, _) => ResetScopeLab();
        ScopeLabArm.Click += (_, _) => { TimedScopeLab.Arm(); RefreshScopeLab(); };
        ScopeLabDisarm.Click += (_, _) => { TimedScopeLab.Disarm(); RefreshScopeLab(); };
        ScopeLabStep.Click += (_, _) => FeedScopeLab(40);
        ScopeLabBlock.Click += (_, _) => FeedScopeLab(600);
        ResetScopeLab();
        if (!TimedScopeLab.Arm()) throw new InvalidOperationException("Initial Single fixture not armed.");
        FeedScopeLab(201); // 25 Hz, 10 ms/div, 50% pretrigger: deterministic initial screenshot.
        if (TimedScopeLab.CaptureState != ScopeCaptureState.SingleHold)
            throw new InvalidOperationException("Initial Single fixture did not capture.");
    }

    private void ResetScopeLab()
    {
        _scopeLabNextIndex = 0;
        _scopeLabFrequencyHz = ScopeLabNumber(ScopeLabFrequency);
        _scopeLabSignalAmplitude = ScopeLabNumber(ScopeLabAmplitude);
        _scopeLabIsDc = ScopeLabDc.IsChecked == true;
        _scopeLabHasFaults = ScopeLabFaults.IsChecked == true;
        TimedScopeLab.TriggerMode = (ScopeTriggerMode)ScopeLabMode.SelectedIndex;
        TimedScopeLab.TriggerEdge = (ScopeTriggerEdge)ScopeLabEdge.SelectedIndex;
        TimedScopeLab.TimebaseMilliseconds = ScopeLabNumber(ScopeLabTimebase);
        TimedScopeLab.TriggerLevel = ScopeLabNumber(ScopeLabLevel);
        TimedScopeLab.PretriggerFraction = ScopeLabNumber(ScopeLabPre) / 100;
        TimedScopeLab.ConfigureTimedAcquisition(ScopeLabRate);
        TimedScopeLab.Title = FormattableString.Invariant($"{_scopeLabFrequencyHz:G} Hz / A={_scopeLabSignalAmplitude:G} / {( _scopeLabIsDc ? "DC" : "SINE")}");
        LegacyScopeLab.ClearSamples();
        RefreshScopeLab();
    }

    private void FeedScopeLab(int count)
    {
        var block = new List<ScopeSample>(count);
        for (var i = 0; i < count; i++)
        {
            var index = _scopeLabNextIndex++;
            var phase = index % 200;
            if (_scopeLabHasFaults && phase is >= 112 and <= 121) continue;
            var quality = !_scopeLabHasFaults ? SignalQuality.Good : phase switch
            {
                >= 130 and <= 139 => SignalQuality.Uncertain,
                >= 150 and <= 155 => SignalQuality.Bad,
                _ => SignalQuality.Good
            };
            var value = _scopeLabIsDc ? .2 : _scopeLabSignalAmplitude * Math.Sin(2 * Math.PI * _scopeLabFrequencyHz * index / ScopeLabRate);
            if (_scopeLabHasFaults && phase == 100) value = 2;
            block.Add(new ScopeSample(index, value, quality));
        }
        if (!TimedScopeLab.AddTimedSamples(block)) throw new InvalidOperationException("Scope lab input rejected.");
        // Legacy intentionally loses timing and quality; no fabricated sample is added for a missing index.
        LegacyScopeLab.SetSamples(TimedScopeLab.Samples);
        RefreshScopeLab();
    }

    private void RefreshScopeLab()
    {
        var frame = TimedScopeLab.CapturedFrame;
        ScopeLabStatus.Text = FormattableString.Invariant($"APPLIED: {TimedScopeLab.TriggerMode} / {TimedScopeLab.TriggerEdge} / {TimedScopeLab.TimebaseMilliseconds:G} ms/div / L={TimedScopeLab.TriggerLevel:G} / PRE={TimedScopeLab.PretriggerFraction:P0} | {TimedScopeLab.CaptureState} | RAW={TimedScopeLab.SampleCount}, NEXT={_scopeLabNextIndex}, LAST={TimedScopeLab.LastValue:F3}") +
            (frame is null ? " | FRAME: NONE" : FormattableString.Invariant($" | FRAME: {frame.TriggerIndex}+{frame.TriggerFraction:F3}, {frame.Samples.Count} samples, GAP={frame.HasGaps}, QUALITY ISSUES={frame.HasNonGoodQuality}"));
        ScopeLabArm.IsEnabled = ScopeLabDisarm.IsEnabled = TimedScopeLab.TriggerMode == ScopeTriggerMode.Single;
    }
}
