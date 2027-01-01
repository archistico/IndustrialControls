using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 text terminal. Input is a request, never a command or implicit echo.</summary>
public sealed class CrtTerminal : Grid
{
    public const int QueueLimit = 4096;
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<CrtTerminal, string>(
        nameof(Title), "CRT-640 / INDUSTRIAL90", defaultBindingMode: BindingMode.OneWay, validate: value => value is not null);
    public static readonly StyledProperty<CrtOptics> OpticsProperty = AvaloniaProperty.Register<CrtTerminal, CrtOptics>(
        nameof(Optics), CrtOptics.Fast(), defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> InputEnabledProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(InputEnabled), false, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> ScrollbackEnabledProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(ScrollbackEnabled), true, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> ShowCursorProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(ShowCursor), true, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> CursorBlinkProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(CursorBlink), false, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> EnableAnimationsProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(EnableAnimations), false, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> ReduceMotionProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(ReduceMotion), false, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<bool> IsPoweredProperty = AvaloniaProperty.Register<CrtTerminal, bool>(
        nameof(IsPowered), true, defaultBindingMode: BindingMode.OneWay);
    public static readonly DirectProperty<CrtTerminal, string> AccessibleTextProperty = AvaloniaProperty.RegisterDirect<CrtTerminal, string>(nameof(AccessibleText), c => c.AccessibleText);
    public static readonly DirectProperty<CrtTerminal, int> OffsetProperty = AvaloniaProperty.RegisterDirect<CrtTerminal, int>(nameof(Offset), c => c.Offset);

    private readonly Queue<char> _pending = new();
    private IDisposable? _focusDefault;
    private readonly List<Visual> _ancestors = new();
    private readonly SharedControlTimer _blink, _writer;
    private bool _initialized, _attached, _hasBlink, _refreshing, _refreshAgain;
    private int _offset;
    private string _accessibleText = "";
    /// <summary>Owned buffer; mutate and read on the terminal's UI dispatcher.</summary>
    public CrtTerminalBuffer Buffer { get; }
    internal CrtFace Face { get; } = new();
    /// <summary>Exact viewport text, including spaces, independent of optical phase and power.</summary>
    public string AccessibleText => _accessibleText;
    public int Pending => _pending.Count;
    public int Offset => _offset;
    /// <summary>Text or editing request, never implicit echo or a system command.</summary>
    public event Action<string>? InputRequested;
    /// <summary>Zero-based column and row requested by the operator.</summary>
    public event Action<int, int>? CellRequested;

    public CrtTerminal() : this(null) { }

    internal CrtTerminal(SharedDispatcherClock? clock)
    {
        Buffer = new CrtTerminalBuffer(CrtTerminalBuffer.DefaultScrollbackCapacity, Dispatcher.VerifyAccess);
        Children.Add(Face);
        Background = global::Avalonia.Media.Brushes.Transparent;
        _blink = new SharedControlTimer(Dispatcher, true, clock) { Interval = TimeSpan.FromMilliseconds(550) };
        _writer = new SharedControlTimer(Dispatcher, manualClock: clock) { Interval = TimeSpan.FromMilliseconds(40) };
        _blink.Tick += (_, _) => ApplyPhase();
        _writer.Tick += (_, _) =>
        {
            if (_pending.TryDequeue(out char c)) Buffer.Write(c.ToString());
            Sync();
        };
        // The buffer can outlive the terminal in host code; do not retain the visual through it.
        SubscribeBuffer(Buffer, this);
        _initialized = true;
        Refresh();
    }

    private static void SubscribeBuffer(CrtTerminalBuffer buffer, CrtTerminal terminal)
    {
        var owner = new WeakReference<CrtTerminal>(terminal);
        void Changed(object? sender, CrtBufferChangedEventArgs e)
        {
            if (!owner.TryGetTarget(out var target)) { buffer.Changed -= Changed; return; }
            target.BufferChanged(e);
        }
        buffer.Changed += Changed;
    }

    private void BufferChanged(CrtBufferChangedEventArgs e)
    {
        if (_offset > 0) SetAndRaise(OffsetProperty, ref _offset, Math.Min(e.HistoryCount, _offset + e.RowsScrolled));
        if ((e.PreviousHistoryCount == 0) != (e.HistoryCount == 0)) UpdateFocusDefault();
        Refresh();
    }

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public CrtOptics Optics { get => GetValue(OpticsProperty); set => SetValue(OpticsProperty, value); }
    public bool InputEnabled { get => GetValue(InputEnabledProperty); set => SetValue(InputEnabledProperty, value); }
    /// <summary>Allows local history navigation. Does not authorize host requests or restrict ScrollTo.</summary>
    public bool ScrollbackEnabled { get => GetValue(ScrollbackEnabledProperty); set => SetValue(ScrollbackEnabledProperty, value); }
    public bool ShowCursor { get => GetValue(ShowCursorProperty); set => SetValue(ShowCursorProperty, value); }
    public bool CursorBlink { get => GetValue(CursorBlinkProperty); set => SetValue(CursorBlinkProperty, value); }
    public bool EnableAnimations { get => GetValue(EnableAnimationsProperty); set => SetValue(EnableAnimationsProperty, value); }
    public bool ReduceMotion { get => GetValue(ReduceMotionProperty); set => SetValue(ReduceMotionProperty, value); }
    public bool IsPowered { get => GetValue(IsPoweredProperty); set => SetValue(IsPoweredProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_initialized) return;
        var property = change.Property;
        if (property == InputEnabledProperty || property == ScrollbackEnabledProperty) UpdateFocusDefault();
        else if (property == OpticsProperty) Face.SetOptics(Optics);
        else if (property == TitleProperty || property == IsPoweredProperty) Refresh();
        else if (property == ShowCursorProperty || property == CursorBlinkProperty ||
            property == EnableAnimationsProperty || property == ReduceMotionProperty || property == IsVisibleProperty) Sync();
    }

    public void Typewrite(string text)
    {
        Dispatcher.VerifyAccess();
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length > QueueLimit - Pending) throw new ArgumentOutOfRangeException(nameof(text));
        foreach (char c in text)
            if (!CrtBorders.Supports(c) && c is not ('\r' or '\n' or '\t'))
                throw new ArgumentException("Unsupported terminal character.", nameof(text));
        foreach (char c in text) _pending.Enqueue(c);
        Sync();
    }

