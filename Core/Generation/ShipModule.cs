namespace WriteOff.Core.Generation;

/// <summary>One section of a ship.</summary>
public sealed record ShipModule(ModuleKind Kind)
{
    // ASSUMPTION: the reactor supplies power, the bridge data, the cargo section fuel and the drive coolant, and
    // the networks each module uses are guesses too, because nothing yet lists what a module supplies or needs.
    private static readonly KindTraits Helm =
        new(HasAirlock: true, Feeds: [NetworkKind.Data], Draws: [NetworkKind.Power]);

    private static readonly KindTraits Living =
        new(HasAirlock: true, Feeds: [], Draws: [NetworkKind.Power, NetworkKind.Data]);

    private static readonly KindTraits Hold =
        new(HasAirlock: false, Feeds: [NetworkKind.Fuel], Draws: [NetworkKind.Power, NetworkKind.Data]);

    private static readonly KindTraits PowerPlant =
        new(HasAirlock: false, Feeds: [NetworkKind.Power], Draws: [NetworkKind.Data, NetworkKind.Coolant]);

    private static readonly KindTraits Engine = new(
        HasAirlock: false,
        Feeds: [NetworkKind.Coolant],
        Draws: [NetworkKind.Power, NetworkKind.Data, NetworkKind.Fuel]);

    /// <summary>Whether the module has an airlock, as every crewed module does.</summary>
    public bool HasAirlock => Traits.HasAirlock;

    /// <summary>The networks this module supplies.</summary>
    public IReadOnlyList<NetworkKind> Feeds => Traits.Feeds;

    /// <summary>The networks this module takes from the module that supplies them.</summary>
    public IReadOnlyList<NetworkKind> Draws => Traits.Draws;

    private KindTraits Traits => Kind switch
    {
        ModuleKind.Bridge => Helm,
        ModuleKind.Quarters => Living,
        ModuleKind.Cargo => Hold,
        ModuleKind.Reactor => PowerPlant,
        _ => Engine,
    };

    /// <summary>What every module of one kind has and does.</summary>
    private sealed record KindTraits(bool HasAirlock, NetworkKind[] Feeds, NetworkKind[] Draws);
}
