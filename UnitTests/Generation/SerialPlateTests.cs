using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class SerialPlateTests
{
    private const string PlateId = "hull-serial-plate";

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_SwappedHalvorsenHauler_HullPlateReadsAMeridianSerialThatLooksUpAsActive()
    {
        var plate = PlateOf(Hauled.Swapped);

        var sign = Assert.Single(plate.Signs);
        Assert.StartsWith("MK-", sign.Text, StringComparison.Ordinal);
        Assert.StartsWith($"{sign.Text}, Meridian Kinetic hauler ", plate.Registry, StringComparison.Ordinal);
        Assert.Contains(", active under a new name, ", plate.Registry, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_SwappedHauler_ItsOldAndNewNamesDiffer()
    {
        var entry = Hauled.Ship(Hauled.Swapped).Plate.Entry;

        var names = entry.Split(" hauler ")[1].Split(", active under a new name, ");

        Assert.NotEqual(names[0], names[1]);
    }

    [Fact]
    public static void Define_AnyHauler_PlateIsBoltedToTheBowWallAndTheShipStillAssembles()
    {
        var graph = Hauled.Graph(Hauled.Swapped);

        var plate = graph.Parts.Single(part => part.Id.Value == PlateId);

        Assert.Equal(Hauled.Ship(Hauled.Swapped).Plate.Entry, plate.Registry);
        Assert.Contains(graph.Joints, joint => joint.Holds(plate.Id) && joint.Kind == JointKind.Bolt);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_AnyHauler_PlateReadsFromTheSternSideInsideTheBridge()
    {
        var definition = Hauled.Definition(Hauled.Swapped);
        var plate = definition.Parts.Single(part => part.Id == PlateId);
        var bow = definition.Parts.Single(part => part.Id == "bow-wall");

        Assert.Equal(SignFacing.Aft, plate.Signs[0].Facing);
        Assert.True(plate.Center.Z > bow.Center.Z);
        Assert.True(plate.Signs[0].At.Z > plate.Center.Z);
    }

    private static PartDefinition PlateOf(int seed) => Hauled.Definition(seed).Parts.Single(part => part.Id == PlateId);
}
