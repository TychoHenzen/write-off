using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The hand-built hauler assembles, and every hauler sits in the bay as the bay file expects.</summary>
public sealed class HaulerFileTests
{
    private static readonly StructureGraph Hauler = ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    [Fact]
    public static void HaulerJson_Assembles_WithEveryPartKindAndJointKind()
    {
        Assert.Equal(Enum.GetValues<PartKind>(), Hauler.Parts.Select(part => part.Kind).Distinct().Order());
        Assert.Equal(Enum.GetValues<JointKind>(), Hauler.Joints.Select(joint => joint.Kind).Distinct().Order());
    }

    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void Hauler_AtTheShipOrigin_FitsInsideTheBay(string name)
    {
        var corners = Haulers.Graph(name).Parts
            .SelectMany(part => part.Shape.Corners())
            .Select(corner => corner + Bay.ShipOrigin);
        var reach = corners.Select(Vector3.Abs).Aggregate(Vector3.Max);

        Assert.True(Vector3.Max(reach, Bay.InteriorSize / 2) == Bay.InteriorSize / 2, $"The hauler reaches {reach}.");
    }
}