    public void CancelTyping()
    {
        Dispatcher.VerifyAccess();
        _pending.Clear();
        _writer.Stop();
    }

    public void ScrollTo(int offset)
    {
        Dispatcher.VerifyAccess();
        SetAndRaise(OffsetProperty, ref _offset, Math.Clamp(offset, 0, Buffer.HistoryCount));
        Refresh();
    }

    private void Refresh()
    {
        if (_refreshing) { _refreshAgain = true; return; }
        _refreshing = true;
        try
        {
            do
            {
                _refreshAgain = false;
                var view = Buffer.GetViewportSnapshot(_offset);
                _hasBlink = false;
                var text = new System.Text.StringBuilder(2430);
                for (int y = 0; y < view.Rows; y++)
                {
                    if (y != 0) text.Append('\n');
                    for (int x = 0; x < view.Columns; x++)
                    {
                        var cell = view[x, y];
                        _hasBlink |= (cell.Attributes & CrtCellAttributes.Blink) != 0;
                        text.Append(cell.Character);
                    }
                }
                if (_attached) Face.Present(view, Title, IsPowered);
                SetAndRaise(AccessibleTextProperty, ref _accessibleText, text.ToString());
                if (!_refreshAgain)
                    IndustrialAutomationMetadata.Apply(this, Title, AccessibleText, nameof(CrtTerminal));
            } while (_refreshAgain);
        }
        finally { _refreshing = false; }
        Sync();
    }

    private void Sync()
    {
        bool active = _attached && IsPowered && IsVisible && _ancestors.All(a => a.IsVisible);
        bool animate = active && EnableAnimations && !ReduceMotion;
        _blink.IsEnabled = animate && (_hasBlink || (ShowCursor && CursorBlink && _offset == 0));
        _writer.IsEnabled = animate && Pending > 0;
        ApplyPhase();
        if (active && !animate && Pending > 0)
        {
            string remaining = new(_pending.ToArray());
            _pending.Clear();
            Buffer.Write(remaining);
        }
    }

