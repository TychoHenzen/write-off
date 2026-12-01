using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class StructureGraphLookupTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    [Fact]
    public static void Joint_KnownId_ReturnsTheJoint() =>
        Assert.Equal(JointKind.Clip, Chain.Joint(new JointId(2)).Kind);

    [Fact]
    public static void Joint_UnknownId_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Chain.Joint(new JointId(7)));

    [Fact]
    public static void JointsOf_PartWithTwoJoints_BothInIdOrder() =>
        Assert.Equal([1, 2], Chain.JointsOf(new PartId("b-bracket")).Select(joint => joint.Id.Value));

    [Fact]
    public static void Has_PartOfTheShip_True() => Assert.True(Chain.Has(new PartId("plate")));

    [Fact]
    public static void Has_UnknownPart_False() => Assert.False(Chain.Has(new PartId("nose")));

    [Fact]
    public static void PieceOf_ConnectedShip_HoldsEveryPartInIdOrder() =>
        Assert.Equal(
            ["a-lamp", "b-bracket", "keel", "plate"],
            Chain.PieceOf(new PartId("plate")).Parts.Select(part => part.Id.Value));
}
