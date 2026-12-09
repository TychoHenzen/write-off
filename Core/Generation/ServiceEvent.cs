namespace WriteOff.Core.Generation;

/// <summary>One thing that happened to a ship during its service life, and the module it happened in.</summary>
public sealed record ServiceEvent(ServiceEventKind Kind, ModuleKind Module)
{
    // ASSUMPTION: every event is written up as one in engineering, because the only event the generator makes is a
    // fire in the reactor module, and nothing yet says how a document names the module an event happened in.
    /// <summary>The documents the crew wrote about this event.</summary>
    public IReadOnlyList<Document> Documents =>
    [
        new(DocumentKind.DamageControlLog, $"{Kind} in engineering. The crew fought it and sealed the compartment."),
        new(DocumentKind.CrewMessage, $"{Kind} in engineering. Keep clear of the back of the ship till it is rewired."),
    ];
}
