using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class RegistryEntryTests
{
    [Fact]
    [Trait("Example", "E2")]
    public static void Define_LostHauler_RegistryListsItLostAndPaidOutYetItKeepsItsFittings()
    {
        var ship = Hauled.Ship(Hauled.Lost);
        var definition = Hauled.Definition(Hauled.Lost);

        Assert.EndsWith("lost with all hands, insurance paid out", ship.Plate.Entry, StringComparison.Ordinal);
        Assert.Equal(ship.Plate.Serial, PlateOf(Hauled.Lost).Signs[0].Text);
        Assert.Contains(definition.Parts, part => part.Look == "breaker");
        Assert.Contains(definition.Parts, part => part.Look == "valve");
    }

    [Fact]
    public static void Define_HonestHauler_ItsOwnSerialLooksUpAsWrittenOffAndDumpedInTheRing()
    {
        var ship = Hauled.Ship(Hauled.Honest);

        Assert.EndsWith("hauler, written off and dumped in the ring", ship.Plate.Entry, StringComparison.Ordinal);
        Assert.StartsWith($"{ship.Plate.Serial}, ", ship.Plate.Entry, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1, "HY-")]
    [InlineData(2, "MK-")]
    public static void Define_HaulersOwnSerial_NamesItsMakerAndItsSeed(int first, string prefix)
    {
        var own = Enumerable.Range(0, 400).Select(step => Hauled.Ship(first + (2 * step)))
            .First(ship => ship.Plate.Entry.EndsWith("dumped in the ring", StringComparison.Ordinal));

        Assert.Equal($"{prefix}{own.Seed:0000}", own.Plate.Serial);
    }

    [Fact]
    public static void Generate_Seeds1To600_AboutOneInSixIsSwappedAndOneInSixLost()
    {
        var plates = Enumerable.Range(1, 600).Select(seed => Hauled.Ship(seed).Plate).ToList();

        var swapped = plates.Count(plate => plate.Entry.Contains("new name", StringComparison.Ordinal));
        var lost = plates.Count(plate => plate.Entry.Contains("lost with", StringComparison.Ordinal));

        Assert.InRange(swapped, 60, 150);
        Assert.InRange(lost, 60, 150);
    }

    [Fact]
    public static void Define_SeedTwice_GivesTheSamePlate() =>
        Assert.Equal(Hauled.Ship(Hauled.Swapped).Plate, Hauled.Ship(Hauled.Swapped).Plate);

    private static PartDefinition PlateOf(int seed) =>
        Hauled.Definition(seed).Parts.Single(part => part.Id == "hull-serial-plate");
}
