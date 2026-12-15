using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// Each part learns the spaces the hull closes in that it borders, which tell where the years in the ring mark it.
/// <see cref="ShipFiles.KeelAndPlate"/>'s plate spans y 0.5 to 0.6, over its keel, which reaches up to y 0.5.
/// </summary>
public sealed class WeatheringTests
{
    private static readonly Box Above = new(new(0, 1.1f, 0), new(2, 1, 2));
    private static readonly Box Far = new(new(0, 5, 0), new(2, 1, 2));

    [Fact]
    [Trait("Example", "E5")]
    public static void Assemble_ShipWithRooms_GivesEachPartOnlyTheRoomsItBorders()
    {
        var ship = ShipFiles.Assemble(ShipFiles.KeelAndPlate with { Indoors = [Above, Far] });

        Assert.Equal([Above], ship.Part(new PartId("plate")).Indoors);
        Assert.Empty(ship.Part(new PartId("keel")).Indoors);
    }

    [Fact]
    public static void Assemble_RoomsLeftOut_GivesNoPartAny()
    {
        var ship = ShipFiles.Assemble(ShipFiles.KeelAndPlate with { Indoors = null! });

        Assert.All(ship.Parts, part => Assert.Empty(part.Indoors));
    }

    [Fact]
    public static void Assemble_PressurisedLeftOut_GivesNoPartAny()
    {
        var ship = ShipFiles.Assemble(ShipFiles.KeelAndPlate with { Pressurised = null! });

        Assert.All(ship.Parts, part => Assert.Empty(part.Pressurised));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Slice_PlateUnderARoom_BothHalvesKeepTheRoom()
    {
        var ship = ShipFiles.Assemble(ShipFiles.KeelAndPlate with { Indoors = [Above] });

        var sliced = Slicing.Slice(ship, Plates.AtX("plate", 0.5f), 0);

        Assert.Equal([Above], sliced.Graph.Part(sliced.Part).Indoors);
        Assert.Equal([Above], sliced.Graph.Part(sliced.Offcut).Indoors);
    }

    [Fact]
    public static void Problems_FlatRoom_NamesItsNumberAndAxis()
    {
        var ship = ShipFiles.KeelAndPlate with { Indoors = [Above, Above with { Size = new(1, 1, 0) }] };

        Assert.Equal(["indoors 1.size.z must be above 0, was 0"], ship.Problems());
    }

    [Fact]
    public static void Problems_RoomsLeftOut_None() =>
        Assert.Empty((ShipFiles.KeelAndPlate with { Indoors = null! }).Problems());
}
