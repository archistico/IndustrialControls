namespace IndustrialControls.Avalonia.Controls;

/// <summary>Immutable sample from a host-declared uniform acquisition clock.</summary>
/// <param name="Index">Nonnegative, strictly increasing acquisition index.</param>
/// <param name="Value">Finite raw value.</param>
/// <param name="Quality">Quality associated with this individual sample.</param>
public readonly record struct ScopeSample(long Index, double Value, SignalQuality Quality);

/// <summary>Source of the oscilloscope acquisition data.</summary>
public enum ScopeAcquisitionMode
{
    /// <summary>Legacy samples distributed by index, without a physical timebase.</summary>
    LegacySampleIndex,
    /// <summary>Uniform nominal frequency and absolute acquisition indices supplied by the host.</summary>
    Timed
}
