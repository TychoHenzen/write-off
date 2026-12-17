using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>How much of its worth a part kept: what a ship file may say, and what assembly gives the part.</summary>
public sealed class PartConditionTests
{
    [Theory]
    [InlineData(0.5)]
    [InlineData(1)]
    [InlineData(0.01)]
    public static void Problems_ConditionAboveZeroUpToOne_None(double condition) =>
        Assert.Empty(ShipFiles.With([Cube(condition)], []).Problems());

    [Fact]
    public static void Problems_ConditionLeftOut_None() => Assert.Empty(ShipFiles.With([Cube(null)], []).Problems());

    [Theory]
    [InlineData(0, "cube.condition must be above 0 and at most 1, was 0")]
    [InlineData(-0.2, "cube.condition must be above 0 and at most 1, was -0.2")]
    [InlineData(1.5, "cube.condition must be above 0 and at most 1, was 1.5")]
    [InlineData(double.NaN, "cube.condition must be above 0 and at most 1, was NaN")]
    public static void Problems_ConditionOutOfRange_NamesThePart(double condition, string problem) =>
        Assert.Equal([problem], ShipFiles.With([Cube(condition)], []).Problems());

    [Fact]
    public static void Assemble_ConditionLeftOut_PartIsAsNew()
    {
        var graph = ShipFiles.Assemble(ShipFiles.With([Cube(null)], [OnThePlate]));

        Assert.Equal(1, graph.Part(new PartId("cube")).Condition);
    }

    [Fact]
    public static void Assemble_ConditionGiven_PartKeepsIt()
    {
        var graph = ShipFiles.Assemble(ShipFiles.With([Cube(0.8)], [OnThePlate]));

        Assert.Equal(0.8, graph.Part(new PartId("cube")).Condition);
    }

    private static JointDefinition OnThePlate => ShipFiles.Joint(JointKind.Bolt, ("plate", "cube"), new(0, 0.6f, 0));

    // A small cube resting on the plate, which the bolt of OnThePlate holds.
    private static PartDefinition Cube(double? condition) =>
        ShipFiles.Box("cube", new(0, 0.75f, 0), new(0.2f, 0.3f, 0.2f)) with
        {
            Materials = [MaterialMass.Of(Streams.Ferrous, 10)],
            Condition = condition,
        };
}
