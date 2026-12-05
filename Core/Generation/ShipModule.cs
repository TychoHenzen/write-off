namespace WriteOff.Core.Generation;

/// <summary>One section of a ship.</summary>
public sealed record ShipModule(ModuleKind Kind)
{
    /// <summary>Whether the module has an airlock, as every crewed module does.</summary>
    public bool HasAirlock => Kind is ModuleKind.Bridge or ModuleKind.Quarters;

    // ASSUMPTION: the reactor supplies all the power and every other module uses it, because nothing yet lists
    // what each module needs.
    /// <summary>The networks this module supplies.</summary>
    public IReadOnlyList<NetworkKind> Feeds => Kind == ModuleKind.Reactor ? [NetworkKind.Power] : [];

    /// <summary>The networks this module takes from the module that supplies them.</summary>
    public IReadOnlyList<NetworkKind> Draws => Kind == ModuleKind.Reactor ? [] : [NetworkKind.Power];
}
