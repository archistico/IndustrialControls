using System.Runtime.CompilerServices;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Qualities present in the original range, including unusable observations.</summary>
[Flags]
public enum AnalysisQualityMask { None = 0, Good = 1, Uncertain = 2, Bad = 4, Unavailable = 8 }

/// <summary>Original indices of first, last and extrema of usable (Good or Uncertain) samples.
/// Ties use earliest index. -1 denotes no usable sample. A discontinuity includes any
/// break before a sample in the range, even before its first sample; never bridge it blindly.</summary>
public readonly record struct AnalysisRangeSummary(int SampleCount, int FirstUsableIndex,
    int LastUsableIndex, int MinimumIndex, int MaximumIndex, AnalysisQualityMask Qualities,
    bool HasDiscontinuity)
{
    public static AnalysisRangeSummary Empty => new(0, -1, -1, -1, -1, AnalysisQualityMask.None, false);
    public bool HasUsableSamples => FirstUsableIndex >= 0 && SampleCount != 0;
}

// 256-sample leaves; upper levels merge adjacent pairs. No sample duplication.
// Arbitrary ranges scan at most 510 edge samples plus O(log N) aligned summaries.
internal sealed class AnalysisRangeIndex
{
    internal const int BlockSize = 256;
    private readonly MicrosecondSignalSample[] _samples;
    private readonly long? _maxGap;
    private readonly AnalysisRangeSummary[][] _levels;

    internal static long EstimateBytes(int count)
    {
        long nodes = 0;
        int blocks = (count + BlockSize - 1) / BlockSize;
        while (blocks > 0)
        {
            nodes += blocks;
            if (blocks == 1) break;
            blocks = (blocks + 1) / 2;
        }
        return nodes * Unsafe.SizeOf<AnalysisRangeSummary>();
    }

    internal AnalysisRangeIndex(MicrosecondSignalSample[] samples, long? maxGap, CancellationToken token)
    {
        _samples = samples;
        _maxGap = maxGap;
        var levels = new List<AnalysisRangeSummary[]>();
        int blocks = (samples.Length + BlockSize - 1) / BlockSize;
        if (blocks > 0)
        {
            var leaves = new AnalysisRangeSummary[blocks];
            for (int i = 0; i < blocks; i++)
            {
                token.ThrowIfCancellationRequested();
                leaves[i] = Scan(i * BlockSize, Math.Min(samples.Length, (i + 1) * BlockSize));
            }
            levels.Add(leaves);
            while (leaves.Length > 1)
            {
                var parents = new AnalysisRangeSummary[(leaves.Length + 1) / 2];
                for (int i = 0; i < parents.Length; i++)
                {
                    if ((i & 4095) == 0) token.ThrowIfCancellationRequested();
                    parents[i] = i * 2 + 1 < leaves.Length ? Merge(leaves[i * 2], leaves[i * 2 + 1]) : leaves[i * 2];
                }
                levels.Add(parents);
                leaves = parents;
            }
        }
        _levels = levels.ToArray();
    }

    internal static bool StartsNewSegment(MicrosecondSignalSample[] samples, long? maxGap, int i)
    {
        if (i == 0 || !AnalysisChannelSnapshot.IsUsable(samples[i].Quality) ||
            !AnalysisChannelSnapshot.IsUsable(samples[i - 1].Quality)) return true;
        // Unsigned difference is exact for strictly ordered signed long timestamps.
        return maxGap is long limit && unchecked((ulong)samples[i].TimestampMicroseconds -
            (ulong)samples[i - 1].TimestampMicroseconds) > (ulong)limit;
    }

    internal AnalysisRangeSummary Query(int start, int end)
    {
        if (start < 0 || end < start || end > _samples.Length) throw new ArgumentOutOfRangeException(nameof(start));
        if (start == end) return AnalysisRangeSummary.Empty;
        int cursor = start;
        var result = AnalysisRangeSummary.Empty;
        int leftEnd = Math.Min(end, ((cursor + BlockSize - 1) / BlockSize) * BlockSize);
        if (leftEnd > cursor) { result = Scan(cursor, leftEnd); cursor = leftEnd; }
        // Select largest aligned power-of-two block completely inside the query.
        int fullEnd = end / BlockSize;
        int block = cursor / BlockSize;
        while (cursor + BlockSize <= end)
        {
            int level = 0;
            while (level + 1 < _levels.Length)
            {
                int nextSize = 1 << (level + 1);
                if (block % nextSize != 0 || block + nextSize > fullEnd) break;
                level++;
            }
            result = Merge(result, _levels[level][block >> level]);
            block += 1 << level;
            cursor = block * BlockSize;
        }
        if (cursor < end) result = Merge(result, Scan(cursor, end));
        return result;
    }

    private AnalysisRangeSummary Scan(int start, int end)
    {
        int first = -1, last = -1, min = -1, max = -1;
        var qualities = AnalysisQualityMask.None;
        bool discontinuity = false;
        for (int i = start; i < end; i++)
        {
            var sample = _samples[i];
            qualities |= (AnalysisQualityMask)(1 << (int)sample.Quality);
            discontinuity |= StartsNewSegment(_samples, _maxGap, i);
            if (!AnalysisChannelSnapshot.IsUsable(sample.Quality)) continue;
            if (first < 0) first = i;
            last = i;
            if (min < 0 || sample.Value < _samples[min].Value) min = i;
            if (max < 0 || sample.Value > _samples[max].Value) max = i;
        }
        return new(end - start, first, last, min, max, qualities, discontinuity);
    }

    private AnalysisRangeSummary Merge(AnalysisRangeSummary a, AnalysisRangeSummary b)
    {
        if (a.SampleCount == 0) return b;
        if (b.SampleCount == 0) return a;
        int min = a.MinimumIndex, max = a.MaximumIndex;
        if (b.MinimumIndex >= 0 && (min < 0 || _samples[b.MinimumIndex].Value < _samples[min].Value)) min = b.MinimumIndex;
        if (b.MaximumIndex >= 0 && (max < 0 || _samples[b.MaximumIndex].Value > _samples[max].Value)) max = b.MaximumIndex;
        return new(a.SampleCount + b.SampleCount,
            a.HasUsableSamples ? a.FirstUsableIndex : b.FirstUsableIndex,
            b.HasUsableSamples ? b.LastUsableIndex : a.LastUsableIndex,
            min, max, a.Qualities | b.Qualities, a.HasDiscontinuity || b.HasDiscontinuity);
    }
}
