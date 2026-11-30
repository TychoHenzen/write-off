using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class StructureGraphTests
{
    private static readonly StructureGraph Chain = ShipFiles.Assemble(ShipFiles.With(
        [ShipFiles.Box("b-bracket", new(0, 0.75f, 0), new(0.2f, 0.3f, 0.2f)),
            ShipFiles.Box("a-lamp", new(0, 1, 0), new(0.2f, 0.2f, 0.2f))],
        [ShipFiles.Joint(JointKind.Bolt, ("plate", "b-bracket"), new(0, 0.6f, 0)),
            ShipFiles.Joint(JointKind.Clip, ("b-bracket", "a-lamp"), new(0, 0.9f, 0))]));

    [Fact]
    public static void Parts_AnyFileOrder_SortedById() =>
        Assert.Equal(["a-lamp", "b-bracket", "keel", "plate"], Chain.Parts.Select(part => part.Id.Value));

    [Fact]
    public static void Joints_AnyFileOrder_SortedByNumber() =>
        Assert.Equal([0, 1, 2], Chain.Joints.Select(joint => joint.Id.Value));

    [Fact]
    public static void ConnectedTo_Chain_ReachesEveryLinkedPart() =>
        Assert.Equal(4, Chain.ConnectedTo(new PartId("a-lamp")).Count);

    [Fact]
    public static void ConnectedTo_NoJoints_OnlyThePartItself()
    {
        var unjoined = new StructureGraph(Chain.Keel, Chain.Parts, []);

        Assert.Equal([Chain.Keel], unjoined.ConnectedTo(Chain.Keel));
    }

    [Fact]
    public static void Part_KnownId_ReturnsThePart() =>
        Assert.Equal(PartKind.Plate, Chain.Part(new PartId("a-lamp")).Kind);

    [Fact]
    public static void Constructor_UnknownKeel_Throws() =>
        Assert.Throws<ArgumentException>(() => new StructureGraph(new PartId("nose"), Chain.Parts, Chain.Joints));

    [Fact]
    public static void Constructor_RepeatedPart_Throws() =>
        Assert.Throws<ArgumentException>(() => new StructureGraph(Chain.Keel, [.. Chain.Parts, Chain.Parts[0]], []));

    public static TheoryData<string, string> BadEnds { get; } = new()
    {
        { "keel", "nose" },
        { "nose", "keel" },
        { "keel", "keel" },
    };

    [Theory]
    [MemberData(nameof(BadEnds))]
    public static void Constructor_JointToUnknownPartOrItself_Throws(string a, string b)
    {
        var joint = new Joint
        {
            Id = new JointId(9),
            Kind = JointKind.Weld,
            A = new PartId(a),
            B = new PartId(b),
            Position = Vector3.Zero,
        };

        Assert.Throws<ArgumentException>(() => new StructureGraph(Chain.Keel, Chain.Parts, [joint]));
    }
}
