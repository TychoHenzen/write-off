namespace WriteOff.Core.Generation;

/// <summary>The size and contents of each kind of module.</summary>
public sealed record ModuleSetTunables
{
    public required ModuleTunables Bridge { get; init; }

    public required ModuleTunables Quarters { get; init; }

    public required ModuleTunables Cargo { get; init; }

    public required ModuleTunables Reactor { get; init; }

    public required ModuleTunables Drive { get; init; }

    internal IReadOnlyList<KeyValuePair<string, ModuleTunables>> All =>
    [
        new("bridge", Bridge),
        new("quarters", Quarters),
        new("cargo", Cargo),
        new("reactor", Reactor),
        new("drive", Drive),
    ];

    internal ModuleTunables For(ModuleKind kind) => kind switch
    {
        ModuleKind.Bridge => Bridge,
        ModuleKind.Quarters => Quarters,
        ModuleKind.Cargo => Cargo,
        ModuleKind.Reactor => Reactor,
        _ => Drive,
    };

    internal IEnumerable<string> Problems() =>
        All.SelectMany(entry => entry.Value.Problems($"modules.{entry.Key}"));
}
