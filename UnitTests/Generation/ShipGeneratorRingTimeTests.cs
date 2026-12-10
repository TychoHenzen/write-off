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

    // ASSUMPTION: years adrift froze and split every fuel and coolant line, so each pipe of those lines has leaked
    // and wears its frozen fluid, because a seeded chance per line would change the ship of seed 1234 in a way the
    // committed snapshot cannot state before the code exists.
    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AHaulerAdrift_FreezesTheLeakedFluidOnEveryFuelAndCoolantPipeAndNothingElse()
    {
        var parts = Hauled.Definition(Hauled.Unburnt).Parts;

        var pipes = parts.Where(part => part.Look is "pipe-fuel" or "pipe-coolant").ToList();
        Assert.Contains(pipes, pipe => pipe.Look == "pipe-fuel");
        Assert.Contains(pipes, pipe => pipe.Look == "pipe-coolant");
        Assert.All(pipes, pipe => Assert.Contains(PartMark.FrozenLeak, pipe.Marks));
        Assert.All(parts.Except(pipes), part => Assert.DoesNotContain(PartMark.FrozenLeak, part.Marks));
    }

    // Every plate of a hauler faces space on one side, save its decks ("<room>-deck...") and the walls between its
    // rooms ("wall<n>-..."), which stand inside it: the hull's sides and roofs, its bow and stern walls and the
    // airlocks that stand out from it.
    private static bool FacesSpace(PartDefinition part) =>
        part.Kind == PartKind.Plate
        && !part.Id.Contains("-deck", StringComparison.Ordinal)
        && !(part.Id.StartsWith("wall", StringComparison.Ordinal) && char.IsAsciiDigit(part.Id[4]));
}
