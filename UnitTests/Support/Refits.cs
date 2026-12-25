using WriteOff.Core.Generation;

namespace WriteOff.UnitTests.Support;

/// <summary>The ships of the first four hundred seeds, and the Corvane ones among them, for the refit tests.</summary>
internal static class Refits
{
    private const int Seeds = 400;

    public static readonly IReadOnlyList<GeneratedShip> Ships = [.. Enumerable.Range(1, Seeds).Select(Hauled.Ship)];

    public static IEnumerable<GeneratedShip> Corvane =>
        Ships.Where(ship => ship.Stats.Maker == ShipMaker.CorvaneHaulage);

    /// <summary>Tells a module of <paramref name="kind"/> that <paramref name="maker"/> built.</summary>
    public static Func<ShipModule, bool> Refitted(ShipMaker maker, ModuleKind kind) =>
        module => module.Maker == maker && module.Kind == kind;
}
