using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>What the torn console pays in the bins, and what the grapple leaves alone, by the shipped files.</summary>
public sealed class HaulerTornWorthTests
{
    private static readonly BinTerms Terms = new(Shipped.Grades, Shipped.Prices);

    [Fact]
    [Trait("Example", "E13")]
    public static void Bin_ElectronicsOfTheTornConsole_WorthTenPercentLess()
    {
        var torn = Pulls.On(Pulls.Driven(Shipped.Hauler(), "console", 1), "console", 1);
        var untorn = Pulls.Driven(Shipped.Hauler(), "console", 2);

        Assert.Equal("Worth 216 credits", WorthOfElectronics(torn));
        Assert.Equal("Worth 240 credits", WorthOfElectronics(untorn));
    }

    [Fact]
    public static void Keeps_PlateAndFrameJoinedToTheShip_HeldByTheBeams() =>
        Assert.All(
            ["hull-port-1", "ring1-floor"],
            part => Assert.Equal(
                HookVerdict.HeldByBeams,
                GrappleSight.Of(Shipped.Hauler(), Pulls.Aimed(Shipped.Hauler(), part), Pulls.Tunables).Verdict));

    [Fact]
    public static void Keeps_ConsoleFreedWithTheDriver_ItsConditionAndScrapValue() =>
        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(Pulls.Driven(Shipped.Hauler(), "console", 2), "console")[^1]);

    // The sign of the electronics bin once the part's electronics, 60 kg for the console, lie in it.
    private static string WorthOfElectronics(StructureGraph ship)
    {
        var stripped = Benches.Strip(ship, new PartId("console"));
        var block = stripped.Components.Select(stripped.Graph.Part)
            .Single(part => part.Composition[0].MaterialId == "electronics");
        var contents = new BinContents { Pieces = [new Piece([block])] };

        var report = BinReport.Of(Drops.Bin("electronics", 0), contents, Terms);

        return report.Text.Split('\n')[^1];
    }
}
