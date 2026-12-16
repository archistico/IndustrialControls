using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Display LED scorrevole con finestra adattiva alla larghezza del controllo.
/// </summary>
public sealed class LedMarqueeDisplay : LedMatrixDisplay
{
    private const int MinimumVisibleCharacters = 4;
    private const int MaximumVisibleCharacters = LedMatrixLayout.MaximumCells;

    private readonly SharedControlTimer _timer;
    private LedMatrixDial? _dial;

    private int _offset;
    private int _effectiveVisibleCharacters = 24;
    private int _scrollSourceBuildCount;
    private string _scrollSource = string.Empty;
    private char[] _windowBuffer = Array.Empty<char>();

    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<LedMarqueeDisplay, bool>(
            nameof(IsRunning),
            true);

    public static readonly StyledProperty<int> VisibleCharactersProperty =
        AvaloniaProperty.Register<LedMarqueeDisplay, int>(
            nameof(VisibleCharacters),
            24,
            validate: value => value is
                >= MinimumVisibleCharacters and
                <= MaximumVisibleCharacters);

    public static readonly StyledProperty<bool> AutoFitVisibleCharactersProperty =
        AvaloniaProperty.Register<LedMarqueeDisplay, bool>(
            nameof(AutoFitVisibleCharacters),
            true);

    public static readonly StyledProperty<int> ScrollIntervalMillisecondsProperty =
        AvaloniaProperty.Register<LedMarqueeDisplay, int>(
            nameof(ScrollIntervalMilliseconds),
            180,
            validate: value => value is >= 40 and <= 5000);

    public static readonly StyledProperty<int> EndPauseCharactersProperty =
        AvaloniaProperty.Register<LedMarqueeDisplay, int>(
            nameof(EndPauseCharacters),
            5,
            validate: value => value is >= 0 and <= 50);

    public static readonly DirectProperty<LedMarqueeDisplay, string> DisplayTextProperty =
        AvaloniaProperty.RegisterDirect<LedMarqueeDisplay, string>(
            nameof(DisplayText),
            control => control.DisplayText);

    public static readonly DirectProperty<LedMarqueeDisplay, int> EffectiveVisibleCharactersProperty =
        AvaloniaProperty.RegisterDirect<LedMarqueeDisplay, int>(
            nameof(EffectiveVisibleCharacters),
            control => control.EffectiveVisibleCharacters);

    private string _displayText = string.Empty;

    static LedMarqueeDisplay()
    {
        AffectsArrange<LedMarqueeDisplay>(MatrixSizeProperty, CharacterSpacingProperty);
        TextProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.ResetScrollState());

        IsRunningProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.RefreshTimer());

        ScrollIntervalMillisecondsProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.RefreshTimer());

        VisibleCharactersProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.RefreshPreferredSize());

        AutoFitVisibleCharactersProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.RefreshPreferredSize());

        EndPauseCharactersProperty.Changed.AddClassHandler<LedMarqueeDisplay>(
            (control, _) => control.ResetScrollState());
    }

    public LedMarqueeDisplay()
    {
        _effectiveVisibleCharacters = VisibleCharacters;

        _timer = new SharedControlTimer(Dispatcher);
        _timer.Tick += OnTick;
        AttachedToVisualTree += (_, _) => RefreshTimer();
        DetachedFromVisualTree += (_, _) => _timer.Stop();

        ResetScrollState();
        RefreshTimer();
    }

    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
    }

    /// <summary>
    /// Capacità manuale e fallback usata prima del primo layout.
    /// </summary>
    public int VisibleCharacters
    {
        get => GetValue(VisibleCharactersProperty);
        set => SetValue(VisibleCharactersProperty, value);
    }

    /// <summary>
    /// Adatta automaticamente la finestra di testo alla larghezza reale.
    /// </summary>
    public bool AutoFitVisibleCharacters
    {
        get => GetValue(AutoFitVisibleCharactersProperty);
        set => SetValue(AutoFitVisibleCharactersProperty, value);
    }

    public int ScrollIntervalMilliseconds
    {
        get => GetValue(ScrollIntervalMillisecondsProperty);
        set => SetValue(ScrollIntervalMillisecondsProperty, value);
    }

    public int EndPauseCharacters
    {
        get => GetValue(EndPauseCharactersProperty);
        set => SetValue(EndPauseCharactersProperty, value);
    }

    public string DisplayText
    {
        get => _displayText;
        private set => SetAndRaise(
            DisplayTextProperty,
            ref _displayText,
            value);
    }

    public int EffectiveVisibleCharacters
    {
        get => _effectiveVisibleCharacters;
        private set => SetAndRaise(
            EffectiveVisibleCharactersProperty,
            ref _effectiveVisibleCharacters,
            value);
    }

    internal int ScrollSourceBuildCount =>
        _scrollSourceBuildCount;

    internal int CachedScrollSourceLength =>
        _scrollSource.Length;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_dial is not null) _dial.SizeChanged -= OnMatrixSizeChanged;
        base.OnApplyTemplate(e);
        _dial = e.NameScope.Find<LedMatrixDial>("PART_Matrix");
        if (_dial is not null) _dial.SizeChanged += OnMatrixSizeChanged;
    }

    private void OnMatrixSizeChanged(object? sender, SizeChangedEventArgs e) => RefreshCapacity();

    private void RefreshPreferredSize()
    {
        _dial?.InvalidateMeasure();
        RefreshCapacity();
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var arrangedSize = base.ArrangeOverride(finalSize);
        RefreshCapacity(arrangedSize);
        return arrangedSize;
    }

    internal static int CalculateEffectiveVisibleCharacters(
        Size viewport,
        int spacing,
        bool autoFit,
        int manualVisibleCharacters)
    {
        if (!autoFit || !double.IsFinite(viewport.Width) || !double.IsFinite(viewport.Height) ||
            viewport.Width <= 0 || viewport.Height <= 0)
            return Math.Clamp(manualVisibleCharacters, MinimumVisibleCharacters, MaximumVisibleCharacters);

        var cells = LedMatrixLayout.CreateStandard(MaximumVisibleCharacters, spacing, viewport.Width, viewport.Height).Cells;
        return Math.Max(MinimumVisibleCharacters, cells);
    }

    internal void AdvanceForDiagnostics() =>
        AdvanceWindow();

    private void OnTick(
        object? sender,
        EventArgs e) =>
        AdvanceWindow();

    private void AdvanceWindow()
    {
        if (_scrollSource.Length == 0)
        {
            DisplayText = string.Empty;
            return;
        }

        _offset =
            (_offset + 1) %
            _scrollSource.Length;

        UpdateDisplayWindow();
    }

    private void ResetScrollState()
    {
        _offset = 0;
        RebuildScrollSource();
        UpdateDisplayWindow();
    }

    private void RefreshCapacity(Size? arrangedSize = null)
    {
        var viewport = _dial?.Bounds.Size ?? arrangedSize ?? Bounds.Size;
        var capacity = CalculateEffectiveVisibleCharacters(
            viewport, CharacterSpacing, AutoFitVisibleCharacters, VisibleCharacters);
        if (EffectiveVisibleCharacters == capacity)
        {
            return;
        }

        EffectiveVisibleCharacters = capacity;
        ResetScrollState();
    }

    private void RefreshTimer()
    {
        _timer.Stop();

        _timer.Interval =
            TimeSpan.FromMilliseconds(
                ScrollIntervalMilliseconds);

        if (IsRunning && this.IsAttachedToVisualTree())
        {
            _timer.Start();
        }
    }

    private void RebuildScrollSource()
    {
        _scrollSourceBuildCount++;

        var text =
            Text ??
            string.Empty;

        if (text.Length == 0)
        {
            _scrollSource = string.Empty;
            EnsureWindowBuffer();
            return;
        }

        _scrollSource = string.Concat(
            new string(
                ' ',
                EffectiveVisibleCharacters),
            text,
            new string(
                ' ',
                EndPauseCharacters));

        EnsureWindowBuffer();
    }

    private void EnsureWindowBuffer()
    {
        if (_windowBuffer.Length ==
            EffectiveVisibleCharacters)
        {
            return;
        }

        _windowBuffer =
            new char[EffectiveVisibleCharacters];
    }

    private void UpdateDisplayWindow()
    {
        if (_scrollSource.Length == 0)
        {
            DisplayText = string.Empty;
            return;
        }

        // The source includes a full window of padding, so at most one wrap is needed.
        var first = Math.Min(_windowBuffer.Length, _scrollSource.Length - _offset);
        _scrollSource.AsSpan(_offset, first).CopyTo(_windowBuffer);
        _scrollSource.AsSpan(0, _windowBuffer.Length - first).CopyTo(_windowBuffer.AsSpan(first));
        if (!DisplayText.AsSpan().SequenceEqual(_windowBuffer))
            DisplayText = new string(_windowBuffer);
    }
}
