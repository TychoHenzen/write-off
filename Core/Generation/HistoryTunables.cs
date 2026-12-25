using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>How likely each event of a ship's service life is, read from <c>Data/generator.json</c>.</summary>
public sealed record HistoryTunables
{
    /// <summary>
    /// The chance, from 0 to 1, that a hauler had a fire in engineering. ASSUMPTION: half of all haulers had one,
    /// because nothing yet says how often a hauler burned.
    /// </summary>
    public required float FireChance { get; init; }

    /// <summary>
    /// How many escape pods a hauler carried. ASSUMPTION: two, because nothing yet says how many a hauler had.
    /// </summary>
    public required int EscapeCradles { get; init; }

    /// <summary>How the years leave a ship: its age, its power and the air in its rooms.</summary>
    public required ConditionTunables Condition { get; init; }

    // The row of noise points the escape roll reads, apart from every other seeded roll: the point (0, row, 0).
    private const int EscapeRow = 9;

    internal IEnumerable<string> Problems() =>
        (FireChance is < 0 or > 1 ? ["history.fire_chance must be from 0 to 1"] : Array.Empty<string>())
            .Concat(EscapeCradles < 1 ? ["history.escape_cradles must be at least 1"] : [])
            .Concat(Condition.Problems());

    /// <summary>
    /// The pods the ship of <paramref name="seed"/> carried and how many left it, from none to all of them, each
    /// count as likely as the others.
    /// </summary>
    internal EscapePods EscapeOf(int seed) =>
        new(EscapeCradles, SeedRoll.Below(EscapeCradles + 1, seed, new Vector3(0, EscapeRow, 0)));

    // A seed's roll is the noise of that seed at the origin, a value from -1 to 1 that the seed alone decides, so
    // which haulers burned follows from the seed but not from the maker its oddness picks. ASSUMPTION: a fire breaks
    // out in the reactor module, its engineering, because only that module holds a log terminal for its records.
    /// <summary>What happened to the ship of <paramref name="seed"/> during its service life, oldest first.</summary>
    internal IReadOnlyList<ServiceEvent> PastOf(int seed) =>
        (ValueNoise.At(Vector3.Zero, seed) + 1) / 2 < FireChance
            ? [new ServiceEvent(ServiceEventKind.Fire, ModuleKind.Reactor)]
            : [];
}
