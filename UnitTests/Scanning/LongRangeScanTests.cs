using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class LongRangeScanTests
{
    private static readonly Estimate Exact = new(10, 1);

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_MassRangeHoldsTheTrueMass()
    {
        var hauler = Scanned.Wreck(1);

        var mass = LongRangeScan.Of(hauler, Scanned.Scanner).Mass;

        Assert.InRange(hauler.Mass, mass.Low, mass.High);
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    [Trait("Example", "E7")]
    public static void Of_Hauler_EveryRangeHoldsItsTruth(int seed)
    {
        var wreck = Scanned.Wreck(seed);

        var scan = LongRangeScan.Of(wreck, Scanned.Scanner);

        Assert.InRange(wreck.Mass, scan.Mass.Low, scan.Mass.High);
        Assert.InRange(wreck.Length, scan.Length.Low, scan.Length.High);
        Assert.InRange(wreck.Width, scan.Width.Low, scan.Width.High);
        Assert.InRange(wreck.Age, scan.Age.Low, scan.Age.High);
        Assert.InRange(wreck.Power, scan.Power.Low, scan.Power.High);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_EveryReadingIsARangeNotAnExactValue()
    {
        var scan = LongRangeScan.Of(Scanned.Wreck(1), Scanned.Scanner);

        Assert.All([scan.Mass, scan.Length, scan.Width, scan.Age, scan.Power], reading => Assert.True(
            reading.GiveOrTake > 0,
            $"a reading of {reading.Reading} has no error bars"));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_MassGiveOrTakeIsAtLeastATenthOfTheTrueMass()
    {
        var hauler = Scanned.Wreck(1);

        var mass = LongRangeScan.Of(hauler, Scanned.Scanner).Mass;

        // ASSUMPTION: the example's "mass 1,400 t, give or take 200 t" is about a seventh; a tenth is the least that
        // still reads as an estimate rather than the exact mass the player only learns by opening the ship.
        Assert.True(
            mass.GiveOrTake >= hauler.Mass / 10,
            $"mass reads {mass.Reading:0} kg, give or take {mass.GiveOrTake:0} kg of {hauler.Mass:0} kg");
    }

    [Fact]
    public static void Of_SameWreckTwice_ReadsTheSame()
    {
        var first = LongRangeScan.Of(Scanned.Wreck(2), Scanned.Scanner);

        var second = LongRangeScan.Of(Scanned.Wreck(2), Scanned.Scanner);

        Assert.Equal(first, second);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_ExamplesMass_ReadsInTheExamplesWords()
    {
        var scan = new LongRangeScan(new Estimate(1_400_000, 200_000), Exact, Exact, Exact, Exact);

        Assert.Equal("mass 1,400 t, give or take 200 t", scan.Lines[0]);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_Hauler_NamesEachReadingWithItsGiveOrTake()
    {
        var lines = LongRangeScan.Of(Scanned.Wreck(1), Scanned.Scanner).Lines;

        Assert.Collection(
            lines,
            line => Assert.Matches("^mass [0-9,]+ t, give or take [0-9,]+ t$", line),
            line => Assert.Matches("^silhouette length [0-9]+ m, give or take [0-9]+ m$", line),
            line => Assert.Matches("^silhouette width [0-9]+ m, give or take [0-9]+ m$", line),
            line => Assert.Matches("^rough age [0-9]+ years, give or take [0-9]+ years$", line),
            line => Assert.Matches("^power signature [0-9]+ kW, give or take [0-9]+ kW$", line));
    }
}
