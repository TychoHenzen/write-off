namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    /// <summary>
    /// The ship of <paramref name="seed"/> before any rule checks it, with a past the seed draws at the odds its
    /// history sets. The story's notes are not here: the world places them, so the same seed holds different notes in
    /// another game.
    /// </summary>
    public static GeneratedShip Draft(int seed, GeneratorTunables tunables)
    {
        var maker = MakerStyles.Of(seed);
        var role = tunables.Roles.Of(seed);
        var layout = LayoutOf(role, seed, tunables);
        var modules = maker.Refitted(layout.Modules, seed);
        var stats = StatsOf(maker, role, layout.Length);
        return new GeneratedShip
        {
            Seed = seed,
            Stats = stats,
            Roster = tunables.Remains.RosterOf(seed, tunables.Crew.For(stats.Class).Of(seed)),
            Modules = modules,
            Pods = layout.Pods,
            Lines = [.. Enum.GetValues<NetworkKind>().Select(network => Main(network, maker, modules))],
            Fittings = maker.Fittings(modules, layout.Pods),
            History = tunables.History.PastOf(seed),
            Condition = tunables.History.Condition.Of(seed, maker.Era, modules.Count + layout.Pods.Count),
            Plate = ShipRegistry.PlateOf(seed, stats, tunables.Registry),
            Escape = tunables.History.EscapeOf(seed),
        };
    }

    /// <summary>
    /// The ship of <paramref name="seed"/>, or when it breaks a rule the first ship after it that keeps them all, with
    /// <see cref="ShipStats.Rejected"/> counting the ships thrown away.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// More ships in a row than <see cref="GeneratorTunables.MaxRejects"/> broke a rule, so the data file asks for a
    /// ship the generator cannot build.
    /// </exception>
    public static GeneratedShip Generate(int seed, GeneratorTunables tunables)
    {
        var rejected = 0;
        var ship = Draft(seed, tunables);

        // ASSUMPTION: a rejected ship is rebuilt from the next seed up, because nothing yet says how a rebuild differs.
        while (BrokenBy(ship, tunables) is { Count: > 0 } broken)
        {
            if (rejected >= tunables.MaxRejects)
            {
                throw new InvalidDataException(
                    $"generator.json: no ship of seeds {seed} to {ship.Seed} keeps the rules, " +
                    $"and the last one broke: {string.Join(", ", broken)}");
            }

            rejected++;
            ship = Draft(seed + rejected, tunables);
        }

        return ship with { Stats = ship.Stats with { Rejected = rejected } };
    }

    private static IReadOnlyList<ShipRule> BrokenBy(GeneratedShip ship, GeneratorTunables tunables) =>
        ShipValidation.BrokenRules(GeneratedShipAssembly.Define(ship, tunables), tunables);

    private static ShipLayout LayoutOf(ShipRole role, int seed, GeneratorTunables tunables) =>
        role == ShipRole.Hauler
            ? HaulerLayout.Of(seed, tunables.Layout)
            : RoleLayout.Of(tunables.Roles.For(role), seed);

    private static ShipStats StatsOf(MakerStyle style, ShipRole role, float length) =>
        new ShipStats
        {
            Role = role,
            Length = length,
            Maker = style.Maker,
            Era = style.Era,
            FrameMaterial = style.Hull,
            PlateMaterial = style.Hull,
        };

    // A refitted module stencils its lines the way its own maker does.
    private static MakerStyle MakerOf(ShipModule module, MakerStyle ships) =>
        module.Maker is { } own ? MakerStyles.Named(own) : ships;

    // ASSUMPTION: each network has one main through every module, whatever the maker, with the power and data cables
    // along the walls and the fuel and coolant pipes under the deck, because only Halvorsen's fuel route is stated.
    private static ShipLine Main(NetworkKind network, MakerStyle maker, IReadOnlyList<ShipModule> modules)
    {
        var place = network is NetworkKind.Fuel or NetworkKind.Coolant ? RunPlace.UnderDeck : RunPlace.AlongWall;
        var runs = modules.Select((module, at) =>
            new LineRun(at, place) { Stencil = MakerOf(module, maker).Stencil(network, module.Kind) });
        return new ShipLine(network, [.. runs]);
    }
}
