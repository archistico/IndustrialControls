using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Exact host-fed totalizer, partial counter or hour meter. Never accumulates or resets values internally.</summary>
public sealed class CounterDisplay : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<CounterDisplay, string>(nameof(Title), "COUNTER");
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<CounterDisplay, string>(nameof(Unit), "");
    public static readonly StyledProperty<CounterSnapshot> DataProperty = AvaloniaProperty.Register<CounterDisplay, CounterSnapshot>(nameof(Data), CounterSnapshot.Empty, validate: v => v is not null);
    public static readonly StyledProperty<CounterChannel> ChannelProperty = AvaloniaProperty.Register<CounterDisplay, CounterChannel>(nameof(Channel), CounterChannel.Total, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<CounterPresentation> PresentationProperty = AvaloniaProperty.Register<CounterDisplay, CounterPresentation>(nameof(Presentation), CounterPresentation.Drums, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<CounterDisplay, int>(nameof(Digits), 7, validate: v => v is >= 1 and <= 16);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<CounterDisplay, int>(nameof(DecimalPlaces), 0, validate: v => v is >= 0 and <= 15);
    public static readonly StyledProperty<bool> ShowLeadingZerosProperty = AvaloniaProperty.Register<CounterDisplay, bool>(nameof(ShowLeadingZeros), true);
    public static readonly StyledProperty<LedDisplayColor> LedColorProperty = AvaloniaProperty.Register<CounterDisplay, LedDisplayColor>(nameof(LedColor), LedDisplayColor.Green, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<bool> IsResetEnabledProperty = AvaloniaProperty.Register<CounterDisplay, bool>(nameof(IsResetEnabled));
    public static readonly StyledProperty<bool> IsResetAuthorizedProperty = AvaloniaProperty.Register<CounterDisplay, bool>(nameof(IsResetAuthorized));
    public static readonly DirectProperty<CounterDisplay, CounterDisplayState> StateProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, CounterDisplayState>(nameof(State), c => c.State);
    public static readonly DirectProperty<CounterDisplay, string> DisplayTextProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, string>(nameof(DisplayText), c => c.DisplayText);
    public static readonly DirectProperty<CounterDisplay, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, string>(nameof(StatusText), c => c.StatusText);
    public static readonly DirectProperty<CounterDisplay, bool> ShowDrumsProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, bool>(nameof(ShowDrums), c => c.ShowDrums);
    public static readonly DirectProperty<CounterDisplay, bool> ShowSegmentsProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, bool>(nameof(ShowSegments), c => c.ShowSegments);
    public static readonly DirectProperty<CounterDisplay, bool> ShowStatusProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, bool>(nameof(ShowStatus), c => c.ShowStatus);
    public static readonly DirectProperty<CounterDisplay, bool> ShowResetProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, bool>(nameof(ShowReset), c => c.ShowReset);
    public static readonly DirectProperty<CounterDisplay, bool> CanRequestResetProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, bool>(nameof(CanRequestReset), c => c.CanRequestReset);
    public static readonly DirectProperty<CounterDisplay, IBrush> LedBrushProperty = AvaloniaProperty.RegisterDirect<CounterDisplay, IBrush>(nameof(LedBrush), c => c.LedBrush);

    private CounterDisplayState _state;
    private string _displayText = "", _statusText = "";
    private bool _showDrums, _showSegments, _showStatus, _showReset, _canRequestReset, _requesting;
    private IBrush _ledBrush = Brushes.Green;
    private Color? _ledColor;
    private EventHandler<CounterResetRequestedEventArgs>? _resetRequested;
    private Button? _reset;

    static CounterDisplay()
    {
        TitleProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        UnitProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        DataProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        ChannelProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        PresentationProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        DigitsProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        DecimalPlacesProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        ShowLeadingZerosProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        LedColorProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        IsResetEnabledProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        IsResetAuthorizedProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<CounterDisplay>((c, _) => c.Refresh());
    }
    public CounterDisplay() { Focusable = false; Refresh(); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public CounterSnapshot Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public CounterChannel Channel { get => GetValue(ChannelProperty); set => SetValue(ChannelProperty, value); }
    public CounterPresentation Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public bool ShowLeadingZeros { get => GetValue(ShowLeadingZerosProperty); set => SetValue(ShowLeadingZerosProperty, value); }
    public LedDisplayColor LedColor { get => GetValue(LedColorProperty); set => SetValue(LedColorProperty, value); }
    public bool IsResetEnabled { get => GetValue(IsResetEnabledProperty); set => SetValue(IsResetEnabledProperty, value); }
    public bool IsResetAuthorized { get => GetValue(IsResetAuthorizedProperty); set => SetValue(IsResetAuthorizedProperty, value); }
    public CounterDisplayState State => _state;
    public string DisplayText => _displayText;
    public string StatusText => _statusText;
    public bool ShowDrums => _showDrums;
    public bool ShowSegments => _showSegments;
    public bool ShowStatus => _showStatus;
    public bool ShowReset => _showReset;
    public bool CanRequestReset => _canRequestReset;
    public IBrush LedBrush => _ledBrush;
    public event EventHandler<CounterResetRequestedEventArgs>? ResetRequested
    {
        add { _resetRequested += value; Refresh(); }
        remove { _resetRequested -= value; Refresh(); }
    }

    private bool IsResetAllowed() => _resetRequested is not null && IsEffectivelyEnabled && IsResetEnabled && IsResetAuthorized &&
        Channel == CounterChannel.Partial && Data.Partial.Quality == SignalQuality.Good && Data.Partial.Value is >= 0m;

    /// <summary>Emit a partial reset request without modifying Data. True means dispatched, not accepted or confirmed.</summary>
    public bool TryRequestReset()
    {
        var handler = _resetRequested;
        if (_requesting || !IsResetAllowed() || handler is null) return false;
        _requesting = true;
        try { handler(this, new CounterResetRequestedEventArgs(Data)); return true; }
        finally { _requesting = false; }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_reset is not null) _reset.Click -= ResetClicked;
        base.OnApplyTemplate(e);
        _reset = e.NameScope.Find("PART_Reset") as Button;
        if (_reset is not null) _reset.Click += ResetClicked;
    }
    private void ResetClicked(object? sender, RoutedEventArgs e) { TryRequestReset(); e.Handled = true; }

    private void Refresh()
    {
        var reading = Channel == CounterChannel.Total ? Data.Total : Data.Partial;
        var frame = CounterDisplayModel.Format(reading, Digits, DecimalPlaces, ShowLeadingZeros);
        var numeric = frame.State == CounterDisplayState.Numeric;
        var channel = Channel == CounterChannel.Total ? ReadoutStrings.Text("Counter.Channel.Total") : ReadoutStrings.Text("Counter.Channel.Partial");
        var status = channel + (" / " + (numeric ? ReadoutStrings.Text("Counter.State.Numeric") : frame.Text));
        SetAndRaise(StateProperty, ref _state, frame.State);
        SetAndRaise(DisplayTextProperty, ref _displayText, frame.Text);
        SetAndRaise(StatusTextProperty, ref _statusText, status);
        SetAndRaise(ShowDrumsProperty, ref _showDrums, numeric && Presentation == CounterPresentation.Drums);
        SetAndRaise(ShowSegmentsProperty, ref _showSegments, numeric && Presentation == CounterPresentation.SevenSegment);
        SetAndRaise(ShowStatusProperty, ref _showStatus, !numeric);
        SetAndRaise(ShowResetProperty, ref _showReset, Channel == CounterChannel.Partial && IsResetEnabled);
        SetAndRaise(CanRequestResetProperty, ref _canRequestReset, IsResetAllowed());
        var color = Color.Parse(LedColor switch { LedDisplayColor.Green => "#58D46C", LedDisplayColor.Amber => "#FFB238", LedDisplayColor.Blue => "#57A8E8", LedDisplayColor.White => "#F1F1DF", _ => "#F14C4C" });
        if (_ledColor != color)
        {
            _ledColor = color;
            SetAndRaise(LedBrushProperty, ref _ledBrush, new SolidColorBrush(color));
        }
        IndustrialAutomationMetadata.Apply(this, Title, $"{status}; {frame.Text} {Unit}; quality {reading.Quality}; partial reset request {(IsResetAllowed() ? "enabled" : "not enabled")}", "CounterDisplay");
    }
}
