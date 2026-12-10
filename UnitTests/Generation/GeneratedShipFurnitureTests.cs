using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The generated hauler's rooms are furnished from room kits.</summary>
public sealed class GeneratedShipFurnitureTests
{
    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_FurnishTheQuartersWithBunksAndAGalleyKit()
    {
        var quarters = Enumerable.Range(1, 200)
            .Select(seed => Hauled.Named(Hauled.Definition(seed), "quarters").Select(part => part.Look).ToList())
            .ToList();

        Assert.All(quarters, looks =>
        {
            Assert.Contains("bunk", looks);
            Assert.Contains("galley", looks);
        });
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_NeverPutTheSameFurnitureInTheSamePlacesInOneRoomOfTwoAlikeHaulers()
    {
        var rooms = Enumerable.Range(1, 200).SelectMany(seed => FurnishedRooms(ShipGenerator.Generate(seed)));

        var alike = rooms.GroupBy(room => room.Key, room => room.Furniture, StringComparer.Ordinal);

        Assert.All(alike, haulers => Assert.Distinct(haulers, StringComparer.Ordinal));
    }

    /// <summary>Each room's things and where they stand, keyed by the hauler's list of rooms and the room.</summary>
    private static IEnumerable<(string Key, string Furniture)> FurnishedRooms(GeneratedShip ship)
    {
        var layout = string.Join(",", ship.Modules.Select(module => module.Kind));
        return GeneratedShipAssembly.Define(ship, Hauled.Tunables).Parts
            .Where(IsFurniture)
            .GroupBy(part => part.Id.Split('-')[0], StringComparer.Ordinal)
            .Select(room => (
                $"{layout}/{room.Key}",
                string.Join(";", room.Select(part => $"{part.Look}@{part.Center}").Order(StringComparer.Ordinal))));
    }

    /// <summary>Whether the part is a thing a room kit stands in a room, named like <c>quarters2-bunk-0</c>.</summary>
    private static bool IsFurniture(PartDefinition part)
    {
        var room = part.Id.Split('-')[0];
        var prefix = $"{room}-{part.Look}-";
        return part.Kind == PartKind.Component && part.Look.Length > 0 && char.IsDigit(room[^1]) &&
            part.Id.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(part.Id[prefix.Length..], out _);
    }
}
