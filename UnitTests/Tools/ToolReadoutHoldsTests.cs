using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The panel's Holds line on a piece of several parts that hold the same fluid.</summary>
public sealed class ToolReadoutHoldsTests
{
    private static readonly Fluid Coolant = new("coolant");

    [Fact]
    public static void Of_PieceOfTwoDrivesWithCoolantAndAFuelTank_NamesCoolantOnceWithItsTotal()
    {
        var ship = ShipFiles.Assemble(ShipFiles.With(
            [
                Drive("drive-1", -0.6f),
                Drive("drive-2", 0.6f),
                Tanks.Tank with { Fluids = [FluidMass.Of(Tanks.Fuel, 400)] },
            ],
            [
                ShipFiles.Joint(JointKind.Bolt, ("plate", "drive-1"), new Vector3(-0.6f, 0.6f, 0)),
                ShipFiles.Joint(JointKind.Bolt, ("plate", "drive-2"), new Vector3(0.6f, 0.6f, 0)),
                ShipFiles.Joint(JointKind.Bolt, ("plate", "tank"), new Vector3(0, 0.6f, 0.05f)),
            ]));

        var hand = ToolNumbers.Hand();
        hand.Step(ship, new Aim(new PartId("keel"), Vector3.Zero, Vector3.UnitX), 0);
        var lines = ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');

        Assert.Contains("Holds 400 kg fuel, 80 kg coolant", lines);
    }

    private static PartDefinition Drive(string id, float x) =>
        ShipFiles.Box(id, new Vector3(x, 0.85f, 0), new Vector3(0.4f, 0.5f, 0.4f)) with
        {
            Kind = PartKind.Component,
            Fluids = [FluidMass.Of(Coolant, 40)],
        };
}
