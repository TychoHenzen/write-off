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

    private static readonly Part Tank = Part("tank", new(0, 4, 0), 100) with
    {
        Fluids = [FluidMass.Of(Tanks.Fuel, 300)],
    };

    [Fact]
    public static void Mass_PartsWithSlag_AddsMaterialsAndSlag() => Assert.Equal(400, new Piece([Light, Heavy]).Mass);

    [Fact]
    public static void CenterOfMass_TwoParts_SitsNearerTheHeavierOne() =>
        AssertVector.Near(new(3, 0, 0), new Piece([Light, Heavy]).CenterOfMass);

    [Fact]
    public static void Assay_PartWithSlag_CountsTheSlagAgainstPurity() =>
        Assert.Equal(250.0 / 300, new Piece([Heavy]).Assay.Purity(Streams.Copper), 6);

    [Fact]
    public static void Assay_ReadTwice_WorkedOutOnce()
    {
        var piece = new Piece([Light, Heavy]);

        Assert.Same(piece.Assay, piece.Assay);
    }

    [Fact]
    public static void Mass_TankWithFuel_AddsTheFuel() => Assert.Equal(400, new Piece([Tank]).Mass);

    [Fact]
    public static void Assay_TankWithFuel_CountsTheFuelAgainstPurity() =>
        Assert.Equal(0.25, new Piece([Tank]).Assay.Purity(Streams.Copper), 6);

    [Fact]
    public static void Fluids_TankAndADryPart_TheTanksFluids() =>
        Assert.Equal(Tank.Fluids, new Piece([Light, Tank]).Fluids);

    [Fact]
    public static void Parts_AnyOrder_InIdOrder() =>
        Assert.Equal(["heavy", "light"], new Piece([Light, Heavy]).Parts.Select(part => part.Id.Value));

    [Fact]
    public static void Name_TwoParts_TheHeavierPartsId() => Assert.Equal("heavy", new Piece([Light, Heavy]).Name);

    [Fact]
    public static void Name_TwoEqualParts_TheFirstById()
    {
        var twin = Light with { Id = new PartId("a") };

        Assert.Equal("a", new Piece([Light, twin]).Name);
    }

    [Fact]
    public static void Constructor_NoParts_Throws() => Assert.Throws<ArgumentException>(() => new Piece([]));

    private static Part Part(string id, Vector3 center, double copper) => new Part
    {
        Id = new PartId(id),
        Kind = PartKind.Component,
        Shape = WriteOff.Core.Geometry.Prism.FromBox(center, Vector3.One),
        Composition = [MaterialMass.Of(Streams.Copper, copper)],
    };
}
