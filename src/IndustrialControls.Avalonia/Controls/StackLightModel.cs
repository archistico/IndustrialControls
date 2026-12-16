namespace IndustrialControls.Avalonia.Controls;

/// <summary>Host-observed optical mode; not process or alarm semantics.</summary>
public enum StackLightMode { Off, Steady, FlashSlow, FlashFast, Fault, Unknown }
internal enum StackLightStatus { Off, On, FlashSlow, FlashFast, Fault, Unknown, Uncertain, BadSignal, Unavailable }
internal enum StackLightMarker { None, Cross, Slash }

/// <summary>Immutable host observation for a single lens, identified by an ordinal key.</summary>
public sealed class StackLightModule
{
    /// <summary>Creates one immutable host observation with a nonempty ordinal ID and label.</summary>
    public StackLightModule(string id, string label, IndustrialLampColor color, StackLightMode mode, SignalQuality quality)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        if (!Enum.IsDefined(color)) throw new ArgumentOutOfRangeException(nameof(color));
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        Id = id; Label = label; Color = color; Mode = mode; Quality = quality;
    }

    /// <summary>Stable host identifier; compared ordinally.</summary>
    public string Id { get; }
    /// <summary>Host-provided visible and accessible legend.</summary>
    public string Label { get; }
    /// <summary>Lens palette color, independent of mode and quality.</summary>
    public IndustrialLampColor Color { get; }
    /// <summary>Raw observed optical mode.</summary>
    public StackLightMode Mode { get; }
    // Preserve even a foreign quality enum from the host; fail closed only in presentation.
    /// <summary>Raw independent signal quality, including unrecognized host values.</summary>
    public SignalQuality Quality { get; }

    internal StackLightStatus Status => Quality switch
    {
        SignalQuality.Good => Mode switch
        {
            StackLightMode.Off => StackLightStatus.Off,
            StackLightMode.Steady => StackLightStatus.On,
            StackLightMode.FlashSlow => StackLightStatus.FlashSlow,
            StackLightMode.FlashFast => StackLightStatus.FlashFast,
            StackLightMode.Fault => StackLightStatus.Fault,
            _ => StackLightStatus.Unknown
        },
        SignalQuality.Uncertain => StackLightStatus.Uncertain,
        SignalQuality.Bad => StackLightStatus.BadSignal,
        _ => StackLightStatus.Unavailable
    };

    internal StackLightMarker Marker => Status switch
    {
        StackLightStatus.Fault or StackLightStatus.BadSignal => StackLightMarker.Cross,
        StackLightStatus.Unknown or StackLightStatus.Uncertain or StackLightStatus.Unavailable => StackLightMarker.Slash,
        _ => StackLightMarker.None
    };

    internal string StatusText => ReadoutStrings.StackLight(Status);
    internal bool IsLit(bool animationEnabled, bool slowPhase, bool fastPhase) => Status switch
    {
        StackLightStatus.On => true,
        StackLightStatus.FlashSlow => !animationEnabled || slowPhase,
        StackLightStatus.FlashFast => !animationEnabled || fastPhase,
        _ => false
    };
}

/// <summary>Ordered immutable host snapshot; construction validates the entire input before publication.</summary>
public sealed class StackLightSnapshot
{
    /// <summary>One white, off, unavailable module.</summary>
    public static StackLightSnapshot Default { get; } = new([
        new("default", "MODULE 1", IndustrialLampColor.White, StackLightMode.Off, SignalQuality.Unavailable)]);

    /// <summary>Validates and defensively copies one to five modules in free-end-to-base order.</summary>
    public StackLightSnapshot(IEnumerable<StackLightModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        // Bounded enumeration: reject a sixth item without consuming an unbounded sequence.
        var copy = modules.Take(6).ToArray();
        if (copy.Length is < 1 or > 5) throw new ArgumentException("Expected one to five modules.", nameof(modules));
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var module in copy)
        {
            if (module is null) throw new ArgumentException("Null module.", nameof(modules));
            if (!ids.Add(module.Id)) throw new ArgumentException("Duplicate module id.", nameof(modules));
        }
        Modules = Array.AsReadOnly(copy);
    }

    /// <summary>Read-only ordered observations.</summary>
    public IReadOnlyList<StackLightModule> Modules { get; }
    internal bool HasSlowFlash => Modules.Any(m => m.Status == StackLightStatus.FlashSlow);
    internal bool HasFastFlash => Modules.Any(m => m.Status == StackLightStatus.FlashFast);
    // No phase argument: accessible state must never change during an optical pulse.
    /// <summary>Ordered, phase-independent text describing effective status and quality.</summary>
    public string StatusSummary => string.Join("; ", Modules.Select(m =>
        $"{m.Label}: {m.StatusText} ({ReadoutStrings.Quality(m.Quality)})"));
}
