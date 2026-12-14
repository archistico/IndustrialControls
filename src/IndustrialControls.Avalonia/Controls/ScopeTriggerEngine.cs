namespace IndustrialControls.Avalonia.Controls;

internal readonly record struct ScopeTriggerSettings(
    ScopeAcquisitionMode Acquisition, ScopeTriggerMode Mode, ScopeTriggerEdge Edge,
    double Level, double Pretrigger, SignalQuality Quality, int Capacity,
    bool ValidTimebase, ScopeTimebase Timebase);

internal readonly record struct ScopeCrossing(long Index, double Fraction)
{
    internal static bool TryFind(ScopeSample previous, ScopeSample current, double level,
        ScopeTriggerEdge edge, out ScopeCrossing crossing)
    {
        crossing = default;
        if (current.Index - previous.Index != 1 || previous.Quality != SignalQuality.Good ||
            current.Quality != SignalQuality.Good || !double.IsFinite(level) ||
            !double.IsFinite(previous.Value) || !double.IsFinite(current.Value)) return false;
        var a = previous.Value;
        var b = current.Value;
        if (!(edge == ScopeTriggerEdge.Rising ? a < level && b >= level : a > level && b <= level))
            return false;
        var difference = b - a;
        // Normalize only on overflow, preserving precision for nearby finite endpoints.
        double alpha;
        if (double.IsFinite(difference)) alpha = (level - a) / difference;
        else
        {
            var scale = Math.Max(Math.Abs(a), Math.Abs(b));
            alpha = (level / scale - a / scale) / (b / scale - a / scale);
        }
        if (!double.IsFinite(alpha)) return false;
        crossing = new ScopeCrossing(previous.Index, Math.Clamp(alpha, 0, 1));
        return true;
    }
}

/// <summary>Dispatcher-owned state machine. Process once per accepted sample, after ring append, never on render.</summary>
internal sealed class ScopeTriggerEngine
{
    private ScopeSample? _previous;
    private ScopeCrossing? _candidate;
    private long? _timeoutOrigin;
    private bool _singleArmed;
    private bool _singleFrozen;
    private bool _freeRun;
    internal ScopeCaptureState State { get; private set; }
    internal ScopeTriggerFrame? Frame { get; private set; }

    internal void Reset(ScopeTriggerSettings settings, long? latest)
    {
        Frame = null;
        _singleArmed = false;
        _singleFrozen = false;
        ResetSearch(latest);
        State = IdleState(settings);
    }

    internal void QualityChanged(ScopeTriggerSettings settings, long? latest)
    {
        // A historical frame is retained, but a crossing cannot straddle a global quality transition.
        ResetSearch(latest);
        State = IdleState(settings);
    }

    internal bool Arm(ScopeTriggerSettings settings, long? latest)
    {
        if (settings.Acquisition != ScopeAcquisitionMode.Timed || settings.Mode != ScopeTriggerMode.Single)
            return false;
        _singleArmed = true;
        _singleFrozen = false;
        ResetSearch(latest);
        State = IdleState(settings);
        return true;
    }

    internal bool Disarm(ScopeTriggerSettings settings, long? latest)
    {
        if (settings.Acquisition != ScopeAcquisitionMode.Timed || settings.Mode != ScopeTriggerMode.Single)
            return false;
        _singleArmed = false;
        _singleFrozen = false;
        ResetSearch(latest);
        State = IdleState(settings);
        return true;
    }

    private void ResetSearch(long? latest)
    {
        _previous = null;
        _candidate = null;
        _timeoutOrigin = latest;
        _freeRun = false;
    }

    private static ScopeCaptureState? BlockingState(ScopeTriggerSettings s)
    {
        if (s.Acquisition != ScopeAcquisitionMode.Timed) return ScopeCaptureState.Legacy;
        if (!s.ValidTimebase || !double.IsFinite(1 / s.Timebase.SampleSpan) ||
            (s.Mode != ScopeTriggerMode.Roll && !double.IsFinite(s.Level)))
            return ScopeCaptureState.ConfigInvalid;
        if (s.Timebase.RequiredCapacity > s.Capacity) return ScopeCaptureState.BufferInsufficient;
        if (s.Mode == ScopeTriggerMode.Roll) return ScopeCaptureState.Roll;
        if (s.Quality != SignalQuality.Good) return ScopeCaptureState.QualityBlocked;
        return null;
    }

