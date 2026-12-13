using System.Runtime.CompilerServices;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Input descriptor. The caller must not modify the source memory during construction.
/// The completed dataset owns copies and retains no references to sample memory.</summary>
public sealed record AnalysisChannelSource(string Id, string Label, string Unit,
    ReadOnlyMemory<MicrosecondSignalSample> Samples, long? MaxGapMicroseconds = null);

/// <summary>Half-open range of original sample indices.</summary>
public readonly record struct AnalysisSampleRange(int StartIndex, int EndIndexExclusive)
{
    public int Count => EndIndexExclusive - StartIndex;
}

/// <summary>Offline immutable channel, with exact integer timestamps and a multiresolution index.</summary>
public sealed class AnalysisChannelSnapshot
{
    private readonly MicrosecondSignalSample[] _samples;
    private readonly AnalysisRangeIndex _index;
    public string Id { get; }
    public string Label { get; }
    public string Unit { get; }
    public long? MaxGapMicroseconds { get; }
    public IReadOnlyList<MicrosecondSignalSample> Samples { get; }
    public long PayloadBytes { get; }

    internal AnalysisChannelSnapshot(AnalysisChannelSource source, CancellationToken cancellationToken)
    {
        Id = source.Id;
        Label = source.Label;
        Unit = source.Unit;
        MaxGapMicroseconds = source.MaxGapMicroseconds;
        cancellationToken.ThrowIfCancellationRequested();
        _samples = source.Samples.ToArray();
        for (int i = 0; i < _samples.Length; i++)
        {
            if ((i & 4095) == 0) cancellationToken.ThrowIfCancellationRequested();
            var sample = _samples[i];
            if (!Enum.IsDefined(sample.Quality) ||
                (IsUsable(sample.Quality) && !double.IsFinite(sample.Value)) ||
                (i > 0 && sample.TimestampMicroseconds <= _samples[i - 1].TimestampMicroseconds))
                throw new ArgumentException($"Invalid sample {i} in channel '{Id}'. Timestamps must strictly increase.", nameof(source));
        }
        Samples = Array.AsReadOnly(_samples);
        _index = new AnalysisRangeIndex(_samples, MaxGapMicroseconds, cancellationToken);
        PayloadBytes = EstimatePayloadBytes(_samples.Length);
    }

    internal static bool IsUsable(SignalQuality quality) => quality is SignalQuality.Good or SignalQuality.Uncertain;

    internal static long EstimatePayloadBytes(int count) =>
        (long)count * Unsafe.SizeOf<MicrosecondSignalSample>() + AnalysisRangeIndex.EstimateBytes(count);

    /// <summary>Original samples in the closed timestamp range. Both signed long endpoints are supported.</summary>
    public AnalysisSampleRange FindRange(long startInclusive, long endInclusive)
    {
        if (endInclusive < startInclusive) throw new ArgumentOutOfRangeException(nameof(endInclusive));
        return new(Bound(startInclusive, false), Bound(endInclusive, true));
    }

    /// <summary>Nearest raw sample inside acquisition extent, including invalid quality.
    /// Ties select the earlier sample; no extrapolation outside extent.</summary>
    public int? FindNearestIndex(long timestampMicroseconds)
    {
        if (_samples.Length == 0 || timestampMicroseconds < _samples[0].TimestampMicroseconds ||
            timestampMicroseconds > _samples[^1].TimestampMicroseconds) return null;
        int right = Bound(timestampMicroseconds, false);
        if (right == 0 || _samples[right].TimestampMicroseconds == timestampMicroseconds) return right;
        var before = (decimal)timestampMicroseconds - _samples[right - 1].TimestampMicroseconds;
        var after = (decimal)_samples[right].TimestampMicroseconds - timestampMicroseconds;
        return before <= after ? right - 1 : right;
    }

    /// <summary>True when the raw sample is invalid, follows an invalid sample, or follows
    /// a host-defined excessive timestamp gap. First usable sample starts a new trace.</summary>
    public bool StartsNewSegment(int sampleIndex)
    {
        if ((uint)sampleIndex >= (uint)_samples.Length) throw new ArgumentOutOfRangeException(nameof(sampleIndex));
        return AnalysisRangeIndex.StartsNewSegment(_samples, MaxGapMicroseconds, sampleIndex);
    }

