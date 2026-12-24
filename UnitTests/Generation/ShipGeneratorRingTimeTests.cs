using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorRingTimeTests
{
    private static readonly string[] DarkLooks = ["engine-bell", "bridge-window"];

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AHaulerAdrift_PitsEveryPlateButADarkOneAndNothingElse()
    {
        var parts = Hauled.Definition(Hauled.Unburnt).Parts;

        var plates = parts.Where(part => part.Kind == PartKind.Plate && !DarkLooks.Contains(part.Look)).ToList();
        Assert.Contains(plates, plate => plate.Id == "bow-wall");
        Assert.Contains(plates, plate => plate.Id.Contains("-deck", StringComparison.Ordinal));
        Assert.Contains(plates, plate => plate.Id.Contains("-airlock-", StringComparison.Ordinal));
        AssertOnlyTheseCarry(PartMark.Pitted, plates, parts);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AHaulerAdrift_CrustsEveryPlateButADarkOneWithIceAndNothingElse()
    {
        var parts = Hauled.Definition(Hauled.Unburnt).Parts;

        var plates = parts.Where(part => part.Kind == PartKind.Plate && !DarkLooks.Contains(part.Look)).ToList();
        AssertOnlyTheseCarry(PartMark.IceCrust, plates, parts);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Assemble_AHaulerAdrift_GivesEveryPlateTheOneOrTwoRoomsItBorders()
    {
        var walls = Hauled.BoxParts(Hauled.Unburnt).Select(part => new PartId(part.Id)).ToHashSet();
        var parts = Hauled.Graph(Hauled.Unburnt).Parts;
        var plates = parts.Where(part => part.Kind == PartKind.Plate && walls.Contains(part.Id));

        Assert.All(plates, plate => Assert.InRange(plate.Indoors.Count, 1, 2));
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
        AssertOnlyTheseCarry(PartMark.FrozenLeak, pipes, parts);
    }

    private static void AssertOnlyTheseCarry(
        PartMark mark, List<PartDefinition> marked, IEnumerable<PartDefinition> parts)
    {
        Assert.All(marked, part => Assert.Contains(mark, part.Marks));
        Assert.All(parts.Except(marked), part => Assert.DoesNotContain(mark, part.Marks));
    }
}
