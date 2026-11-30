using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary><see cref="ShipFiles.Chain"/>: weld 0 at y 0.5, bolt 1 at y 0.6, clip 2 at y 0.9.</summary>
public sealed class JointPickerTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    [Fact]
    public static void Nearest_AimNearAJoint_ThatJoint() =>
        Assert.Equal(1, Pick("plate", new(0.2f, 0.62f, 0), 0.5f)?.Id.Value);

    [Fact]
    public static void Nearest_NoJointWithinTheRadius_None() => Assert.Null(Pick("plate", new(0.9f, 0.6f, 0.9f), 0.5f));

    [Fact]
    public static void Nearest_CloserJointHoldingAnotherPart_OnlyTheAimedPartsJoints() =>
        Assert.Equal(2, Pick("a-lamp", new(0, 0.6f, 0), 0.5f)?.Id.Value);

    [Fact]
    public static void Nearest_TwoJointsEquallyNear_TheLowerId()
    {
        var second = ShipFiles.Joint(JointKind.Bolt, ("keel", "plate"), new Vector3(0.5f, 0.5f, 0));
        var looped = ShipFiles.Assemble(ShipFiles.With([], [second]));

        Assert.Equal(0, JointPicker.Nearest(looped, Aim("plate", new(0.25f, 0.5f, 0)), 1)?.Id.Value);
    }

    private static Joint? Pick(string part, Vector3 point, float radius) =>
        JointPicker.Nearest(Chain, Aim(part, point), radius);

    private static Aim Aim(string part, Vector3 point) => new(new PartId(part), point, Vector3.UnitX);
}
