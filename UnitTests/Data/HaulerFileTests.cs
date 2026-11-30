using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The hand-built hauler assembles, and sits in the bay the way the bay file expects.</summary>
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

    [Fact]
    public static void HaulerJson_AtTheShipOrigin_FitsInsideTheBay()
    {
        var corners = Hauler.Parts.SelectMany(part => part.Shape.Corners()).Select(corner => corner + Bay.ShipOrigin);
        var reach = corners.Select(Vector3.Abs).Aggregate(Vector3.Max);

        Assert.True(Vector3.Max(reach, Bay.InteriorSize / 2) == Bay.InteriorSize / 2, $"The hauler reaches {reach}.");
    }

    [Fact]
    public static void HaulerJson_Keel_JawsStandOnTheFloor()
    {
        var pedestal = Bay.JawsAround(Hauler.Part(Hauler.Keel).Shape.Bounds())[0];

        Assert.Equal(-Bay.InteriorSize.Y / 2, pedestal.Center.Y - (pedestal.Size.Y / 2), 4);
    }
}
