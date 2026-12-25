using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Rooms are furnished from kits chosen by maker, size class and crew, each room from more than one.</summary>
public sealed class GeneratedShipKitsTests
{
    // A room of a rare maker, class and role turns up only a few times in 200 seeds, so only a room met this often is
    // held to two arrangements. ModuleKitCountTests holds the data to two kits for every room.
    private const int RoomsMet = 12;

    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

    [Theory]
    [Trait("Example", "E4")]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    public static void Define_SeedsOneTo200WithAFixedCrew_StandOneBunkPerCrewMemberInTheQuarters(int one, int two)
    {
        var tunables = Crewed(one, two);

        var wrong = Seeds
            .Where(seed => Bunks(seed, tunables) != (ClassOf(seed) == ShipClass.One ? one : two))
            .Select(seed => $"seed {seed}: {Bunks(seed, tunables)} bunks");

        Assert.Empty(wrong);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_GiveEachClassEveryCrewSizeItsTunablesAllow()
    {
        var crews = Hauled.Tunables.Crew;

        var bunks = Seeds.GroupBy(ClassOf).ToDictionary(
            size => size.Key,
            size => size.Select(seed => Bunks(seed, Hauled.Tunables)).Distinct().Order().ToArray());

        Assert.Equal(Range(crews.ClassOne), bunks[ShipClass.One]);
        Assert.Equal(Range(crews.ClassTwo), bunks[ShipClass.Two]);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_FurnishHalvorsenAndMeridianQuartersFromDifferentKits()
    {
        var byMaker = Seeds.ToLookup(
            seed => Hauled.Ship(seed).Stats.Maker,
            seed => Furnished.Arrangement(Hauled.Definition(seed), "quarters2"));

        var shared = byMaker[ShipMaker.HalvorsenYards]
            .Intersect(byMaker[ShipMaker.MeridianKinetic], StringComparer.Ordinal);

        Assert.Empty(shared);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200WithAFixedCrew_ArrangeEveryRoomInMoreThanOneWayForEachMakerAndClass()
    {
        var tunables = Crewed(2, 3);

        var rooms = Seeds.SelectMany(seed => Arrangements(seed, tunables))
            .GroupBy(room => room.Key, room => room.Arrangement, StringComparer.Ordinal)
            .Where(room => room.Count() >= RoomsMet && room.Distinct(StringComparer.Ordinal).Count() < 2)
            .Select(room => room.Key);

        Assert.Empty(rooms);
    }

    private static ShipClass ClassOf(int seed) => Hauled.Ship(seed).Stats.Class;

    private static int Bunks(int seed, GeneratorTunables tunables) =>
        Define(seed, tunables).Parts.Count(part => Furnished.Is(part) && part.Look == "bunk");

    private static IEnumerable<(string Key, string Arrangement)> Arrangements(int seed, GeneratorTunables tunables)
    {
        var stats = Hauled.Ship(seed).Stats;
        var ship = Define(seed, tunables);
        return ship.Parts.Where(Furnished.Is).Select(Furnished.Room).Distinct(StringComparer.Ordinal)
            .Select(room => ($"{stats.Maker} class {stats.Class} {room}", Furnished.Arrangement(ship, room)));
    }

    private static ShipDefinition Define(int seed, GeneratorTunables tunables) =>
        GeneratedShipAssembly.Define(Hauled.Ship(seed), tunables);

    private static int[] Range(CrewTunables crew) => [.. Enumerable.Range(crew.Fewest, crew.Most - crew.Fewest + 1)];

    // The shipped tunables with every ship of a class carrying the same crew, so only the kits make rooms differ.
    private static GeneratorTunables Crewed(int one, int two) => Hauled.Tunables with
    {
        Crew = new CrewSetTunables { ClassOne = Fixed(one), ClassTwo = Fixed(two) },
    };

    private static CrewTunables Fixed(int crew) => new() { Fewest = crew, Most = crew };
}
