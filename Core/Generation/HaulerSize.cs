using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>One length a hauler can be, in metres, and the cargo holds a hauler of that length carries.</summary>
public sealed record HaulerSize
{
    /// <summary>From bow to stern, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The cargo modules, on the spine and beside it together.</summary>
    public required int Holds { get; init; }

    internal IEnumerable<string> Problems(string name, ShipClass size) =>
        TuningChecks.Positive($"{name}.length", Length)
            .Concat(TuningChecks.Positive($"{name}.holds", Holds))
            .Concat(ShipStats.ClassOfLength(Length) == size ? [] : [$"{name}.length is not a length of that class"]);
}
