using System.Globalization;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M15A2StackLightModelTests
{
    private static StackLightModule Module(string id = "a", string label = "RUN", int color = 3, int mode = 1, int quality = 0) =>
        new(id, label, (IndustrialLampColor)color, (StackLightMode)mode, (SignalQuality)quality);

    // All six modes crossed with four defined qualities and a foreign value.
    [Theory]
    [InlineData(0, 0, "Off", "OFF", "None", false)]
    [InlineData(1, 0, "On", "ON", "None", true)]
    [InlineData(2, 0, "FlashSlow", "FLASH SLOW", "None", true)]
    [InlineData(3, 0, "FlashFast", "FLASH FAST", "None", true)]
    [InlineData(4, 0, "Fault", "FAULT", "Cross", false)]
    [InlineData(5, 0, "Unknown", "UNKNOWN", "Slash", false)]
    [InlineData(0, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(1, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(2, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(3, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(4, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(5, 1, "Uncertain", "UNCERTAIN", "Slash", false)]
    [InlineData(0, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(1, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(2, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(3, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(4, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(5, 2, "BadSignal", "BAD SIGNAL", "Cross", false)]
    [InlineData(0, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(1, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(2, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(3, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(4, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(5, 3, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(0, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(1, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(2, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(3, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(4, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    [InlineData(5, 99, "Unavailable", "UNAVAILABLE", "Slash", false)]
    public void EffectivePresentationPreservesRawModeAndQuality(int mode, int quality, string status, string caption, string marker, bool lit)
    {
        var module = Module(mode: mode, quality: quality);
        Assert.Equal(mode, (int)module.Mode); Assert.Equal(quality, (int)module.Quality);
        Assert.Equal(status, module.Status.ToString()); Assert.Equal(marker, module.Marker.ToString());
        Assert.Equal(caption, ReadoutStrings.StackLight(module.Status, CultureInfo.InvariantCulture));
        Assert.Equal(caption, ReadoutStrings.StackLight(module.Status, CultureInfo.GetCultureInfo("it-IT")));
        Assert.Equal(lit, module.IsLit(false, false, false));
        Assert.Equal(lit, module.IsLit(false, true, true));
        Assert.Equal(lit, module.IsLit(true, true, true));
        Assert.Equal(lit && mode is not (2 or 3), module.IsLit(true, false, false));
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)]
    public void ValidCountsPreserveExactOrder(int count)
    {
        var input = Enumerable.Range(0, count).Reverse().Select(i => Module(id: $"{i}")).ToArray();
        var snapshot = new StackLightSnapshot(input);
        Assert.Equal(input, snapshot.Modules.ToArray());
    }

    [Theory]
    [InlineData(0)] [InlineData(6)]
    public void RejectsInvalidCount(int count) => Assert.Throws<ArgumentException>(() =>
        new StackLightSnapshot(Enumerable.Range(0, count).Select(i => Module(id: $"{i}"))));

    [Theory]
    [InlineData("", "A")] [InlineData(" ", "A")] [InlineData("a", "")] [InlineData("a", " ")]
    public void RejectsBlankIdentityOrLabel(string id, string label) => Assert.Throws<ArgumentException>(() => Module(id, label));

    [Theory]
    [InlineData(-1, 0)] [InlineData(99, 0)] [InlineData(0, -1)] [InlineData(0, 99)]
    public void RejectsForeignColorOrMode(int color, int mode) => Assert.Throws<ArgumentOutOfRangeException>(() => Module(color: color, mode: mode));

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)]
    public void EveryExistingColorIsIndependentOfMode(int color)
    {
        var module = Module(color: color);
        Assert.Equal(color, (int)module.Color);
        Assert.True(module.IsLit(false, false, false));
    }

    [Fact]
    public void DefaultIsUnavailableNotAnObservedOff()
    {
        var m = Assert.Single(StackLightSnapshot.Default.Modules);
        Assert.Equal("default", m.Id); Assert.Equal("MODULE 1", m.Label);
        Assert.Equal(IndustrialLampColor.White, m.Color); Assert.Equal(StackLightMode.Off, m.Mode);
        Assert.Equal(SignalQuality.Unavailable, m.Quality); Assert.Equal(StackLightStatus.Unavailable, m.Status);
        Assert.False(m.IsLit(true, true, true));
        Assert.False(StackLightSnapshot.Default.HasSlowFlash); Assert.False(StackLightSnapshot.Default.HasFastFlash);
    }

    [Fact]
    public void DefensiveCopyCannotBeMutated()
    {
        var original = Module(); var source = new[] { original };
        var snapshot = new StackLightSnapshot(source); source[0] = Module(id: "b");
        Assert.Same(original, Assert.Single(snapshot.Modules));
        Assert.Throws<NotSupportedException>(() => ((IList<StackLightModule>)snapshot.Modules)[0] = source[0]);
    }

    [Fact]
    public void RejectsNullInputsAndDuplicates()
    {
        Assert.Throws<ArgumentNullException>(() => new StackLightSnapshot(null!));
        Assert.Throws<ArgumentException>(() => new StackLightSnapshot([Module(), null!]));
        Assert.Throws<ArgumentException>(() => new StackLightSnapshot([Module(), Module(label: "OTHER")]));
        Assert.Throws<ArgumentNullException>(() => Module(id: null!));
        Assert.Throws<ArgumentNullException>(() => Module(label: null!));
    }

    [Fact]
    public void DuplicateLabelsAndColorsAllowedAndIdIsOrdinal()
    {
        var snapshot = new StackLightSnapshot([Module("a"), Module("A")]);
        Assert.Equal(new[] { "a", "A" }, snapshot.Modules.Select(m => m.Id).ToArray());
    }

    [Fact]
    public void ReplacementAndRejectionDoNotMutatePriorSnapshot()
    {
        var original = new StackLightSnapshot([Module("a"), Module("b"), Module("c")]);
        var current = original;
        Assert.Throws<ArgumentException>(() => { current = new StackLightSnapshot([]); });
        Assert.Same(original, current);
        current = new StackLightSnapshot([original.Modules[2], original.Modules[0]]);
        Assert.Equal(new[] { "c", "a" }, current.Modules.Select(m => m.Id).ToArray());
        Assert.Equal(new[] { "a", "b", "c" }, original.Modules.Select(m => m.Id).ToArray());
    }

    [Fact]
    public void IndependentPhasesDoNotAffectOtherModulesOrSummary()
    {
        var snapshot = new StackLightSnapshot([Module("a", "SLOW", mode: 2), Module("b", "FAST", mode: 3),
            Module("c", "RUN"), Module("d", "FAULT", mode: 4), Module("e", "STALE", mode: 3, quality: 2)]);
        var summary = snapshot.StatusSummary;
        Assert.Equal("SLOW: FLASH SLOW (GOOD); FAST: FLASH FAST (GOOD); RUN: ON (GOOD); FAULT: FAULT (GOOD); STALE: BAD SIGNAL (BAD)", summary);
        Assert.True(snapshot.HasSlowFlash); Assert.True(snapshot.HasFastFlash);
        Assert.Equal(new[] { true, false, true, false, false }, snapshot.Modules.Select(m => m.IsLit(true, true, false)).ToArray());
        Assert.Equal(new[] { false, true, true, false, false }, snapshot.Modules.Select(m => m.IsLit(true, false, true)).ToArray());
        Assert.Equal(new[] { true, true, true, false, false }, snapshot.Modules.Select(m => m.IsLit(false, false, false)).ToArray());
        Assert.Equal(summary, snapshot.StatusSummary);
    }

    [Fact]
    public void NonGoodFlashDoesNotDemandAnyPhase()
    {
        var snapshot = new StackLightSnapshot([Module("a", mode: 2, quality: 1), Module("b", mode: 3, quality: 99)]);
        Assert.False(snapshot.HasSlowFlash); Assert.False(snapshot.HasFastFlash);
        Assert.All(snapshot.Modules, m => Assert.False(m.IsLit(true, true, true)));
    }

    [Fact]
    public void EnumerationIsBoundedAtSix()
    {
        var count = 0;
        IEnumerable<StackLightModule> Endless()
        {
            while (true) yield return Module(id: (++count).ToString(CultureInfo.InvariantCulture));
        }
        Assert.Throws<ArgumentException>(() => new StackLightSnapshot(Endless()));
        Assert.Equal(6, count);
    }
}
