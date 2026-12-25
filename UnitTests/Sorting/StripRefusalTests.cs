using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>What the strip bench takes, and how long the test bench's rule says it works.</summary>
public sealed class StripRefusalTests
{
    [Fact]
    public static void Refusal_LoneDrainedPartOfTwoMaterials_None() =>
        Assert.Null(StripBench.Refusal(new Piece([Benches.Panel])));

    [Fact]
    public static void Refusal_StillJoined_CountsTheOtherParts() =>
        Assert.Equal(
            "panel is still joined to 1 part",
            StripBench.Refusal(new Piece([Benches.Panel, Drops.Part("clip", 1, 0)])));

    [Fact]
    public static void Refusal_HoldsFluid_DrainItFirst() =>
        Assert.Equal("tank still holds 5 kg fuel; drain it first", StripBench.Refusal(new Piece([Benches.Tank])));

    [Fact]
    public static void Refusal_OneMaterial_BinItAsItIs() =>
        Assert.Equal("beam is all ferrous; bin it as it is", StripBench.Refusal(Drops.Lump("beam", 100, 0)));

    [Fact]
    public static void Step_PartOfOneMaterial_LeftAlone()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Benches.Ship(Drops.Part("beam", 100, 0));

        bench.Step(ship, [Benches.At(ship, "beam", 20)], 1);

        Assert.Null(bench.Work);
    }

    [Fact]
    public static void Seconds_Panel_SetupThenMassOverRate() =>
        Assert.Equal(7, Drops.Rules.StripBench.Seconds(new Piece([Benches.Panel])));

    [Fact]
    public static void Problems_NoSetupAndNoRate_NamesBoth() =>
        Assert.Equal(
            ["strip_bench.setup must be above 0, was 0", "strip_bench.rate must be above 0, was -1"],
            (Drops.WithRecovery with { StripBench = Drops.Rules.StripBench with { Setup = 0, Rate = -1 } })
                .Problems());

    [Fact]
    public static void Problems_NoComponentSizes_NamesEach()
    {
        var sizeless = Drops.Rules.StripBench with { ComponentDensity = 0, ComponentMinSide = 0, ComponentGap = -1 };

        var problems = (Drops.WithRecovery with { StripBench = sizeless }).Problems();

        Assert.Equal(
            [
                "strip_bench.component_density must be above 0, was 0",
                "strip_bench.component_min_side must be above 0, was 0",
                "strip_bench.component_gap must be above 0, was -1",
            ],
            problems);
    }

    [Fact]
    public static void Constructor_NoBenchInTheFile_Throws() =>
        Assert.Throws<InvalidOperationException>(
            () => new StripBench(Drops.Rules with { DropPoints = [Drops.FerrousBin, Drops.AlloyBin] }));
}
