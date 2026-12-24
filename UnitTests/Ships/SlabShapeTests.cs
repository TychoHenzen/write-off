using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>A part that is a slanted plate and not a box.</summary>
public sealed class SlabShapeTests
{
    private static readonly SlabShape Ramp = new()
    {
        Corners = [new(-1, 0.6f, 0), new(1, 0.6f, 0), new(1, 1.6f, -2), new(-1, 1.6f, -2)],
        Thickness = 0.1f,
    };

    private static readonly PartDefinition Fairing = ShipFiles.Box("fairing", Vector3.Zero, Vector3.One) with
    {
        Slab = Ramp,
        Center = Ramp.Bounds().Center,
        Size = Ramp.Bounds().Size,
    };

    [Fact]
    public static void Assemble_APartWithASlab_ShapesThePartLikeTheSlabLessTheClearance()
    {
        var ship = ShipFiles.With([Fairing], [ShipFiles.Joint(JointKind.Weld, ("plate", "fairing"), new(0, 0.6f, 0))]);

        var part = ShipFiles.Assemble(ship).Part(new PartId("fairing"));

        Assert.Equal(0.1f - (2 * ShipFiles.Tunables.PartClearance), part.Shape.Thickness, 1e-5f);
        Assert.Equal(Ramp.Bounds().Center.Z, part.Shape.Bounds().Center.Z, 1e-3f);
    }

    [Fact]
    public static void ToPrism_AClearance_ThinsTheSlab() =>
        Assert.Equal(0.08f, Ramp.ToPrism(0.02f).Thickness, 1e-6f);

    [Fact]
    public static void Bounds_ASlantedSlab_HoldsEveryCorner()
    {
        var bounds = Ramp.Bounds();

        Assert.All(Ramp.Corners, corner => Assert.True(bounds.Contains(corner)));
    }

    [Fact]
    public static void Problems_ASlabWithTwoCorners_NamesThePart()
    {
        var thin = Fairing with { Slab = Ramp with { Corners = [Vector3.Zero, Vector3.UnitX] } };

        Assert.Contains("fairing.slab needs three or more corners", thin.Problems());
    }

    [Fact]
    public static void Problems_ASlabWithNoThickness_NamesThePart()
    {
        var flat = Fairing with { Slab = Ramp with { Thickness = 0 } };

        Assert.Contains("fairing.slab.thickness must be above 0", flat.Problems());
    }

    [Fact]
    public static void Problems_ASoundSlab_ListsNone() => Assert.Empty(Fairing.Problems());

    [Fact]
    public static void Bordered_ASlabWhoseBoundsOverlapARoom_BordersNoRoom()
    {
        Box[] rooms = [new(Fairing.Center, Vector3.One)];

        Assert.Empty(Weathering.Bordered(rooms, Fairing));
        Assert.Single(Weathering.Bordered(rooms, Fairing with { Slab = null }));
    }
}
