using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// <see cref="ShipFiles.Chain"/>: keel, weld 0, plate, bolt 1, b-bracket, clip 2, a-lamp. Non-keel parts weigh 100 kg.
/// </summary>
public sealed class SeveringTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    [Fact]
    public static void Sever_LastJointToTheKeel_KeelSideStaysAndTheRestLeaves()
    {
        var split = Severing.Sever(Chain, new JointId(1), 0).Split;

        Assert.Equal(["keel", "plate"], split!.Staying.Select(id => id.Value));
        Assert.Equal(["a-lamp", "b-bracket"], split.Leaving.Select(id => id.Value));
    }

    [Fact]
    public static void Sever_AnyJoint_RemovesOnlyThatJoint()
    {
        var severance = Severing.Sever(Chain, new JointId(1), 0);

        Assert.Equal([0, 2], severance.Graph.Joints.Select(joint => joint.Id.Value));
        Assert.Equal(new JointId(1), severance.Severed.Id);
    }

    [Fact]
    public static void Sever_JointWithAnotherPathAround_NoSplit()
    {
        var second = ShipFiles.Joint(JointKind.Bolt, ("keel", "plate"), new Vector3(0.5f, 0.5f, 0));
        var looped = ShipFiles.Assemble(ShipFiles.With([], [second]));

        Assert.Null(Severing.Sever(looped, new JointId(0), 0).Split);
    }

    [Fact]
    public static void Sever_FreePiece_HeavierHalfStays()
    {
        var free = Severing.Sever(Chain, new JointId(0), 0).Graph;

        var split = Severing.Sever(free, new JointId(1), 0).Split;

        Assert.Equal(["a-lamp", "b-bracket"], split!.Staying.Select(id => id.Value));
        Assert.Equal(["plate"], split.Leaving.Select(id => id.Value));
    }

    [Fact]
    public static void Sever_FreePieceOfEqualHalves_HalfWithTheFirstIdStays()
    {
        var free = Severing.Sever(Chain, new JointId(1), 0).Graph;

        var split = Severing.Sever(free, new JointId(2), 0).Split;

        Assert.Equal(["a-lamp"], split!.Staying.Select(id => id.Value));
        Assert.Equal(["b-bracket"], split.Leaving.Select(id => id.Value));
    }

    [Fact]
    public static void Sever_WithSlag_HalfOnEachPartTheJointHeld()
    {
        var graph = Severing.Sever(Chain, new JointId(1), 4).Graph;

        Assert.Equal([0, 2, 0, 2], graph.Parts.Select(part => part.Slag));
    }

    [Fact]
    public static void Sever_UnknownJoint_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Severing.Sever(Chain, new JointId(9), 0));

    [Fact]
    public static void Sever_AnyJointAndSlag_ShipGainsExactlyTheSlag() =>
        Prop.ForAll(Gen.Choose(0, 2).Zip(Gen.Choose(0, 100)).ToArbitrary(), cut =>
        {
            var after = Severing.Sever(Chain, new JointId(cut.Item1), cut.Item2).Graph;
            return Math.Abs(Mass(after) - Mass(Chain) - cut.Item2) < 1e-9;
        }).QuickCheckThrowOnFailure();

    private static double Mass(StructureGraph graph) => graph.Parts.Sum(part => part.Mass);
}
