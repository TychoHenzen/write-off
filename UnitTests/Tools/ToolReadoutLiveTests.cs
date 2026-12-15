using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The tool panel's warning that the joint in the crosshair is live, and its one line for the fluids of the whole
/// piece, added up for each fluid.
/// </summary>
public sealed class ToolReadoutLiveTests
{
    private static readonly GradeScale Grades = new() { A = 0.98, B = 0.9, C = 0.75 };

    [Fact]
    [Trait("Example", "E13")]
    public static void Of_CutterOnABoltOfAFullTank_WarnsItHoldsFuel() =>
        Assert.Equal("Live: holds 400 kg fuel", Lines(Tanks.Ship, new PartId("tank"), new(0, 0.62f, 0.05f))[2]);

    [Fact]
    [Trait("Example", "E13")]
    public static void Of_CutterOnAJointOfAWallOfARoomThatHoldsAir_WarnsTheRoomHoldsAir()
    {
        var sealedRoom = ShipFiles.Assemble(HeldAir.Sealed(ShipFiles.KeelAndPlate));

        Assert.Equal("Live: room holds air", Lines(sealedRoom, new PartId("plate"), new(0, 0.52f, 0))[2]);
    }

    [Fact]
    public static void Of_CutterOnADrainedTank_NoWarning()
    {
        var drained = Draining.Drain(Tanks.Ship, Tanks.TankId).Graph;

        Assert.DoesNotContain(Lines(drained, Tanks.TankId, new(0, 0.62f, 0.05f)), line => line.StartsWith("Live"));
    }

    [Fact]
    public static void Of_CutterOnAPlateWithNoJointNear_NoWarning()
    {
        var lines = Lines(Tanks.Ship, new PartId("plate"), new(0.9f, 0.55f, 0.9f));

        Assert.DoesNotContain(lines, line => line.StartsWith("Live"));
    }

    [Fact]
    public static void Of_DriverOnAWeld_NoWarningForAJobItCannotDo()
    {
        var hand = ToolNumbers.Hand();

        hand.Step(Tanks.Ship, new Aim(new PartId("plate"), new(0, 0.5f, 0), Vector3.UnitX), 0);

        Assert.DoesNotContain(ToolReadout.Of(hand, Grades).Split('\n'), line => line.StartsWith("Live"));
    }

    [Fact]
    [Trait("Example", "E13")]
    public static void Of_WholeHauler_AddsUpTheFluidsOfEveryPartOnOneLine()
    {
        var hauler = Hauled.Graph(1);
        var fluids = hauler.Parts.SelectMany(part => part.Fluids);
        var fuel = fluids.Where(entry => entry.FluidId == "fuel").Sum(entry => entry.Mass);

        var holds = Assert.Single(Lines(hauler, hauler.Keel, Vector3.Zero), line => line.StartsWith("Holds"));

        Assert.StartsWith($"Holds {fuel:0} kg fuel, ", holds);
        Assert.All(["fuel", "coolant", "water", "hydraulic oil"], fluid => Assert.Single(holds.Split(fluid)[1..]));
    }

    private static string[] Lines(StructureGraph graph, PartId part, Vector3 at)
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);
        hand.Step(graph, new Aim(part, at, Vector3.UnitX), 0);
        return ToolReadout.Of(hand, Grades).Split('\n');
    }
}
