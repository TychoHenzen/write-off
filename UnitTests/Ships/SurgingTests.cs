using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>Freeing a powered part that holds electronics costs it condition, and nothing else does.</summary>
public sealed class SurgingTests
{
    private const double Surge = 0.4;
    private static readonly PartId Computer = new("computer");
    private static readonly PartId Frame = new("frame");

    [Fact]
    public static void After_TheLastJointOfAPoweredComputer_CostsItTheSurgeAndListsIt()
    {
        var cut = Freed(Powered(0.8), Surge);

        Assert.Equal(0.4, cut.Graph.Part(Computer).Condition, 12);
        Assert.Equal([Computer], cut.Surged);
    }

    [Fact]
    public static void After_AJointThatLeavesTheComputerHeld_CostsItNothing()
    {
        var cut = Surging.After(Severing.Sever(Held(Powered(0.8), 2), new JointId(1), 0), Surge);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void After_ADeadComputer_CostsItNothing()
    {
        var cut = Freed(Powered(0.8) with { Powered = false }, Surge);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void After_APoweredPartWithoutElectronics_CostsItNothing()
    {
        var plain = Powered(0.8) with { Composition = [MaterialMass.Of(new Material("ferrous"), 60)] };

        var cut = Freed(plain, Surge);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void After_ASurgeBiggerThanTheConditionLeft_LeavesZero() =>
        Assert.Equal(0, Freed(Powered(0.3), Surge).Graph.Part(Computer).Condition);

    [Fact]
    public static void After_NoSurge_CostsAPoweredComputerNothing()
    {
        var cut = Freed(Powered(0.8), 0);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void After_ASurge_LeavesTheScrapOfTheComputerAlone() =>
        Assert.Equal(0, Freed(Powered(0.8), Surge).Graph.Part(Computer).TearDamage);

    // The cut of the computer's only joint, with the surge applied.
    private static Severance Freed(Part computer, double surge) =>
        Surging.After(Severing.Sever(Held(computer, 1), new JointId(1), 0), surge);

    // A powered computer of 60 kg of electronics at the given condition.
    private static Part Powered(double condition) => Drops.Part(Computer.Value, 0, 0) with
    {
        Composition = [MaterialMass.Of(new Material("electronics"), 60)],
        Powered = true,
        Condition = condition,
    };

    // A frame and the computer, held by `bolts` joints with ids from 1.
    private static StructureGraph Held(Part computer, int bolts)
    {
        var joints = Enumerable.Range(1, bolts).Select(id => new Joint
        {
            Id = new JointId(id),
            Kind = JointKind.Bolt,
            A = Frame,
            B = Computer,
            Position = Vector3.Zero,
        });
        return new StructureGraph(Frame, [Drops.Part(Frame.Value, 10, 0), computer], joints);
    }
}
