using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// What one role builds: its share among the ships of the ring and the module list of its spine, which is the
/// <c>Front</c> modules, then the bulk module repeated as often as the ship's size says, then the <c>Back</c> modules.
/// The hauler's spine and pods come from <see cref="LayoutTunables"/>, so its entry holds a share only.
/// </summary>
public sealed record RoleTunables
{
    /// <summary>The role the entry describes.</summary>
    public required ShipRole Role { get; init; }

    /// <summary>How many parts of the ring's ships, against the shares of the other roles, have this role.</summary>
    public required int Share { get; init; }

    /// <summary>The modules ahead of the bulk modules, front to back.</summary>
    public IReadOnlyList<ModuleKind> Front { get; init; } = [];

    /// <summary>The module the role carries, which the spine repeats once for each hold of the size.</summary>
    public ModuleKind? Hold { get; init; }

    /// <summary>The modules behind the bulk modules, front to back.</summary>
    public IReadOnlyList<ModuleKind> Back { get; init; } = [];

    /// <summary>The lengths a ship of this role can be, each with its number of bulk modules.</summary>
    public IReadOnlyList<BulkSize> Sizes { get; init; } = [];

    /// <summary>The kinds of the spine of a ship with <paramref name="holds"/> bulk modules.</summary>
    internal IReadOnlyList<ModuleKind> SpineWith(int holds) =>
        [.. Front, .. Enumerable.Repeat(Hold!.Value, holds), .. Back];

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.share", Share)
            .Concat(Role == ShipRole.Hauler ? [] : Spine(name));

    private IEnumerable<string> Spine(string name) =>
        (Hold is null ? [$"{name}.hold is missing"] : Array.Empty<string>())
            .Concat(Sizes.Count == 0 ? [$"{name}.sizes is empty"] : [])
            .Concat(Sizes.SelectMany((size, at) =>
                size.Problems($"{name}.sizes[{at}]", ShipStats.ClassOfLength(size.Length))));
}
