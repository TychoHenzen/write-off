using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>A plate a fire scorched stays scorched however a player cuts it up.</summary>
public sealed class SlicingMarksTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Slice_ScorchedPlate_BothHalvesStayScorched()
    {
        var plates = ShipFiles.KeelAndPlate.Parts;
        var ship = ShipFiles.KeelAndPlate with { Parts = [plates[0], plates[1] with { Marks = [PartMark.Scorched] }] };

        var sliced = Slicing.Slice(ShipFiles.Assemble(ship), Plates.AtX("plate", 0.5f), 0);

        Assert.Equal([PartMark.Scorched], sliced.Graph.Part(sliced.Part).Marks);
        Assert.Equal([PartMark.Scorched], sliced.Graph.Part(sliced.Offcut).Marks);
    }
}
