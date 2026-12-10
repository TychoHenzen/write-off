namespace WriteOff.Core.Generation;

/// <summary>One thing that happened to a ship during its service life, and the module it happened in.</summary>
public sealed record ServiceEvent(ServiceEventKind Kind, ModuleKind Module)
{
    /// <summary>The documents the crew wrote about this event, each naming the module it happened in.</summary>
    public IReadOnlyList<Document> Documents =>
    [
        new(DocumentKind.DamageControlLog, $"{Kind} in {Place}. The crew fought it and sealed the compartment."),
        new(DocumentKind.CrewMessage, $"{Kind} in {Place}. Keep clear of {Place} till it is rewired."),
    ];

    // ASSUMPTION: the crew call the reactor module engineering, as the GDD does, and any other module by its kind.
    private string Place =>
        Module == ModuleKind.Reactor ? "engineering" : $"the {Module.ToString().ToLowerInvariant()}";
}
