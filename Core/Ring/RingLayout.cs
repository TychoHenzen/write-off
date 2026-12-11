using System.Numerics;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ring;

/// <summary>
/// The stretch of the ring's middle band the shuttle flies out to: where it lies, where the shuttle arrives, the
/// wrecks adrift in it and the grains around them, read from <c>Data/ring.json</c>.
/// </summary>
public sealed record RingLayout : ITunables
{
    /// <summary>Where the ring's origin lies, in metres from the bay's centre.</summary>
    public required Vector3 Origin { get; init; }

    /// <summary>Where a launched shuttle arrives, in metres from the ring's origin.</summary>
    public required Vector3 Arrival { get; init; }

    public required IReadOnlyList<WreckSpot> Wrecks { get; init; }

    public required DebrisTunables Debris { get; init; }

    public IEnumerable<string> Problems() =>
        (Wrecks.Count > 0 ? Array.Empty<string>() : ["wrecks must list at least one wreck"]).Concat(Debris.Problems());

    /// <summary>The ring's grains, clear of each wreck and of where the shuttle arrives.</summary>
    public IReadOnlyList<Grain> Grains() => Debris.Scatter([Arrival, .. Wrecks.Select(wreck => wreck.Position)]);
}
