using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>One length a ship can be, in metres, and how many bulk modules a ship of that length carries.</summary>
public sealed record BulkSize
{
    /// <summary>From bow to stern, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The bulk modules, such as cargo holds, on the spine and beside it together.</summary>
    public required int Holds { get; init; }

    internal IEnumerable<string> Problems(string name, ShipClass size) =>
        TuningChecks.Positive($"{name}.length", Length)
            .Concat(TuningChecks.Positive($"{name}.holds", Holds))
            .Concat(ShipStats.ClassOfLength(Length) == size ? [] : [$"{name}.length is not a length of that class"]);
}
