using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// Where the pits and the ice of a hauler's years in the ring show: on the surface of its plates that faces space,
/// and nowhere inside a room. The places are those of seed 1234, as <c>Snapshots/seed-1234.json</c> lists its parts.
/// </summary>
public sealed class ShipGeneratorWeatheringTests
{
    private static readonly StructureGraph Ship = Hauled.Graph(1234);

    public static TheoryData<Spot> Outside => new()
    {
        new("bridge1-hull-port-0", -Vector3.UnitX, new(0, 0, -28.5f)),
        new("bridge1-roof-0", Vector3.UnitY, new(0, 0, -28.5f)),
        new("bow-wall", -Vector3.UnitZ, Vector3.Zero),
        new("bridge1-airlock-hatch-1", Vector3.UnitX, new(0, -1.5f, -25)),
    };

    // The inner face of a hull side, the underside of a roof, a deck's top, the inner face of a bow wall and an
    // airlock's hatch, and a wall between two rooms where either room stands.
    public static TheoryData<Spot> Inside => new()
    {
        new("bridge1-hull-port-0", Vector3.UnitX, new(0, 0, -28.5f)),
        new("bridge1-roof-0", -Vector3.UnitY, new(0, 0, -28.5f)),
        new("bridge1-deck-0", Vector3.UnitY, new(0, 0, -28.5f)),
        new("bow-wall", Vector3.UnitZ, Vector3.Zero),
        new("bridge1-airlock-hatch-1", -Vector3.UnitX, new(0, -1.5f, -25)),
        new("wall2-port", -Vector3.UnitZ, new(-2.5f, 0, 0)),
        new("wall2-port", Vector3.UnitZ, new(-4.5f, 3.5f, 0)),
    };

    // The hull has no plate under its decks, so the belly lies open to space: a deck's underside and a hull side's
    // inner face under the deck. Wall2 stands between the quarters and the wider, taller cargo hold, so its front
    // face stands out past the quarters beside them and over their roof.
    public static TheoryData<Spot> BellyAndStep => new()
    {
        new("bridge1-deck-0", -Vector3.UnitY, new(0, 0, -28.5f)),
        new("bridge1-hull-port-0", Vector3.UnitX, new(0, -3.2f, -28.5f)),
        new("wall2-port", -Vector3.UnitZ, new(-4.5f, 0, 0)),
        new("wall2-port", -Vector3.UnitZ, new(-2.5f, 3.5f, 0)),
    };

    [Theory]
    [Trait("Example", "E5")]
    [MemberData(nameof(Outside))]
    public static void Assemble_HullFromOutside_FacesSpace(Spot spot) => Assert.True(spot.FacesSpace());

    [Theory]
    [Trait("Example", "E5")]
    [MemberData(nameof(Inside))]
    public static void Assemble_RoomFromInside_ShowsNoWear(Spot spot) => Assert.False(spot.FacesSpace());

    [Theory]
    [Trait("Example", "E5")]
    [MemberData(nameof(BellyAndStep))]
    public static void Assemble_BellyAndWallStep_FaceSpace(Spot spot) => Assert.True(spot.FacesSpace());

    /// <summary>The face of a plate that faces <c>Outward</c>, at <c>Near</c> along the other two axes.</summary>
    public sealed record Spot(string Plate, Vector3 Outward, Vector3 Near)
    {
        public bool FacesSpace() => Weathered.FacesSpace(Ship.Part(new PartId(Plate)), Outward, Near);

        public override string ToString() => $"{Plate} facing {Outward} at {Near}";
    }
}
