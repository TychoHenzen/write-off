using WriteOff.Core.Station;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class RegistryScreenTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Of_SwappedHalvorsenHauler_NamesTheShipAndListsItsHullPlateWithTheRegistrysEntry()
    {
        var ship = Hauled.Definition(Hauled.Swapped);
        var entry = Hauled.Ship(Hauled.Swapped).Plate.Entry;

        var lines = RegistryScreen.Of(ship).Split('\n');

        Assert.Equal(["REGISTRY", $"In the jaws: {ship.Name}", $"Hull plate: {entry}"], lines);
        Assert.Contains("Meridian Kinetic", lines[2], StringComparison.Ordinal);
        Assert.Contains("active under a new name", lines[2], StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_NoShipInTheJaws_SaysSo() =>
        Assert.Equal("REGISTRY\nNo ship in the jaws.", RegistryScreen.Of(null));

    [Fact]
    public static void Of_ShipWithoutAPlate_SaysItCarriesNone()
    {
        var ship = ShipFiles.KeelAndPlate;

        Assert.Equal(["REGISTRY", $"In the jaws: {ship.Name}", "No serial plate on this ship."],
            RegistryScreen.Of(ship).Split('\n'));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_ShipWithAHullPlateAndAnEnginePlate_ListsEachPlateInTheOrderOfTheShipsParts()
    {
        var hull = Hauled.Definition(Hauled.Swapped).Parts.Single(part => part.Id == "hull-serial-plate");
        var engine = Hauled.Definition(Hauled.Honest).Parts.Single(part => part.Id == "hull-serial-plate") with
        {
            Id = "engine-serial-plate",
        };
        var ship = ShipFiles.KeelAndPlate with { Parts = [engine, hull] };

        Assert.Equal(
            [
                "REGISTRY",
                $"In the jaws: {ship.Name}",
                $"Engine plate: {engine.Registry}",
                $"Hull plate: {hull.Registry}",
            ],
            RegistryScreen.Of(ship).Split('\n'));
        Assert.NotEqual(engine.Registry, hull.Registry);
    }

    [Fact]
    public static void Of_ShipWithAnotherPlateKind_LabelsEachByWhereItIsBolted()
    {
        var plate = Hauled.Definition(Hauled.Honest).Parts.Single(part => part.Id == "hull-serial-plate");
        var ship = ShipFiles.KeelAndPlate with { Parts = [plate with { Id = "engine-serial-plate" }] };

        Assert.Equal($"Engine plate: {plate.Registry}", RegistryScreen.Of(ship).Split('\n')[2]);
    }
}
