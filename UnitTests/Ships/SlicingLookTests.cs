using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>A plate drawn as one whole thing, such as a hatch, is not drawn as it once it is cut in two.</summary>
public sealed class SlicingLookTests
{
    [Fact]
    [Trait("Keeps", "slicing")]
    public static void Slice_PlateWithASliceLook_GivesBothHalvesThatLook()
    {
        var plates = ShipFiles.KeelAndPlate.Parts;
        var door = plates[1] with { Look = "hatch", SliceLook = "wall" };
        var ship = ShipFiles.KeelAndPlate with { Parts = [plates[0], door] };

        var sliced = Slicing.Slice(ShipFiles.Assemble(ship), Plates.AtX("plate", 0.5f), 0);

        Assert.Equal("wall", sliced.Graph.Part(sliced.Part).Look);
        Assert.Equal("wall", sliced.Graph.Part(sliced.Offcut).Look);
        Assert.Empty(sliced.Graph.Part(sliced.Offcut).SliceLook);
    }

    [Fact]
    [Trait("Keeps", "slicing")]
    public static void Slice_PlateWithNoSliceLook_KeepsItsLookOnBothHalves()
    {
        var plates = ShipFiles.KeelAndPlate.Parts;
        var ship = ShipFiles.KeelAndPlate with { Parts = [plates[0], plates[1] with { Look = "airlock" }] };

        var sliced = Slicing.Slice(ShipFiles.Assemble(ship), Plates.AtX("plate", 0.5f), 0);

        Assert.Equal("airlock", sliced.Graph.Part(sliced.Part).Look);
        Assert.Equal("airlock", sliced.Graph.Part(sliced.Offcut).Look);
    }
}
