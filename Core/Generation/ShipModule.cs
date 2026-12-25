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

    // ASSUMPTION: the module a role carries holds the ship's fuel stores too, because the generator has one fuel main
    // and every ship needs a module that feeds it.
    private static readonly KindTraits Stores =
        new(HasAirlock: true, Feeds: [NetworkKind.Fuel], Draws: [NetworkKind.Power, NetworkKind.Data]);

    private static readonly KindTraits Hold =
        new(HasAirlock: false, Feeds: [NetworkKind.Fuel], Draws: [NetworkKind.Power, NetworkKind.Data]);

    private static readonly KindTraits PowerPlant =
        new(HasAirlock: false, Feeds: [NetworkKind.Power], Draws: [NetworkKind.Data, NetworkKind.Coolant]);

    private static readonly KindTraits Engine = new(
        HasAirlock: false,
        Feeds: [NetworkKind.Coolant],
        Draws: [NetworkKind.Power, NetworkKind.Data, NetworkKind.Fuel]);

    /// <summary>
    /// The maker whose style the module is built in, or null when it is the ship's own maker's. A Corvane ship
    /// carries one that another maker built.
    /// </summary>
    public ShipMaker? Maker { get; init; }

    /// <summary>Whether the module has an airlock, as every crewed module does.</summary>
    public bool HasAirlock => Traits.HasAirlock;

    /// <summary>The networks this module supplies.</summary>
    public IReadOnlyList<NetworkKind> Feeds => Traits.Feeds;

    /// <summary>The networks this module takes from the module that supplies them.</summary>
    public IReadOnlyList<NetworkKind> Draws => Traits.Draws;

    /// <summary>
    /// Whether the module is what its role carries, such as a hold, a tank or a row of cabins, and so takes the
    /// length that the ship's other modules leave.
    /// </summary>
    public bool IsBulk => Kind is not (ModuleKind.Bridge or ModuleKind.Quarters or ModuleKind.Reactor
        or ModuleKind.Drive);

    private KindTraits Traits => Kind switch
    {
        ModuleKind.Bridge => Helm,
        ModuleKind.Quarters => Living,
        ModuleKind.Cabins or ModuleKind.Rig or ModuleKind.Armoury or ModuleKind.Salon or ModuleKind.Lab => Stores,
        ModuleKind.Cargo or ModuleKind.Tank => Hold,
        ModuleKind.Reactor => PowerPlant,
        _ => Engine,
    };

    /// <summary>What every module of one kind has and does.</summary>
    private sealed record KindTraits(bool HasAirlock, NetworkKind[] Feeds, NetworkKind[] Draws);
}
