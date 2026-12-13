using Avalonia.Media;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9StripChartPerformanceTests
{
    [Fact]
    public void BulkRingCopiesMatchSequentialAppendAcrossWrapAndResize()
    {
        var random = new Random(9324);
        var ring = new BoundedSampleCollection();
        var reference = new BoundedSampleCollection();
        var sequence = 0;
        for (var iteration = 0; iteration < 3000; iteration++)
        {
            var capacity = random.Next(1, 200);
            ring.TrimToCapacity(capacity);
            reference.TrimToCapacity(capacity);
            var samples = new SignalSample[random.Next(0, 300)];
            for (var index = 0; index < samples.Length; index++)
            {
                samples[index] = new(sequence, sequence % 73, (SignalQuality)(sequence % 4));
                sequence++;
                reference.Add(samples[index], capacity);
            }
            ring.AddRange(samples, capacity);
            Assert.Equal(reference.ToArray(), ring.ToArray());
            if (iteration % 47 == 0) { ring.Clear(); reference.Clear(); }
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(129)]
    [InlineData(257)]
    [InlineData(1000)]
    public void IntegerScratchPathsMatchSecondsAndDoNotAlias(int size)
    {
        var chart = new StripChartRecorder { MaxSamplesPerSeries = 257 };
        var integer = chart.AddSeries("I", "", Colors.Green);
        var seconds = chart.AddSeries("S", "", Colors.Blue);
        var data = Enumerable.Range(0, size).Select(i => new MicrosecondSignalSample(i * 123L, i)).ToArray();
        var converted = data.Select(s => new SignalSample(s.TimestampMicroseconds / 1_000_000.0, s.Value, s.Quality)).ToArray();
        Assert.Equal(chart.AddSamples(seconds, converted), chart.AddSamplesMicroseconds(integer, data));
        Assert.Equal(seconds.Samples.ToArray(), integer.Samples.ToArray());
        var snapshot = integer.Samples.ToArray();
        // A subsequent rental/append to another series must not change retained history.
        Assert.True(chart.AddSamplesMicroseconds(seconds,
            Enumerable.Range(0, 512).Select(i => new MicrosecondSignalSample(1_000_000L + i, -i)).ToArray()).IsAccepted);
        Assert.Equal(snapshot, integer.Samples.ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(200)]
    [InlineData(499)]
    public void RejectedLargeBatchPreservesHistoryAndClock(int invalidIndex)
    {
        var chart = new StripChartRecorder { MaxSamplesPerSeries = 200 };
        var series = chart.AddSeries("A", "", Colors.Green);
        Assert.True(chart.AddSampleMicroseconds(series, 0, 5));
        var samples = Enumerable.Range(1, 500).Select(i => new MicrosecondSignalSample(i, i)).ToArray();
        samples[invalidIndex] = samples[invalidIndex] with { Value = double.NaN };
        var result = chart.AddSamplesMicroseconds(series, samples);
        Assert.Equal(StripChartBatchStatus.InvalidValue, result.Status);
        Assert.Equal(invalidIndex, result.RejectedIndex);
        Assert.Single(series.Samples);
        Assert.Equal(5, series.Samples[0].Value);
        Assert.Equal(0, chart.LatestTimeSeconds);
        samples[invalidIndex] = samples[invalidIndex] with { Value = 9 };
        Assert.True(chart.AddSamplesMicroseconds(series, samples).IsAccepted);
        Assert.Equal(200, series.Samples.Count);
    }
}
