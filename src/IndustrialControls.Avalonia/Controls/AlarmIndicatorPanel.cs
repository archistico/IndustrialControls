using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Pannello industriale per matrici di indicatori di allarme retroilluminati.
/// </summary>
public sealed class AlarmIndicatorPanel : TemplatedControl
{
    public static readonly StyledProperty<bool> IsCompactProperty =
        BacklitAlarmIndicator.IsCompactProperty.AddOwner<AlarmIndicatorPanel>();

    /// <summary>Use compact square alarm windows.</summary>
    public bool IsCompact
    {
        get => GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, string>(
            nameof(Title),
            "ALARM INDICATOR PANEL");

    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, int>(
            nameof(Columns),
            3,
            validate: value => value is >= 1 and <= 8);

    public static readonly StyledProperty<double> HorizontalGapProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, double>(
            nameof(HorizontalGap),
            10.0,
            validate: value => value is >= 0 and <= 100);

    public static readonly StyledProperty<double> VerticalGapProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, double>(
            nameof(VerticalGap),
            10.0,
            validate: value => value is >= 0 and <= 100);

    public static readonly StyledProperty<Thickness> PanelPaddingProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, Thickness>(
            nameof(PanelPadding),
            new Thickness(14));

    public static readonly StyledProperty<bool> ShowFastenersProperty =
        AvaloniaProperty.Register<AlarmIndicatorPanel, bool>(
            nameof(ShowFasteners),
            true);

    public static readonly DirectProperty<
        AlarmIndicatorPanel,
        ObservableCollection<BacklitAlarmIndicator>> IndicatorsProperty =
        AvaloniaProperty.RegisterDirect<
            AlarmIndicatorPanel,
            ObservableCollection<BacklitAlarmIndicator>>(
                nameof(Indicators),
                control => control.Indicators);

    public static readonly DirectProperty<AlarmIndicatorPanel, int> ActiveConditionCountProperty =
        AvaloniaProperty.RegisterDirect<AlarmIndicatorPanel, int>(
            nameof(ActiveConditionCount),
            control => control.ActiveConditionCount);

    public static readonly DirectProperty<AlarmIndicatorPanel, int> LatchedAlarmCountProperty =
        AvaloniaProperty.RegisterDirect<AlarmIndicatorPanel, int>(
            nameof(LatchedAlarmCount),
            control => control.LatchedAlarmCount);

    public static readonly DirectProperty<AlarmIndicatorPanel, int> UnacknowledgedCountProperty =
        AvaloniaProperty.RegisterDirect<AlarmIndicatorPanel, int>(
            nameof(UnacknowledgedCount),
            control => control.UnacknowledgedCount);

    private readonly HashSet<BacklitAlarmIndicator> _trackedIndicators = new();

    private int _activeConditionCount;
    private int _latchedAlarmCount;
    private int _unacknowledgedCount;

    public AlarmIndicatorPanel()
    {
        Indicators =
            new ObservableCollection<BacklitAlarmIndicator>();

        Indicators.CollectionChanged +=
            OnIndicatorsCollectionChanged;

        RefreshCounts();
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double HorizontalGap
    {
        get => GetValue(HorizontalGapProperty);
        set => SetValue(HorizontalGapProperty, value);
    }

    public double VerticalGap
    {
        get => GetValue(VerticalGapProperty);
        set => SetValue(VerticalGapProperty, value);
    }

    public Thickness PanelPadding
    {
        get => GetValue(PanelPaddingProperty);
        set => SetValue(PanelPaddingProperty, value);
    }

    public bool ShowFasteners
    {
        get => GetValue(ShowFastenersProperty);
        set => SetValue(ShowFastenersProperty, value);
    }

    /// <summary>
    /// Raccolta logica degli indicatori.
    /// </summary>
    public ObservableCollection<BacklitAlarmIndicator> Indicators { get; }

    public int ActiveConditionCount
    {
        get => _activeConditionCount;
        private set => SetAndRaise(
            ActiveConditionCountProperty,
            ref _activeConditionCount,
            value);
    }

    public int LatchedAlarmCount
    {
        get => _latchedAlarmCount;
        private set => SetAndRaise(
            LatchedAlarmCountProperty,
            ref _latchedAlarmCount,
            value);
    }

    public int UnacknowledgedCount
    {
        get => _unacknowledgedCount;
        private set => SetAndRaise(
            UnacknowledgedCountProperty,
            ref _unacknowledgedCount,
            value);
    }

    /// <summary>Host/simulation operation: raises a process condition by ID.</summary>
    /// <remarks>Not an operator acknowledgement or a process command.</remarks>
    public bool Activate(string alarmId)
    {
        var indicator = Indicators.FirstOrDefault(item =>
            string.Equals(
                item.AlarmId,
                alarmId,
                StringComparison.OrdinalIgnoreCase));

        if (indicator is null || indicator.HostSnapshot is not null)
        {
            return false;
        }

        indicator.Activate();
        return true;
    }

    /// <summary>Counts local acknowledgements and requests sent to the host.</summary>
    public int AcknowledgeAll() => ApplyToCurrentIndicators(static indicator => indicator.Acknowledge());

    private int ApplyToCurrentIndicators(Func<BacklitAlarmIndicator, bool> apply)
    {
        var count = 0;
        // A synchronous host callback can replace a later occurrence or remove a row.
        var targets = Indicators.Select(i => (Indicator: i, Snapshot: i.HostSnapshot)).ToArray();
        foreach (var (indicator, snapshot) in targets)
        {
            if (_trackedIndicators.Contains(indicator) && ReferenceEquals(snapshot, indicator.HostSnapshot) &&
                apply(indicator))
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Host/simulation operation: reports all active process conditions returned.</summary>
    /// <remarks>Call only when the host has established the conditions are clear, or in a simulation.
    /// This method changes local condition values; it does not request or verify a field action.
    /// Do not bind it to an ordinary operator ACK or RESET command. Prefer host condition updates
    /// for bound live indicators. Returns the number of active conditions processed.</remarks>
    public int ClearAllConditions()
    {
        var count = 0;

        foreach (var indicator in Indicators)
        {
            if (indicator.HostSnapshot is not null || !indicator.IsConditionActive)
            {
                continue;
            }

            indicator.ClearCondition();
            count++;
        }

        return count;
    }

    /// <summary>Counts local resets and requests sent to the host. Active conditions are preserved.</summary>
    public int ResetAll() => ApplyToCurrentIndicators(static indicator => indicator.Reset());

    private void OnIndicatorsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            RebuildIndicatorSubscriptions();
            RefreshCounts();
            return;
        }

        if (e.OldItems is not null)
        {
            foreach (var item in e.OldItems)
            {
                if (item is BacklitAlarmIndicator indicator &&
                    !Indicators.Contains(indicator))
                {
                    UntrackIndicator(indicator);
                }
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var item in e.NewItems)
            {
                if (item is BacklitAlarmIndicator indicator)
                {
                    TrackIndicator(indicator);
                }
            }
        }

        RefreshCounts();
    }

    private void RebuildIndicatorSubscriptions()
    {
        foreach (var indicator in _trackedIndicators)
        {
            indicator.PropertyChanged -=
                OnIndicatorPropertyChanged;
        }

        _trackedIndicators.Clear();

        foreach (var indicator in Indicators)
        {
            TrackIndicator(indicator);
        }
    }

    private void TrackIndicator(
        BacklitAlarmIndicator indicator)
    {
        if (!_trackedIndicators.Add(indicator))
        {
            return;
        }

        indicator.PropertyChanged +=
            OnIndicatorPropertyChanged;
    }

    private void UntrackIndicator(
        BacklitAlarmIndicator indicator)
    {
        if (!_trackedIndicators.Remove(indicator))
        {
            return;
        }

        indicator.PropertyChanged -=
            OnIndicatorPropertyChanged;
    }

    private void OnIndicatorPropertyChanged(
        object? sender,
        AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property ==
                BacklitAlarmIndicator.IsConditionActiveProperty ||
            e.Property ==
                BacklitAlarmIndicator.HasLatchedAlarmProperty ||
            e.Property ==
                BacklitAlarmIndicator.IsAcknowledgedProperty)
        {
            RefreshCounts();
        }
    }

    private void RefreshCounts()
    {
        ActiveConditionCount = Indicators.Count(
            indicator =>
                indicator.IsConditionActive);

        LatchedAlarmCount = Indicators.Count(
            indicator =>
                indicator.HasLatchedAlarm);

        UnacknowledgedCount = Indicators.Count(
            indicator =>
                (indicator.IsConditionActive ||
                 indicator.HasLatchedAlarm) &&
                !indicator.IsAcknowledged);
    }
}
