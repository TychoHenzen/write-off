using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Each role builds its own module list: a tanker carries fluid tanks and a liner rows of cabins.</summary>
public sealed class ShipRoleModuleTests
{
    public static TheoryData<ShipRole> Roles => new(Enum.GetValues<ShipRole>());

    [Theory]
    [Trait("Example", "E3")]
    [MemberData(nameof(Roles))]
    public static void Generate_EveryShipOfARole_HasTheSameKindsOfModuleInTheSameOrder(ShipRole role) =>
        Assert.Single(Ships(role).Select(Kinds).Distinct(StringComparer.Ordinal));

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_TheEightRoles_BuildEightDifferentModuleLists()
    {
        var lists = Enum.GetValues<ShipRole>().Select(role => Kinds(Ships(role)[0])).ToList();

        Assert.Equal(Enum.GetValues<ShipRole>().Length, lists.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_Tankers_HoldTheirFluidInTanks() =>
        Assert.All(Ships(ShipRole.Tanker), ship =>
        {
            var tanks = Hauled.BoxParts(ship.Seed)
                .Where(part => Furnished.Room(part).StartsWith("tank", StringComparison.Ordinal));

            Assert.Contains(ship.Modules, module => module.Kind == ModuleKind.Tank);
            Assert.DoesNotContain(ship.Modules, module => module.Kind == ModuleKind.Cargo);
            Assert.True(tanks.Count(part => part.Look == "fuel-tank" && part.Fluids.Count > 0) >= 4);
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_Liners_HaveRowsOfCabins() =>
        Assert.All(Ships(ShipRole.Liner), ship =>
        {
            var cabins = Hauled.BoxParts(ship.Seed).Where(part => part.Look == "cabin").ToList();
            var rooms = cabins.Select(Furnished.Room).Distinct(StringComparer.Ordinal).ToList();

            Assert.True(rooms.Count >= 2, $"seed {ship.Seed}: {rooms.Count} rooms of cabins");
            Assert.All(rooms, room => Assert.True(cabins.Count(part => Furnished.Room(part) == room) >= 4));
        });

    private static IReadOnlyList<GeneratedShip> Ships(ShipRole role) =>
        [.. ShipBatch.Of(Hauled.Tunables, role).Select(entry => ShipGenerator.Generate(entry.Seed, Hauled.Tunables))];

    // The kinds of the spine in order, with each run of the same kind written once.
    private static string Kinds(GeneratedShip ship) => string.Join(
        ',',
        ship.Modules.Select(module => module.Kind).Where((kind, at) => at == 0 || kind != ship.Modules[at - 1].Kind));
}
