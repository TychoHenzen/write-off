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

    /// <summary>How the years leave a ship: its age, its power and the air in its rooms.</summary>
    public required ConditionTunables Condition { get; init; }

    internal IEnumerable<string> Problems() =>
        (FireChance is < 0 or > 1 ? ["history.fire_chance must be from 0 to 1"] : Array.Empty<string>())
            .Concat(Condition.Problems());

    // A seed's roll is the noise of that seed at the origin, a value from -1 to 1 that the seed alone decides, so
    // which haulers burned follows from the seed but not from the maker its oddness picks. ASSUMPTION: a fire breaks
    // out in the reactor module, its engineering, because only that module holds a log terminal for its records.
    /// <summary>What happened to the ship of <paramref name="seed"/> during its service life, oldest first.</summary>
    internal IReadOnlyList<ServiceEvent> PastOf(int seed) =>
        (ValueNoise.At(Vector3.Zero, seed) + 1) / 2 < FireChance
            ? [new ServiceEvent(ServiceEventKind.Fire, ModuleKind.Reactor)]
            : [];
}
