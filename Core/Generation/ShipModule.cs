namespace WriteOff.Core.Generation;

/// <summary>One section of a ship.</summary>
public sealed record ShipModule(ModuleKind Kind)
{
    /// <summary>Whether the module has an airlock, as every crewed module does.</summary>
    public bool HasAirlock => Kind is ModuleKind.Bridge or ModuleKind.Quarters;
}
