using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorRingTimeTests
{
    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AHaulerAdrift_PitsEveryPlateThatFacesSpaceAndNothingInside()
    {
        var parts = Hauled.Definition(Hauled.Unburnt).Parts;

        var outside = parts.Where(FacesSpace).ToList();
        Assert.Contains(outside, plate => plate.Id == "bow-wall");
        Assert.Contains(outside, plate => plate.Id.Contains("-airlock-", StringComparison.Ordinal));
        Assert.All(outside, plate => Assert.Contains(PartMark.Pitted, plate.Marks));
        Assert.All(parts.Except(outside), part => Assert.DoesNotContain(PartMark.Pitted, part.Marks));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AHaulerAdrift_CrustsEveryPlateThatFacesSpaceWithIceAndNothingInside()
    {
        var parts = Hauled.Definition(Hauled.Unburnt).Parts;

        var outside = parts.Where(FacesSpace).ToList();
        Assert.All(outside, plate => Assert.Contains(PartMark.IceCrust, plate.Marks));
        Assert.All(parts.Except(outside), part => Assert.DoesNotContain(PartMark.IceCrust, part.Marks));
    }

    // Every plate of a hauler faces space on one side, save its decks ("<room>-deck...") and the walls between its
    // rooms ("wall<n>-..."), which stand inside it: the hull's sides and roofs, its bow and stern walls and the
    // airlocks that stand out from it.
    private static bool FacesSpace(PartDefinition part) =>
        part.Kind == PartKind.Plate
        && !part.Id.Contains("-deck", StringComparison.Ordinal)
        && !(part.Id.StartsWith("wall", StringComparison.Ordinal) && char.IsAsciiDigit(part.Id[4]));
}
