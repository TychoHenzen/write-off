using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class ShipAssemblyTests
{
    [Fact]
    public static void Assemble_KeelAndPlate_PullsEveryFaceInByTheClearance()
    {
        var keel = ShipFiles.Assemble(ShipFiles.KeelAndPlate).Part(new PartId("keel"));

        var bounds = keel.Shape.Bounds();

        AssertVector.Near(Vector3.Zero, bounds.Center);
        AssertVector.Near(new(0.98f, 0.98f, 9.98f), bounds.Size);
    }

    [Fact]
    public static void Assemble_TankWithFluids_PartHoldsThem() =>
        Assert.Equal(Tanks.Tank.Fluids, Tanks.Ship.Part(Tanks.TankId).Fluids);

    [Fact]
    public static void Assemble_FluidListNull_PartHoldsNone()
    {
        var bolt = ShipFiles.Joint(JointKind.Bolt, ("plate", "tank"), new(0, 0.6f, 0));
        var ship = ShipFiles.With([Tanks.Tank with { Fluids = null! }], [bolt]);

        Assert.Empty(ShipFiles.Assemble(ship).Part(Tanks.TankId).Fluids);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Assemble_ScorchedPlate_PartCarriesTheScorch()
    {
        var ship = MarkedPlate([PartMark.Scorched]);

        Assert.Equal([PartMark.Scorched], ShipFiles.Assemble(ship).Part(new PartId("plate")).Marks);
    }

    [Fact]
    public static void Assemble_MarkListNull_PartCarriesNone() =>
        Assert.Empty(ShipFiles.Assemble(MarkedPlate(null!)).Part(new PartId("plate")).Marks);

    [Fact]
    public static void Assemble_KeelAndPlate_KeepsTheJointAsWritten()
    {
        var joint = Assert.Single(ShipFiles.Assemble(ShipFiles.KeelAndPlate).Joints);

        Assert.Equal(new JointId(0), joint.Id);
        Assert.Equal(JointKind.Weld, joint.Kind);
        Assert.Equal(new PartId("plate"), joint.Other(new PartId("keel")));
        AssertVector.Near(new(0, 0.5f, 0), joint.Position);
    }

    [Fact]
    public static void Assemble_JointAwayFromAPart_NamesTheJointAndTheGap()
    {
        var ship = ShipFiles.With([], [ShipFiles.Joint(JointKind.Bolt, ("keel", "plate"), new(0, 0.5f, 3))]);

        var error = Assert.Throws<InvalidDataException>(() => ShipFiles.Assemble(ship));

        Assert.Equal("test.json: joint 1 is 2.01 m from plate", error.Message);
    }

    [Fact]
    public static void Assemble_PartWithNoJoints_SaysItIsNotConnected()
    {
        var ship = ShipFiles.With([ShipFiles.Box("loose", new(0, 3, 0), new(1, 1, 1))], []);

        var error = Assert.Throws<InvalidDataException>(() => ShipFiles.Assemble(ship));

        Assert.Equal("test.json: not connected to the keel: loose", error.Message);
    }

    [Fact]
    public static void Assemble_PartThinnerThanTheGap_NamesIt()
    {
        var ship = ShipFiles.With([ShipFiles.Box("foil", new(0, 3, 0), new(1, 0.02f, 1))], []);

        var error = Assert.Throws<InvalidDataException>(() => ShipFiles.Assemble(ship));

        Assert.Equal("test.json: foil is thinner than twice the part clearance", error.Message);
    }

    private static ShipDefinition MarkedPlate(IReadOnlyList<PartMark> marks)
    {
        var parts = ShipFiles.KeelAndPlate.Parts;
        return ShipFiles.KeelAndPlate with { Parts = [parts[0], parts[1] with { Marks = marks }] };
    }
}
