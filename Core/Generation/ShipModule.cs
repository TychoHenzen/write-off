namespace WriteOff.Core.Generation;

/// <summary>One section of a ship.</summary>
public sealed record ShipModule(ModuleKind Kind)
{
    // ASSUMPTION: the reactor supplies all the power and every other module uses it, because nothing yet lists
    // what each module needs.
    private static readonly KindTraits Crewed = new(HasAirlock: true, Feeds: [], Draws: [NetworkKind.Power]);
    private static readonly KindTraits Uncrewed = new(HasAirlock: false, Feeds: [], Draws: [NetworkKind.Power]);
    private static readonly KindTraits PowerPlant = new(HasAirlock: false, Feeds: [NetworkKind.Power], Draws: []);

    /// <summary>Whether the module has an airlock, as every crewed module does.</summary>
    public bool HasAirlock => Traits.HasAirlock;

    /// <summary>The networks this module supplies.</summary>
    public IReadOnlyList<NetworkKind> Feeds => Traits.Feeds;

    /// <summary>The networks this module takes from the module that supplies them.</summary>
    public IReadOnlyList<NetworkKind> Draws => Traits.Draws;

    private KindTraits Traits => Kind switch
    {
        ModuleKind.Bridge or ModuleKind.Quarters => Crewed,
        ModuleKind.Reactor => PowerPlant,
        _ => Uncrewed,
    };

    /// <summary>What every module of one kind has and does.</summary>
    private sealed record KindTraits(bool HasAirlock, NetworkKind[] Feeds, NetworkKind[] Draws);
}
