using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>Freeing a powered part that holds electronics costs it condition, and nothing else does.</summary>
public sealed class SeveringSurgeTests
{
    private static readonly PartId Computer = new("computer");
    private static readonly PartId Frame = new("frame");

    [Fact]
    public static void Sever_TheLastJointOfAPoweredComputer_CostsItTheSurgeAndListsIt()
    {
        var cut = Severing.Sever(Ship(Computer, powered: true, 0.8, "electronics"), new JointId(1), 0, 0.4);

        Assert.Equal(0.4, cut.Graph.Part(Computer).Condition, 12);
        Assert.Equal([Computer], cut.Surged);
    }

    [Fact]
    public static void Sever_AJointThatLeavesTheComputerHeld_CostsItNothing()
    {
        var held = Ship(Computer, powered: true, 0.8, "electronics", 2);

        var cut = Severing.Sever(held, new JointId(1), 0, 0.4);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Theory]
    [InlineData(false, "electronics")]
    [InlineData(true, "ferrous")]
    public static void Sever_ADeadComputerOrAPoweredPartWithoutElectronics_CostsItNothing(bool powered, string made)
    {
        var cut = Severing.Sever(Ship(Computer, powered, 0.8, made), new JointId(1), 0, 0.4);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void Sever_ASurgeBiggerThanTheConditionLeft_LeavesZero()
    {
        var cut = Severing.Sever(Ship(Computer, powered: true, 0.3, "electronics"), new JointId(1), 0, 0.4);

        Assert.Equal(0, cut.Graph.Part(Computer).Condition);
    }

    [Fact]
    public static void Sever_WithNoSurge_CostsAPoweredComputerNothing()
    {
        var cut = Severing.Sever(Ship(Computer, powered: true, 0.8, "electronics"), new JointId(1), 0);

        Assert.Equal(0.8, cut.Graph.Part(Computer).Condition, 12);
        Assert.Empty(cut.Surged);
    }

    [Fact]
    public static void Sever_ASurge_LeavesTheScrapOfTheComputerAlone()
    {
        var cut = Severing.Sever(Ship(Computer, powered: true, 0.8, "electronics"), new JointId(1), 0, 0.4);

        Assert.Equal(0, cut.Graph.Part(Computer).TearDamage);
    }

    // A frame and a computer, held by `bolts` joints with ids from 1.
    private static StructureGraph Ship(PartId computer, bool powered, double condition, string made, int bolts = 1)
    {
        var part = Drops.Part(computer.Value, 0, 0) with
        {
            Composition = [MaterialMass.Of(new Material(made), 60)],
            Powered = powered,
            Condition = condition,
        };
        var joints = Enumerable.Range(1, bolts).Select(id => new Joint
        {
            Id = new JointId(id),
            Kind = JointKind.Bolt,
            A = Frame,
            B = computer,
            Position = Vector3.Zero,
        });
        return new StructureGraph(Frame, [Drops.Part(Frame.Value, 10, 0), part], joints);
    }
}