    private void ApplyPhase() => Face.SetPhase(IsPowered && ShowCursor && _offset == 0 &&
        (!CursorBlink || _blink.PhaseOn), _hasBlink && !_blink.PhaseOn);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        foreach (var visual in this.GetVisualAncestors())
        {
            _ancestors.Add(visual);
            visual.PropertyChanged += AncestorChanged;
        }
        Refresh();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        foreach (var visual in _ancestors) visual.PropertyChanged -= AncestorChanged;
        _ancestors.Clear();
        Sync();
        base.OnDetachedFromVisualTree(e);
    }

    private void AncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == IsVisibleProperty) Sync();
    }

    private bool HasScrollableHistory => ScrollbackEnabled && Buffer.HistoryCount > 0;

    private void UpdateFocusDefault()
    {
        // Local values and bindings supplied by the host take precedence.
        if (InputEnabled || HasScrollableHistory)
            _focusDefault ??= SetValue(FocusableProperty, true, BindingPriority.Style);
        else
        {
            _focusDefault?.Dispose();
            _focusDefault = null;
        }
    }

    private bool CanInteract => IsPowered && IsEffectivelyEnabled && _attached &&
        IsVisible && _ancestors.All(a => a.IsVisible);

    private bool TryNavigate(int offset)
    {
        if (!HasScrollableHistory) return false;
        var target = Math.Clamp(offset, 0, Buffer.HistoryCount);
        if (target == _offset) return false;
        ScrollTo(target);
        return true;
    }

    internal bool RequestInput(string text)
    {
        if (!InputEnabled || !CanInteract || _offset != 0 || Pending != 0 || InputRequested is null ||
            text.Length is 0 or > QueueLimit) return false;
        if (text is not ("\n" or "\b") && !text.All(CrtBorders.Supports)) return false;
        InputRequested(text);
        return true;
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (!e.Handled && e.Text is { } text) e.Handled = RequestInput(text);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || !CanInteract || e.KeyModifiers != KeyModifiers.None) return;
        const int page = CrtTerminalBuffer.Rows - 1;
        switch (e.Key)
        {
            case Key.PageUp: e.Handled = TryNavigate(_offset + page); break;
            case Key.PageDown: e.Handled = TryNavigate(_offset - page); break;
            case Key.End: e.Handled = TryNavigate(0); break;
            case Key.Escape when InputEnabled: CancelTyping(); e.Handled = true; break;
            case Key.Enter: e.Handled = RequestInput("\n"); break;
            case Key.Back: e.Handled = RequestInput("\b"); break;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.Handled || !CanInteract || !double.IsFinite(e.Delta.Y) || e.Delta.Y == 0) return;
        e.Handled = TryNavigate(_offset + Math.Sign(e.Delta.Y) * 3);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || !CanInteract || (!InputEnabled && !HasScrollableHistory) ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Focus();
        if (!InputEnabled || !CanInteract) return;
        var p = e.GetPosition(Face);
        if (_offset == 0 && Pending == 0 && HitCell(p) is { } cell)
            CellRequested?.Invoke(cell.Column, cell.Row);
    }

    internal (int Column, int Row)? HitCell(Point p)
    {
        var screen = Face.Geometry.Screen;
        if (screen.Width <= 0 || screen.Height <= 0 || !double.IsFinite(p.X) || !double.IsFinite(p.Y) || p.X < screen.X || p.X >= screen.Right || p.Y < screen.Y || p.Y >= screen.Bottom) return null;
        int x = Math.Min(639, (int)((p.X - screen.X) * 640 / screen.Width));
        int y = Math.Min(479, (int)((p.Y - screen.Y) * 480 / screen.Height));
        var source = CrtOpticalRenderer.SourcePixel(x, y, Face.Optics.Curvature);
        return (source.X / CrtBitmapFont.CellWidth, source.Y / CrtBitmapFont.CellHeight);
    }
}