    private ScopeCaptureState IdleState(ScopeTriggerSettings s)
    {
        if (BlockingState(s) is { } blocked) return blocked;
        if (s.Mode == ScopeTriggerMode.Single && !_singleArmed)
            return _singleFrozen ? ScopeCaptureState.SingleHold : Frame is null ? ScopeCaptureState.Disarmed : ScopeCaptureState.Hold;
        if (_freeRun) return ScopeCaptureState.FreeRun;
        if (Frame is not null) return ScopeCaptureState.Hold;
        return s.Mode == ScopeTriggerMode.Auto ? ScopeCaptureState.Filling : ScopeCaptureState.Wait;
    }

    internal void Process(ScopeSample sample, ScopeRing<ScopeSample> ring, ScopeTriggerSettings s)
    {
        if (BlockingState(s) is { } blocked)
        {
            State = blocked;
            _previous = null;
            _candidate = null;
            return;
        }
        if (s.Mode == ScopeTriggerMode.Single && !_singleArmed)
        {
            State = IdleState(s);
            return;
        }
        var timeoutOrigin = _timeoutOrigin.GetValueOrDefault(sample.Index);
        _timeoutOrigin = timeoutOrigin;
        var previous = _previous;
        _previous = sample;
        if (_candidate is { } active)
        {
            Advance(active, sample, ring, s);
            return;
        }
        if (previous is { } prior && ScopeCrossing.TryFind(prior, sample, s.Level, s.Edge, out var crossing))
        {
            // Insufficient prehistory is a rejected crossing, never a partial synchronized capture.
            if (CoversStart(ring, crossing, s))
            {
                _candidate = crossing;
                _freeRun = false;
                Advance(crossing, sample, ring, s);
                return;
            }
        }
        if (s.Mode == ScopeTriggerMode.Auto && sample.Index - timeoutOrigin >= s.Timebase.SampleSpan)
        {
            // Switch to the live Roll window; no synchronized frame is claimed for a timeout.
            Frame = null;
            _freeRun = true;
        }
        State = IdleState(s);
    }

    private static double Start(ScopeCrossing c, ScopeTriggerSettings s) =>
        Math.Min(0, c.Fraction - s.Pretrigger * s.Timebase.SampleSpan);
    private static double End(ScopeCrossing c, ScopeTriggerSettings s) =>
        Math.Max(1, c.Fraction + (1 - s.Pretrigger) * s.Timebase.SampleSpan);
    private static bool CoversStart(ScopeRing<ScopeSample> ring, ScopeCrossing c, ScopeTriggerSettings s) =>
        ring[0].Index - c.Index <= Start(c, s);

    private void Advance(ScopeCrossing crossing, ScopeSample sample, ScopeRing<ScopeSample> ring, ScopeTriggerSettings s)
    {
        if (!CoversStart(ring, crossing, s))
        {
            _candidate = null;
            State = ScopeCaptureState.Incomplete;
            return;
        }
        var end = End(crossing, s);
        if (sample.Index - crossing.Index < end)
        {
            State = ScopeCaptureState.Capturing;
            return;
        }
        // Bracket both edges without synthesizing data. Binary search the ordered ring.
        var start = Start(crossing, s);
        var first = LowerBound(ring, crossing.Index, start);
        if (ring[first].Index - crossing.Index > start && first > 0) first--;
        var last = LowerBound(ring, crossing.Index, end);
        var samples = new ScopeSample[last - first + 1];
        for (var i = 0; i < samples.Length; i++) samples[i] = ring[first + i];
        Frame = new ScopeTriggerFrame(crossing, s, samples);
        _candidate = null;
        _timeoutOrigin = sample.Index;
        if (s.Mode == ScopeTriggerMode.Single)
        {
            _singleArmed = false;
            _singleFrozen = true;
            State = ScopeCaptureState.SingleHold;
        }
        else State = ScopeCaptureState.Triggered;
    }

    private static int LowerBound(ScopeRing<ScopeSample> ring, long reference, double offset)
    {
        var lo = 0;
        var hi = ring.Count;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (ring[mid].Index - reference < offset) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
