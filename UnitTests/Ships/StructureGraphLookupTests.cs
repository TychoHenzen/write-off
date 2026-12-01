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

    [Theory]
    [InlineData("plate", true)]
    [InlineData("nose", false)]
    public static void Has_PartId_WhetherTheShipHasIt(string part, bool expected) =>
        Assert.Equal(expected, Chain.Has(new PartId(part)));

    [Fact]
    public static void PieceOf_ConnectedShip_HoldsEveryPartInIdOrder() =>
        Assert.Equal(
            ["a-lamp", "b-bracket", "keel", "plate"],
            Chain.PieceOf(new PartId("plate")).Parts.Select(part => part.Id.Value));
}
