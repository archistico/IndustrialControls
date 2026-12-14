using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia.Threading;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>One deadline scheduler per owning dispatcher; no native timer runs when idle.</summary>
internal sealed class SharedDispatcherClock
{
    private static readonly ConditionalWeakTable<Dispatcher, SharedDispatcherClock> Clocks = new();
    private readonly Dispatcher _dispatcher;
    private readonly Func<long> _nowTicks;
    private readonly DispatcherTimer? _driver;
    private readonly HashSet<SharedControlTimer> _active = new();
    private readonly List<SharedControlTimer> _snapshot = new();
    private bool _pulsing;
    private long _pulseTime;
    private long? _scheduledDeadline;

    private SharedDispatcherClock(Dispatcher dispatcher)
        : this(dispatcher, MonotonicSource(), true) { }

    // Manual clock used by deterministic tests; no OS timer is created in that case.
    internal SharedDispatcherClock(Dispatcher dispatcher, Func<long> nowTicks, bool useDriver = false)
    {
        _dispatcher = dispatcher;
        _nowTicks = nowTicks;
        if (useDriver)
        {
            _driver = new DispatcherTimer(DispatcherPriority.Background, dispatcher);
            _driver.Tick += (_, _) => Pulse();
        }
    }

    internal static SharedDispatcherClock For(Dispatcher dispatcher) =>
        Clocks.GetValue(dispatcher, static d => new SharedDispatcherClock(d));

    private static Func<long> MonotonicSource()
    {
        var origin = Stopwatch.GetTimestamp();
        return () => Stopwatch.GetElapsedTime(origin).Ticks;
    }

    internal long NowTicks => _pulsing ? _pulseTime : _nowTicks();
    internal int ActiveCount => _active.Count;
    internal bool IsDriverRunning => _driver?.IsEnabled == true;

    internal void Register(SharedControlTimer timer)
    {
        _dispatcher.VerifyAccess();
        timer.SetNextDeadline(NowTicks);
        _active.Add(timer);
        RefreshDriver();
    }

    internal void Unregister(SharedControlTimer timer)
    {
        _dispatcher.VerifyAccess();
        _active.Remove(timer);
        RefreshDriver();
    }

    internal void Pulse()
    {
        _dispatcher.VerifyAccess();
        if (_pulsing) return;
        _driver?.Stop();
        _scheduledDeadline = null;
        _pulseTime = _nowTicks();
        _pulsing = true;
        try
        {
            // Callbacks can detach, stop, restart, or change another subscription.
            // A stable snapshot avoids enumerator corruption. Recheck registration and due time.
            _snapshot.AddRange(_active);
            foreach (var timer in _snapshot)
            {
                if (!_active.Contains(timer) || timer.DueTicks > _pulseTime) continue;
                timer.SetNextDeadline(_pulseTime);
                timer.RaiseTick();
            }
        }
        finally
        {
            _snapshot.Clear();
            _pulsing = false;
            RefreshDriver();
        }
    }

    private void RefreshDriver()
    {
        if (_pulsing || _driver is null) return;
        if (_active.Count == 0)
        {
            _driver.Stop();
            _scheduledDeadline = null;
            return;
        }
        var next = long.MaxValue;
        foreach (var timer in _active) next = Math.Min(next, timer.DueTicks);
        if (_driver.IsEnabled && _scheduledDeadline == next) return;
        // Round up to milliseconds: a sub-millisecond remainder must not spin the dispatcher.
        var milliseconds = Math.Max(1, Math.Ceiling((next - NowTicks) / (double)TimeSpan.TicksPerMillisecond));
        _driver.Stop();
        _driver.Interval = TimeSpan.FromMilliseconds(milliseconds);
        _scheduledDeadline = next;
        _driver.Start();
    }
}

/// <summary>Logical timer owned by a control. Start/Stop manage registration, not a native timer.</summary>
internal sealed class SharedControlTimer
{
    private readonly Dispatcher _dispatcher;
    private readonly SharedDispatcherClock? _manualClock;
    private readonly bool _phaseAligned;
    private SharedDispatcherClock? _clock;
    private TimeSpan _interval = TimeSpan.FromMilliseconds(1);

    internal SharedControlTimer(Dispatcher dispatcher, bool phaseAligned = false, SharedDispatcherClock? manualClock = null)
    {
        _dispatcher = dispatcher;
        _phaseAligned = phaseAligned;
        _manualClock = manualClock;
    }

    internal event EventHandler? Tick;
    internal long DueTicks { get; private set; }
    internal bool PhaseOn => _clock is null || (_clock.NowTicks / _interval.Ticks & 1L) == 0;
    internal bool IsEnabled
    {
        get => _clock is not null;
        set { if (value) Start(); else Stop(); }
    }
    internal TimeSpan Interval
    {
        get => _interval;
        set
        {
            _dispatcher.VerifyAccess();
            if (value <= TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(value));
            if (_interval == value) return;
            _interval = value;
            _clock?.Register(this);
        }
    }

    internal void Start()
    {
        _dispatcher.VerifyAccess();
        if (_clock is not null) return;
        _clock = _manualClock ?? SharedDispatcherClock.For(_dispatcher);
        _clock.Register(this);
    }

    internal void Stop()
    {
        _dispatcher.VerifyAccess();
        var clock = _clock;
        _clock = null;
        clock?.Unregister(this);
    }

    internal void SetNextDeadline(long now)
    {
        // Blink groups share a common epoch; other timers retain their per-instance cadence.
        // A delayed dispatcher delivers at most one callback (no burst of missed ticks).
        DueTicks = _phaseAligned
            ? now + (_interval.Ticks - now % _interval.Ticks)
            : now + _interval.Ticks;
    }

    internal void RaiseTick() => Tick?.Invoke(this, EventArgs.Empty);
}
