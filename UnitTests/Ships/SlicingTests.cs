using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// <see cref="ShipFiles.Chain"/>'s plate is 2 m square, from -1 to 1 along X and Z, with both its joints at its
/// middle. <see cref="Cornered"/> adds parts at its +X corners: c-clamp bolted on by joint 1 with the plate first,
/// d-dog by joint 2 with the plate second, and e-eye clipped onto c-clamp by joint 3.
/// </summary>
public sealed class SlicingTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    private static readonly StructureGraph Cornered = ShipFiles.Assemble(ShipFiles.With(
        [
            ShipFiles.Box("c-clamp", new(0.8f, 0.65f, 0.8f), new(0.2f, 0.1f, 0.2f)),
            ShipFiles.Box("d-dog", new(0.8f, 0.65f, -0.8f), new(0.2f, 0.1f, 0.2f)),
            ShipFiles.Box("e-eye", new(0.8f, 0.75f, 0.8f), new(0.1f, 0.1f, 0.1f)),
        ],
        [
            ShipFiles.Joint(JointKind.Bolt, ("plate", "c-clamp"), new(0.8f, 0.6f, 0.8f)),
            ShipFiles.Joint(JointKind.Bolt, ("d-dog", "plate"), new(0.8f, 0.6f, -0.8f)),
            ShipFiles.Joint(JointKind.Clip, ("c-clamp", "e-eye"), new(0.8f, 0.7f, 0.8f)),
        ]));

    [Fact]
    public static void Slice_AcrossThePlate_GainsExactlyOnePart()
    {
        var sliced = Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 0);

        Assert.Equal(Chain.Parts.Count + 1, sliced.Graph.Parts.Count);
        Assert.Equal(new PartId("plate"), sliced.Part);
        Assert.Equal(new PartId("plate-cut1"), sliced.Offcut);
    }

    [Fact]
    public static void Slice_AcrossThePlate_StopsAtItsEdgeSoNoOtherPartOrJointChanges()
    {
        var after = Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 0).Graph;

        Assert.Equal(Chain.Parts.Where(Untouched), after.Parts.Where(Untouched));
        Assert.Equal(Chain.Joints, after.Joints);
    }

    [Fact]
    public static void Slice_HalfWithNoJoint_FloatsFree() =>
        Assert.Equal(["plate-cut1"], Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 0).Split!.Leaving.Select(Name));

    [Fact]
    public static void Slice_JointsOnTheOffcutsSide_GoWithTheOffcut()
    {
        var sliced = Slicing.Slice(Cornered, Plates.AtX("plate", 0.5f), 0);

        Assert.Equal(
            ["keel-plate", "plate-cut1-c-clamp", "d-dog-plate-cut1", "c-clamp-e-eye"],
            sliced.Graph.Joints.Select(joint => $"{joint.A}-{joint.B}"));
        Assert.Equal(["c-clamp", "d-dog", "e-eye", "plate-cut1"], sliced.Split!.Leaving.Select(Name));
    }

    [Fact]
    public static void Slice_JointOnTheCut_GoesWithTheFrontHalf()
    {
        var forward = new PartSlice(new PartId("plate"), new Plane(-Vector3.UnitX, 0.8f));

        Assert.Equal("plate-cut1", Slicing.Slice(Cornered, Plates.AtX("plate", 0.8f), 0).Graph.Joints[1].A.Value);
        Assert.Equal("plate", Slicing.Slice(Cornered, forward, 0).Graph.Joints[1].A.Value);
    }

    [Fact]
    public static void Slice_SamePlateTwice_NextFreeId()
    {
        var once = Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 0).Graph;

        Assert.Equal(new PartId("plate-cut2"), Slicing.Slice(once, Plates.AtX("plate", -0.5f), 0).Offcut);
    }

    [Fact]
    public static void Cut_TheKeel_Null() => Assert.Null(Slicing.Cut(Chain, Plates.AtX("keel", 0)));

    [Fact]
    public static void Cut_NotAPlate_Null()
    {
        var parts = Chain.Parts.Select(part => part.Id.Value == "plate" ? part with { Kind = PartKind.Frame } : part);

        Assert.Null(Slicing.Cut(new StructureGraph(Chain.Keel, parts, Chain.Joints), Plates.AtX("plate", 0)));
    }

    [Fact]
    public static void Slice_PlaneBesideThePlate_Throws() =>
        Assert.Throws<ArgumentException>(() => Slicing.Slice(Chain, Plates.AtX("plate", 5), 0));

    private static bool Untouched(Part part) => !part.Id.Value.StartsWith("plate", StringComparison.Ordinal);

    private static string Name(PartId id) => id.Value;
}
