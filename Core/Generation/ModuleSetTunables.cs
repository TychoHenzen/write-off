using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The size and contents of each kind of module.</summary>
public sealed record ModuleSetTunables
{
    public required ModuleTunables Bridge { get; init; }

    public required ModuleTunables Quarters { get; init; }

    public required ModuleTunables Cargo { get; init; }

    public required ModuleTunables Reactor { get; init; }

    public required ModuleTunables Drive { get; init; }

    /// <summary>A cargo hold clamped beside the spine.</summary>
    public required ModuleTunables CargoPod { get; init; }

    /// <summary>A drive clamped beside the spine.</summary>
    public required ModuleTunables DrivePod { get; init; }

    internal IReadOnlyList<KeyValuePair<string, ModuleTunables>> All => [.. Spine, .. Pods];

    internal IReadOnlyList<KeyValuePair<string, ModuleTunables>> Spine =>
    [
        new("bridge", Bridge),
        new("quarters", Quarters),
        new("cargo", Cargo),
        new("reactor", Reactor),
        new("drive", Drive),
    ];

    internal IReadOnlyList<KeyValuePair<string, ModuleTunables>> Pods =>
    [
        new("cargo_pod", CargoPod),
        new("drive_pod", DrivePod),
    ];

    internal ModuleTunables For(ModuleKind kind) => kind switch
    {
        ModuleKind.Bridge => Bridge,
        ModuleKind.Quarters => Quarters,
        ModuleKind.Cargo => Cargo,
        ModuleKind.Reactor => Reactor,
        _ => Drive,
    };

    // ASSUMPTION: only cargo and drive modules hang beside the spine, because a pod has no airlock for a crew.
    internal ModuleTunables ForPod(ModuleKind kind) => kind == ModuleKind.Cargo ? CargoPod : DrivePod;

    internal IEnumerable<string> Problems() =>
        All.SelectMany(entry => entry.Value.Problems($"modules.{entry.Key}"))
            .Concat(Spine.SelectMany(entry =>
                TuningChecks.Positive($"modules.{entry.Key}.length_share", entry.Value.LengthShare)));
}
