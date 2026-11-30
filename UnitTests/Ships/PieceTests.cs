using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class PieceTests
{
    private static readonly Part Light = Part("light", new(0, 0, 0), 100) with { Slag = 0 };

    private static readonly Part Heavy = Part("heavy", new(4, 0, 0), 250) with { Slag = 50 };

    [Fact]
    public static void Mass_PartsWithSlag_AddsMaterialsAndSlag() => Assert.Equal(400, new Piece([Light, Heavy]).Mass);

    [Fact]
    public static void CenterOfMass_TwoParts_SitsNearerTheHeavierOne() =>
        AssertVector.Near(new(3, 0, 0), new Piece([Light, Heavy]).CenterOfMass);

    [Fact]
    public static void Assay_PartWithSlag_CountsTheSlagAgainstPurity() =>
        Assert.Equal(250.0 / 300, new Piece([Heavy]).Assay.Purity(Material.Copper), 6);

    [Fact]
    public static void Parts_AnyOrder_InIdOrder() =>
        Assert.Equal(["heavy", "light"], new Piece([Light, Heavy]).Parts.Select(part => part.Id.Value));

    [Fact]
    public static void Constructor_NoParts_Throws() => Assert.Throws<ArgumentException>(() => new Piece([]));

    private static Part Part(string id, Vector3 center, double copper) => new Part
    {
        Id = new PartId(id),
        Kind = PartKind.Component,
        Shape = WriteOff.Core.Geometry.Prism.FromBox(center, Vector3.One),
        Composition = [new MaterialMass { Material = Material.Copper, Mass = copper }],
    };
}
