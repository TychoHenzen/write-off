using System.Numerics;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>How many crew a ship of one size class carried, which sets how many bunks its quarters hold.</summary>
public sealed record CrewTunables
{
    public required int Fewest { get; init; }

    public required int Most { get; init; }

    /// <summary>The crew of the ship built from <paramref name="seed"/>, from the fewest to the most.</summary>
    internal int Of(int seed) => Fewest + SeedRoll.Below(Most - Fewest + 1, seed, Vector3.UnitZ);

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.fewest", Fewest)
            .Concat(Most < Fewest ? [$"{name}.most is below {name}.fewest"] : []);
}
