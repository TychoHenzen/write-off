namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    private static readonly MakerStyle Halvorsen = new HalvorsenStyle();

    private static readonly MakerStyle Meridian = new MeridianStyle();

    /// <summary>
    /// The ship of <paramref name="seed"/>, with a past the seed draws at the odds <paramref name="history"/> sets.
    /// </summary>
    public static GeneratedShip Generate(int seed, HistoryTunables history)
    {
        var maker = MakerOf(seed);
        var modules = HaulerLayout();
        return new GeneratedShip
        {
            Seed = seed,
            Stats = HaulerBy(maker, seed),
            Modules = modules,
            Lines = [.. Enum.GetValues<NetworkKind>().Select(network => Main(network, maker, modules))],
            Fittings = maker.Fittings(modules),
            History = history.PastOf(seed),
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
        var ship = Generate(seed, tunables.History);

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
            ship = Generate(seed + rejected, tunables.History);
        }

        return ship with { Stats = ship.Stats with { Rejected = rejected } };
    }

    private static IReadOnlyList<ShipRule> BrokenBy(GeneratedShip ship, GeneratorTunables tunables) =>
        ShipValidation.BrokenRules(GeneratedShipAssembly.Define(ship, tunables), tunables);

    // ASSUMPTION: an odd seed gives a Halvorsen hauler and an even seed a Meridian one, because nothing yet says
    // how a seed picks its maker.
    private static MakerStyle MakerOf(int seed) => int.IsOddInteger(seed) ? Halvorsen : Meridian;

    // ASSUMPTION: every seventh seed gives a Class 1 hauler 25 m long and every other seed a Class 2 hauler 55 m long,
    // because nothing yet says how a seed picks its class or its length within the class.
    private static ShipStats HaulerBy(MakerStyle style, int seed) =>
        new ShipStats
        {
            Role = ShipRole.Hauler,
            Length = seed % 7 == 0 ? 25f : 55f,
            Maker = style.Maker,
            Era = style.Era,
            FrameMaterial = style.Hull,
            PlateMaterial = style.Hull,
        };

    // ASSUMPTION: every hauler has one cargo module, because nothing yet says how a seed picks how many.
    private static ShipModule[] HaulerLayout() =>
        [
            new(ModuleKind.Bridge),
            new(ModuleKind.Quarters),
            new(ModuleKind.Cargo),
            new(ModuleKind.Reactor),
            new(ModuleKind.Drive),
        ];

    // ASSUMPTION: each network has one main through every module, whatever the maker, with the power and data cables
    // along the walls and the fuel and coolant pipes under the deck, because only Halvorsen's fuel route is stated.
    private static ShipLine Main(NetworkKind network, MakerStyle maker, ShipModule[] modules)
    {
        var place = network is NetworkKind.Fuel or NetworkKind.Coolant ? RunPlace.UnderDeck : RunPlace.AlongWall;
        var runs = modules.Select((module, at) =>
            new LineRun(at, place) { Stencil = maker.Stencil(network, module.Kind) });
        return new ShipLine(network, [.. runs]);
    }
}
