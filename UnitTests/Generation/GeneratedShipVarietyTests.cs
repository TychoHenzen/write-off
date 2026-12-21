using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Alike haulers do not look alike: their furniture stands far enough apart for a player to see.</summary>
public sealed class GeneratedShipVarietyTests
{
    // Two things of one look no further apart than this, in metres, stand in the same place to a player.
    private const float SamePlace = 0.25f;

    // The largest share of the pairs of Class 2 haulers whose room of one kind may look the same.
    private const float AlikeRooms = 0.15f;

    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_NeverPutTheSameFurnitureInTheSamePlacesInTwoHaulers()
    {
        var haulers = Seeds.Select(Furniture).ToList();

        var alike = Pairs(haulers.Count)
            .Where(pair => Alike(haulers[pair.First], haulers[pair.Second]))
            .Select(pair => $"seeds {Seeds[pair.First]} and {Seeds[pair.Second]}");

        Assert.Empty(alike);
    }

    [Theory]
    [Trait("Example", "E4")]
    [InlineData("bridge1")]
    [InlineData("quarters2")]
    [InlineData("cargo3")]
    [InlineData("reactor4")]
    [InlineData("drive5")]
    public static void Define_ClassTwoHaulersOfSeedsOneTo200_SeldomShowOneRoomTheSame(string room)
    {
        var rooms = Seeds.Where(seed => Hauled.Ship(seed).Stats.Class == ShipClass.Two)
            .Select(seed => (IReadOnlyList<PartDefinition>)[.. Furniture(seed).Where(part => Furnished.Room(part) == room)])
            .ToList();

        var pairs = Pairs(rooms.Count).ToList();
        var alike = pairs.Count(pair => Alike(rooms[pair.First], rooms[pair.Second]));

        Assert.InRange((float)alike / pairs.Count, 0, AlikeRooms);
    }

    private static IReadOnlyList<PartDefinition> Furniture(int seed) =>
        [.. Hauled.Definition(seed).Parts.Where(Furnished.Is)];

    private static IEnumerable<(int First, int Second)> Pairs(int count) => Enumerable.Range(0, count)
        .SelectMany(first => Enumerable.Range(first + 1, count - first - 1).Select(second => (first, second)));

    private static bool Alike(IReadOnlyList<PartDefinition> first, IReadOnlyList<PartDefinition> second) =>
        Held(first, second) && Held(second, first);

    // Whether each thing of one has a thing of its room and look in the same place among the other.
    private static bool Held(IReadOnlyList<PartDefinition> things, IReadOnlyList<PartDefinition> among) =>
        things.All(thing => among.Any(other => Furnished.Room(other) == Furnished.Room(thing) &&
            other.Look == thing.Look && Vector3.Distance(other.Center, thing.Center) <= SamePlace));
}