    /// <summary>Exact extrema and quality flags for a half-open range of original indices.</summary>
    public AnalysisRangeSummary Summarize(int startIndex, int endIndexExclusive) => _index.Query(startIndex, endIndexExclusive);

    // Contiguous render buckets reuse their previous exclusive end.
    internal int FindUpperBound(long timestamp) => Bound(timestamp, true);

    private int Bound(long timestamp, bool upper)
    {
        int lo = 0, hi = _samples.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            long t = _samples[mid].TimestampMicroseconds;
            if (t < timestamp || (upper && t == timestamp)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}

/// <summary>Immutable offline dataset. Payload budget covers sample and index array elements,
/// not caller buffers, CLR overhead, labels, rendering caches or other datasets.</summary>
public sealed class AnalysisChartData
{
    public const int MaxChannels = 64;
    public const int MaxSamplesPerChannel = 10_000_000;
    public const long DefaultPayloadBudgetBytes = 1L << 30;
    public static AnalysisChartData Empty { get; } = new(Array.Empty<AnalysisChannelSource>());
    public IReadOnlyList<AnalysisChannelSnapshot> Channels { get; }
    public long SampleCount { get; }
    public long PayloadBytes { get; }
    public long? FirstTimestampMicroseconds { get; }
    public long? LastTimestampMicroseconds { get; }

    /// <summary>Required retained array element bytes for one channel at the current CLR layout.
    /// Call before allocating input buffers when planning large imports.</summary>
    public static long EstimateChannelPayloadBytes(int sampleCount)
    {
        if (sampleCount < 0 || sampleCount > MaxSamplesPerChannel)
            throw new ArgumentOutOfRangeException(nameof(sampleCount));
        return AnalysisChannelSnapshot.EstimatePayloadBytes(sampleCount);
    }

    /// <summary>Preflight all descriptors and payload sizes before allocating sample/index arrays.
    /// Construction is synchronous and cancellable; use a worker thread for large datasets.</summary>
    public AnalysisChartData(IReadOnlyList<AnalysisChannelSource> sources,
        long payloadBudgetBytes = DefaultPayloadBudgetBytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);
        if (payloadBudgetBytes < 0) throw new ArgumentOutOfRangeException(nameof(payloadBudgetBytes));
        cancellationToken.ThrowIfCancellationRequested();
        int count = sources.Count;
        if (count > MaxChannels) throw new ArgumentOutOfRangeException(nameof(sources));
        var descriptors = new AnalysisChannelSource[count];
        var ids = new HashSet<string>(StringComparer.Ordinal);
        long bytes = 0, samples = 0;
        for (int i = 0; i < count; i++)
        {
            var source = sources[i] ?? throw new ArgumentException("Null channel.", nameof(sources));
            ArgumentException.ThrowIfNullOrWhiteSpace(source.Id);
            ArgumentNullException.ThrowIfNull(source.Label);
            ArgumentNullException.ThrowIfNull(source.Unit);
            if (!ids.Add(source.Id) || source.MaxGapMicroseconds is <= 0 || source.Samples.Length > MaxSamplesPerChannel)
                throw new ArgumentException("Duplicate channel, invalid gap limit or sample count.", nameof(sources));
            bytes += AnalysisChannelSnapshot.EstimatePayloadBytes(source.Samples.Length);
            samples += source.Samples.Length;
            if (bytes > payloadBudgetBytes) throw new ArgumentException("Dataset payload budget exceeded.", nameof(payloadBudgetBytes));
            descriptors[i] = source;
        }
        var channels = new AnalysisChannelSnapshot[count];
        long? first = null, last = null;
        for (int i = 0; i < count; i++)
        {
            var channel = new AnalysisChannelSnapshot(descriptors[i], cancellationToken);
            channels[i] = channel;
            if (channel.Samples.Count == 0) continue;
            long a = channel.Samples[0].TimestampMicroseconds, b = channel.Samples[^1].TimestampMicroseconds;
            first = first.HasValue ? Math.Min(first.Value, a) : a;
            last = last.HasValue ? Math.Max(last.Value, b) : b;
        }
        cancellationToken.ThrowIfCancellationRequested();
        Channels = Array.AsReadOnly(channels);
        SampleCount = samples;
        PayloadBytes = bytes;
        FirstTimestampMicroseconds = first;
        LastTimestampMicroseconds = last;
    }
}
