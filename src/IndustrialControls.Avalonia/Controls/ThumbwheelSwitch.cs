using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Maintained decimal selector with independently editable mechanical digits.</summary>
public sealed class ThumbwheelSwitch : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<ThumbwheelSwitch, string>(nameof(Title), "THUMBWHEEL SWITCH");
    public static readonly StyledProperty<decimal> ValueProperty = AvaloniaProperty.Register<ThumbwheelSwitch, decimal>(nameof(Value), 0m, defaultBindingMode: BindingMode.TwoWay);
    public static readonly StyledProperty<int> DigitsProperty = AvaloniaProperty.Register<ThumbwheelSwitch, int>(nameof(Digits), 4, validate: v => v is >= 1 and <= 9);
    public static readonly StyledProperty<int> DecimalPlacesProperty = AvaloniaProperty.Register<ThumbwheelSwitch, int>(nameof(DecimalPlaces), 1, validate: v => v is >= 0 and <= 8);
    public static readonly StyledProperty<bool> AllowNegativeProperty = AvaloniaProperty.Register<ThumbwheelSwitch, bool>(nameof(AllowNegative), false);
    public static readonly StyledProperty<decimal?> MinimumProperty = AvaloniaProperty.Register<ThumbwheelSwitch, decimal?>(nameof(Minimum), null);
    public static readonly StyledProperty<decimal?> MaximumProperty = AvaloniaProperty.Register<ThumbwheelSwitch, decimal?>(nameof(Maximum), null);
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<ThumbwheelSwitch, string>(nameof(Unit), "");
    public static readonly StyledProperty<ThumbwheelCommitMode> CommitModeProperty = AvaloniaProperty.Register<ThumbwheelSwitch, ThumbwheelCommitMode>(nameof(CommitMode), ThumbwheelCommitMode.Explicit, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<ThumbwheelSwitch, bool>(nameof(IsReadOnly), false);
    public static readonly StyledProperty<bool> IsInterlockedProperty = AvaloniaProperty.Register<ThumbwheelSwitch, bool>(nameof(IsInterlocked), false);
    public static readonly StyledProperty<string> InterlockReasonProperty = AvaloniaProperty.Register<ThumbwheelSwitch, string>(nameof(InterlockReason), "EDITING NOT PERMITTED");
    public static readonly DirectProperty<ThumbwheelSwitch, decimal> PendingValueProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, decimal>(nameof(PendingValue), c => c.PendingValue);
    private decimal _pendingValue = 0m;
    public static readonly DirectProperty<ThumbwheelSwitch, bool> IsDirtyProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, bool>(nameof(IsDirty), c => c.IsDirty);
    private bool _isDirty = false;
    public static readonly DirectProperty<ThumbwheelSwitch, bool> CanEditProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, bool>(nameof(CanEdit), c => c.CanEdit);
    private bool _canEdit = false;
    public static readonly DirectProperty<ThumbwheelSwitch, bool> CanCommitProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, bool>(nameof(CanCommit), c => c.CanCommit);
    private bool _canCommit = false;
    public static readonly DirectProperty<ThumbwheelSwitch, bool> CanCancelProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, bool>(nameof(CanCancel), c => c.CanCancel);
    private bool _canCancel = false;
    public static readonly DirectProperty<ThumbwheelSwitch, bool> IsExplicitProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, bool>(nameof(IsExplicit), c => c.IsExplicit);
    private bool _isExplicit = true;
    public static readonly DirectProperty<ThumbwheelSwitch, string> DisplayTextProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, string>(nameof(DisplayText), c => c.DisplayText);
    private string _displayText = "";
    public static readonly DirectProperty<ThumbwheelSwitch, string> CommittedTextProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, string>(nameof(CommittedText), c => c.CommittedText);
    private string _committedText = "";
    public static readonly DirectProperty<ThumbwheelSwitch, string> StatusTextProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, string>(nameof(StatusText), c => c.StatusText);
    private string _statusText = "";
    public static readonly DirectProperty<ThumbwheelSwitch, int> SelectedDigitProperty = AvaloniaProperty.RegisterDirect<ThumbwheelSwitch, int>(nameof(SelectedDigit), c => c.SelectedDigit);
    private int _selectedDigit = 0;
    private StackPanel? _wheels;
    private Button? _apply, _cancel, _sign;
    private TextBlock? _signText;
    private readonly List<DigitView> _views = new();
    private ThumbwheelDomain _domain;
    private bool _configurationValid, _representable, _committing;
    private long _pendingUnits;

    static ThumbwheelSwitch()
    {
        TitleProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Refresh());
        ValueProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        DigitsProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset(true));
        DecimalPlacesProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset(true));
        AllowNegativeProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset(true));
        MinimumProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        MaximumProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        UnitProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Refresh());
        CommitModeProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        IsReadOnlyProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        IsInterlockedProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
        InterlockReasonProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Refresh());
        IsEffectivelyEnabledProperty.Changed.AddClassHandler<ThumbwheelSwitch>((c, _) => c.Reset());
    }

    public ThumbwheelSwitch()
    {
        Focusable = true;
        ReadoutStrings.SetInterlockDefault(this, InterlockReasonProperty, "Operator.EditingNotPermitted");
        Reset();
    }

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public decimal Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public int Digits { get => GetValue(DigitsProperty); set => SetValue(DigitsProperty, value); }
    public int DecimalPlaces { get => GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
    public bool AllowNegative { get => GetValue(AllowNegativeProperty); set => SetValue(AllowNegativeProperty, value); }
    public decimal? Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public decimal? Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public string Unit { get => GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public ThumbwheelCommitMode CommitMode { get => GetValue(CommitModeProperty); set => SetValue(CommitModeProperty, value); }
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public bool IsInterlocked { get => GetValue(IsInterlockedProperty); set => SetValue(IsInterlockedProperty, value); }
    public string InterlockReason { get => GetValue(InterlockReasonProperty); set => SetValue(InterlockReasonProperty, value); }
    public decimal PendingValue { get => _pendingValue; private set => SetAndRaise(PendingValueProperty, ref _pendingValue, value); }
    public bool IsDirty { get => _isDirty; private set => SetAndRaise(IsDirtyProperty, ref _isDirty, value); }
    public bool CanEdit { get => _canEdit; private set => SetAndRaise(CanEditProperty, ref _canEdit, value); }
    public bool CanCommit { get => _canCommit; private set => SetAndRaise(CanCommitProperty, ref _canCommit, value); }
    public bool CanCancel { get => _canCancel; private set => SetAndRaise(CanCancelProperty, ref _canCancel, value); }
    public bool IsExplicit { get => _isExplicit; private set => SetAndRaise(IsExplicitProperty, ref _isExplicit, value); }
    public string DisplayText { get => _displayText; private set => SetAndRaise(DisplayTextProperty, ref _displayText, value); }
    public string CommittedText { get => _committedText; private set => SetAndRaise(CommittedTextProperty, ref _committedText, value); }
    public string StatusText { get => _statusText; private set => SetAndRaise(StatusTextProperty, ref _statusText, value); }
    public int SelectedDigit { get => _selectedDigit; private set => SetAndRaise(SelectedDigitProperty, ref _selectedDigit, value); }

    /// <summary>Raised only for a changed value committed by an operator.</summary>
    public event EventHandler<ThumbwheelValueCommittedEventArgs>? ValueCommitted;

    public bool TrySelectDigit(int index)
    {
        if (!CanOperate() || index < 0 || index >= Digits) return false;
        SelectedDigit = index;
        Refresh();
        return true;
    }

    public bool TrySetDigit(int index, int digit) => CanOperate() &&
        _domain.TrySetDigit(_pendingUnits, index, digit, out var next) && Edit(next, index);

    /// <summary>Changes magnitude by one digit detent; direction is +1 or -1. No carry or wrap.</summary>
    public bool TryStepDigit(int index, int direction) => CanOperate() &&
        _domain.TryStepDigit(_pendingUnits, index, direction, out var next) && Edit(next, index);

    public bool TryToggleSign() => CanOperate() && _domain.TryToggleSign(_pendingUnits, out var next) && Edit(next, SelectedDigit);

    public bool TryCommit() => CommitMode == ThumbwheelCommitMode.Explicit && CanOperate() && Commit(_pendingUnits);

    private bool CanOperate() => !_committing && IsAuthorized();
    private bool IsAuthorized() => IsEffectivelyEnabled && !IsReadOnly && !IsInterlocked && _configurationValid && _representable;

    /// <summary>Discards local edits without modifying the bound value or emitting a command.</summary>
    public bool CancelEdit()
    {
        if (!IsDirty) return false;
        Reset();
        return true;
    }

    private bool Edit(long next, int index)
    {
        if (!CanOperate()) return false;
        if (CommitMode == ThumbwheelCommitMode.Immediate)
        {
            if (!_domain.IsAllowed(next)) return false;
            SelectedDigit = index;
            return Commit(next);
        }
        SelectedDigit = index;
        _pendingUnits = next;
        Refresh();
        return true;
    }

    private bool Commit(long units)
    {
        if (!CanOperate() || !_domain.IsAllowed(units)) return false;
        var previous = Value;
        var next = _domain.Decode(units);
        if (previous == next) return false;
        _committing = true;
        try
        {
            SetCurrentValue(ValueProperty, next);
            Reset();
            // Re-evaluate the current domain and authorization after synchronous callbacks.
            if (Value != next || !IsAuthorized() || !_domain.TryEncode(next, out var actual) ||
                !_domain.IsAllowed(actual)) return false;
            ValueCommitted?.Invoke(this, new ThumbwheelValueCommittedEventArgs(previous, next));
            return true;
        }
        finally { _committing = false; }
    }

    private void Reset(bool rebuild = false)
    {
        _configurationValid = ThumbwheelDomain.TryCreate(Digits, DecimalPlaces, AllowNegative, Minimum, Maximum, out _domain);
        _pendingUnits = 0;
        _representable = _configurationValid && _domain.TryEncode(Value, out _pendingUnits);
        SelectedDigit = Math.Clamp(SelectedDigit, 0, Digits - 1);
        if (rebuild) BuildWheels();
        Refresh();
    }

    private void Refresh()
    {
        PendingValue = _representable ? _domain.Decode(_pendingUnits) : Value;
        IsDirty = _representable && PendingValue != Value;
        IsExplicit = CommitMode == ThumbwheelCommitMode.Explicit;
        CanEdit = IsAuthorized();
        var allowed = _representable && _domain.IsAllowed(_pendingUnits);
        CanCommit = CanEdit && IsExplicit && IsDirty && allowed;
        CanCancel = CanEdit && IsExplicit && IsDirty;
        DisplayText = _representable ? _domain.Format(_pendingUnits) : "--";
        CommittedText = (_representable && _domain.TryEncode(Value, out var committedUnits)
            ? _domain.Format(committedUnits) : Value.ToString(CultureInfo.InvariantCulture)) +
            (string.IsNullOrWhiteSpace(Unit) ? "" : " " + Unit);
        StatusText = !_configurationValid ? ReadoutStrings.Text("Operator.InvalidConfiguration") : !_representable ? ReadoutStrings.Text("Operator.ValueNotRepresentable") :
            !IsEffectivelyEnabled ? ReadoutStrings.Text("Operator.Disabled") : IsReadOnly ? ReadoutStrings.Text("Operator.ReadOnly") : IsInterlocked ? ReadoutStrings.Text("Operator.InterlockPrefix") + InterlockReason :
            !allowed ? ReadoutStrings.Text("Operator.OutsideLimits") : IsDirty ? ReadoutStrings.Text("Operator.PendingConfirmCancel") : ReadoutStrings.Text("Operator.Ready");
        IndustrialAutomationMetadata.Apply(this, Title,
            $"Value {Value} {Unit}; selector {DisplayText}; {StatusText}; digit {SelectedDigit + 1} of {Digits}", "ThumbwheelSwitch");
        var text = _representable ? _domain.Magnitude(_pendingUnits) : new string('-', Digits);
        for (var i = 0; i < _views.Count; i++)
        {
            var view = _views[i];
            view.Text.Text = i < text.Length ? text[i].ToString() : "-";
            view.Frame.BorderBrush = i == SelectedDigit ? Brushes.DarkGoldenrod : Brushes.Black;
            view.Up.IsEnabled = CanEdit;
            view.Down.IsEnabled = CanEdit;
        }
        if (_sign is not null) _sign.IsEnabled = CanEdit && _pendingUnits != 0;
        if (_signText is not null) _signText.Text = !_representable ? "–" : _pendingUnits < 0 ? "−" : "+";
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_apply is not null) _apply.Click -= ApplyClicked;
        if (_cancel is not null) _cancel.Click -= CancelClicked;
        ClearWheels();
        base.OnApplyTemplate(e);
        _wheels = e.NameScope.Find("PART_Wheels") as StackPanel;
        _apply = e.NameScope.Find("PART_Apply") as Button;
        _cancel = e.NameScope.Find("PART_Cancel") as Button;
        if (_apply is not null) _apply.Click += ApplyClicked;
        if (_cancel is not null) _cancel.Click += CancelClicked;
        BuildWheels();
        Refresh();
    }

    private void ApplyClicked(object? sender, RoutedEventArgs e) { TryCommit(); e.Handled = true; }
    private void CancelClicked(object? sender, RoutedEventArgs e) { CancelEdit(); e.Handled = true; }
    private void SignClicked(object? sender, RoutedEventArgs e) { TryToggleSign(); e.Handled = true; }
    private void DigitClicked(object? sender, RoutedEventArgs e)
    {
        for (var i = 0; i < _views.Count; i++)
        {
            if (ReferenceEquals(sender, _views[i].Up)) { TryStepDigit(i, 1); break; }
            if (ReferenceEquals(sender, _views[i].Down)) { TryStepDigit(i, -1); break; }
        }
        e.Handled = true;
    }

    private void ClearWheels()
    {
        foreach (var view in _views) { view.Up.Click -= DigitClicked; view.Down.Click -= DigitClicked; }
        if (_sign is not null) _sign.Click -= SignClicked;
        _views.Clear();
        _wheels?.Children.Clear();
        _sign = null; _signText = null;
    }

    private Button MakeButton(string caption, string name, ControlTheme? theme)
    {
        var button = new Button { Content = caption, Theme = theme, Width = 36, MinWidth = 0,
            MinHeight = 32, Padding = new Thickness(2), HorizontalAlignment = HorizontalAlignment.Stretch };
        AutomationProperties.SetName(button, name);
        return button;
    }

    private static Border MakeWindow(out TextBlock text)
    {
        text = new TextBlock { Text = "–", FontFamily = new FontFamily("Cascadia Mono,Consolas,monospace"),
            FontSize = 26, FontWeight = FontWeight.Bold, Foreground = Brushes.Black,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        return new Border { Background = new SolidColorBrush(Color.Parse("#E5E7DE")),
            BorderBrush = Brushes.Black, BorderThickness = new Thickness(2), Width = 36, Height = 44,
            CornerRadius = new CornerRadius(1), Child = text };
    }

    private void BuildWheels()
    {
        ClearWheels();
        if (_wheels is null) return;
        var theme = _apply?.Theme;
        if (AllowNegative)
        {
            var signColumn = new StackPanel { Spacing = 3 };
            _sign = MakeButton("±", "Change sign", theme);
            _sign.Click += SignClicked;
            signColumn.Children.Add(_sign);
            signColumn.Children.Add(MakeWindow(out var signText));
            _signText = signText;
            _wheels.Children.Add(signColumn);
        }
        for (var i = 0; i < Digits; i++)
        {
            if (DecimalPlaces > 0 && i == Digits - DecimalPlaces)
            {
                _wheels.Children.Add(new TextBlock { Text = ".", FontSize = 28, FontWeight = FontWeight.Bold,
                    Foreground = Brushes.White, Margin = new Thickness(0, 40, 0, 0) });
            }
            var column = new StackPanel { Spacing = 3 };
            var up = MakeButton("▲", $"Increase digit {i + 1}", theme);
            var down = MakeButton("▼", $"Decrease digit {i + 1}", theme);
            up.Click += DigitClicked; down.Click += DigitClicked;
            var frame = MakeWindow(out var text);
            column.Children.Add(up); column.Children.Add(frame); column.Children.Add(down);
            _wheels.Children.Add(column);
            _views.Add(new DigitView(up, down, frame, text));
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Native buttons own their own activation. The selector handles keys only when it owns focus.
        if (!IsFocused || e.KeyModifiers != KeyModifiers.None) { base.OnKeyDown(e); return; }
        switch (e.Key)
        {
            case Key.Left: TrySelectDigit(SelectedDigit - 1); break;
            case Key.Right: TrySelectDigit(SelectedDigit + 1); break;
            case Key.Up: TryStepDigit(SelectedDigit, 1); break;
            case Key.Down: TryStepDigit(SelectedDigit, -1); break;
            case Key.Home: TrySelectDigit(0); break;
            case Key.End: TrySelectDigit(Digits - 1); break;
            case Key.Enter: TryCommit(); break;
            case Key.Escape: CancelEdit(); break;
            default:
                var key = (int)e.Key;
                if (key >= (int)Key.D0 && key <= (int)Key.D9) TrySetDigit(SelectedDigit, key - (int)Key.D0);
                else if (key >= (int)Key.NumPad0 && key <= (int)Key.NumPad9) TrySetDigit(SelectedDigit, key - (int)Key.NumPad0);
                else { base.OnKeyDown(e); return; }
                break;
        }
        e.Handled = true;
    }

    private sealed record DigitView(Button Up, Button Down, Border Frame, TextBlock Text);
}
