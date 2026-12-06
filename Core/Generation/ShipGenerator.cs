namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    private static readonly MakerStyle Halvorsen = new HalvorsenStyle();

    private static readonly MakerStyle Meridian = new MeridianStyle();

    public static GeneratedShip Generate(int seed)
    {
        var maker = MakerOf(seed);
        var modules = HaulerLayout();
        return new GeneratedShip
        {
            Stats = HaulerBy(maker),
            Modules = modules,
            Lines = [.. Enum.GetValues<NetworkKind>().Select(network => Main(network, maker, modules))],
            Fittings = maker.Fittings(modules),
        };
    }

    // ASSUMPTION: an odd seed gives a Halvorsen hauler and an even seed a Meridian one, because nothing yet says
    // how a seed picks its maker.
    private static MakerStyle MakerOf(int seed) => int.IsOddInteger(seed) ? Halvorsen : Meridian;

    // ASSUMPTION: every hauler is 55 m long, because nothing yet says how a seed picks a length from 30 to 80 m.
    private static ShipStats HaulerBy(MakerStyle style) =>
        new ShipStats
        {
            Role = ShipRole.Hauler,
            Length = 55f,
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
