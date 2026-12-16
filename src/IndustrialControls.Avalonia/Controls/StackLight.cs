using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive Industrial90 signal tower with independent host observations and optional shared-clock blinking.</summary>
public sealed class StackLight : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<StackLight, string>(nameof(Title), string.Empty);
    public static readonly StyledProperty<StackLightSnapshot> ModulesProperty = AvaloniaProperty.Register<StackLight, StackLightSnapshot>(
        nameof(Modules), StackLightSnapshot.Default, validate: value => value is not null);
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<StackLight, Orientation>(
        nameof(Orientation), Orientation.Vertical, validate: value => Enum.IsDefined(value));
    public static readonly StyledProperty<bool> EnableAnimationProperty = AvaloniaProperty.Register<StackLight, bool>(nameof(EnableAnimation));
    public static readonly StyledProperty<bool> ShowLegendProperty = AvaloniaProperty.Register<StackLight, bool>(nameof(ShowLegend), true);
    public static readonly DirectProperty<StackLight, string> StatusSummaryProperty = AvaloniaProperty.RegisterDirect<StackLight, string>(
        nameof(StatusSummary), c => c.StatusSummary);

    private readonly SharedControlTimer _slowTimer, _fastTimer;
    private readonly List<Visual> _ancestors = [];
    private StackLightFace? _face;
    private string _statusSummary = "";
    private bool _initialized, _attached, _publishing, _publishAgain;

    public StackLight() : this(null) { }

    // Deterministic clock injection for tests; production always uses the owning dispatcher.
    internal StackLight(SharedDispatcherClock? clock)
    {
        _slowTimer = new SharedControlTimer(Dispatcher, phaseAligned: true, manualClock: clock) { Interval = TimeSpan.FromMilliseconds(650) };
        _fastTimer = new SharedControlTimer(Dispatcher, phaseAligned: true, manualClock: clock) { Interval = TimeSpan.FromMilliseconds(220) };
        _slowTimer.Tick += OnPhaseTick;
        _fastTimer.Tick += OnPhaseTick;
        Focusable = false;
        IsHitTestVisible = false;
        _initialized = true;
        Publish();
    }

    /// <summary>Host title, also the default accessible name.</summary>
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Non-null immutable snapshot of one to five modules in free-end-to-base order.</summary>
    public StackLightSnapshot Modules { get => GetValue(ModulesProperty); set => SetValue(ModulesProperty, value); }
    /// <summary>Mechanical orientation; does not reorder the modules.</summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    /// <summary>Opt-in optical blinking. Otherwise flash modes appear steadily lit with unchanged captions.</summary>
    public bool EnableAnimation { get => GetValue(EnableAnimationProperty); set => SetValue(EnableAnimationProperty, value); }
    /// <summary>Shows the visual legends; does not affect the accessible summary.</summary>
    public bool ShowLegend { get => GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
    /// <summary>Ordered, phase-independent module status and quality summary.</summary>
    public string StatusSummary => _statusSummary;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseFace();
        base.OnApplyTemplate(e);
        _face = e.NameScope.Find("PART_Face") as StackLightFace;
        Publish();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        foreach (var ancestor in this.GetVisualAncestors())
        {
            _ancestors.Add(ancestor);
            ancestor.PropertyChanged += AncestorChanged;
        }
        SyncAnimation();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        foreach (var ancestor in _ancestors) ancestor.PropertyChanged -= AncestorChanged;
        _ancestors.Clear();
        SyncAnimation();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_initialized) return;
        var property = change.Property;
        if (property == TemplateProperty) ReleaseFace();
        else if (property == ModulesProperty || property == TitleProperty ||
            property == OrientationProperty || property == ShowLegendProperty) Publish();
        else if (property == EnableAnimationProperty || property == IsVisibleProperty) SyncAnimation();
    }

    private void AncestorChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsVisibleProperty) SyncAnimation();
    }

    private void ReleaseFace()
    {
        _slowTimer.Stop(); _fastTimer.Stop();
        _face?.Dial.ApplyPhases(false, true, true);
        _face = null;
    }

    private void Publish()
    {
        if (!_initialized) return;
        // Metadata and direct-property observers may replace the snapshot synchronously.
        if (_publishing) { _publishAgain = true; return; }
        _publishing = true;
        try
        {
            do
            {
                _publishAgain = false;
                var snapshot = Modules;
                var title = Title;
                _face?.Present(title, snapshot, Orientation, ShowLegend);
                var summary = snapshot.StatusSummary;
                SetAndRaise(StatusSummaryProperty, ref _statusSummary, summary);
                if (!_publishAgain)
                    IndustrialAutomationMetadata.Apply(this, title, summary, nameof(StackLight));
            } while (_publishAgain);
        }
        finally { _publishing = false; SyncAnimation(); }
    }

    private void SyncAnimation()
    {
        // Ancestor IsVisible checks are explicit: their notifications may arrive before
        // propagation of IsEffectivelyVisible to descendants. Disabled is not a process veto.
        var animate = _attached && _face is not null && EnableAnimation && IsVisible &&
            _ancestors.All(a => a.IsVisible);
        var snapshot = Modules;
        _slowTimer.IsEnabled = animate && snapshot.HasSlowFlash;
        _fastTimer.IsEnabled = animate && snapshot.HasFastFlash;
        ApplyCurrentPhases();
    }

    private void ApplyCurrentPhases() => _face?.Dial.ApplyPhases(
        _slowTimer.IsEnabled || _fastTimer.IsEnabled, _slowTimer.PhaseOn, _fastTimer.PhaseOn);

    private void OnPhaseTick(object? sender, EventArgs e)
    {
        // Only invalidate the optics, never rebuild the face or republish host metadata.
        ApplyCurrentPhases();
    }
}
