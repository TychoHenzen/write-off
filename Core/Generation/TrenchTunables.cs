using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// An open channel in the deck on each side of the middle line, through which the pipes below show. <c>From</c> and
/// <c>To</c> are its edges, in metres from the middle line.
/// </summary>
public sealed record TrenchTunables
{
    public required float From { get; init; }

    public required float To { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.from", From)
            .Concat(TuningChecks.Positive($"{name} width", To - From));
}
