using System.Numerics;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>
/// The approach corridor in front of the bay: two rails of guide lights that run out from the capture zone the way the
/// ring lies, so a pilot who flies home between them comes to the zone. Part of <c>Data/bay.json</c>.
/// </summary>
public sealed record ApproachCorridor
{
    /// <summary>
    /// The way the corridor runs out from the capture zone, toward the ring. Only its way counts, and it must not run
    /// straight up or down, since the rails stand either side of it across the way up.
    /// </summary>
    public required Vector3 Direction { get; init; }

    /// <summary>How far the first pair of lights stands from the capture zone's center, in metres.</summary>
    public required float Start { get; init; }

    /// <summary>How far apart the pairs of lights stand along the corridor, in metres.</summary>
    public required float Spacing { get; init; }

    /// <summary>How many pairs of lights there are. At least 1.</summary>
    public required int Pairs { get; init; }

    /// <summary>How far apart the two rails stand, in metres.</summary>
    public required float Width { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        DirectionProblems(name)
            .Concat(TuningChecks.Positive($"{name}.start", Start))
            .Concat(TuningChecks.Positive($"{name}.spacing", Spacing))
            .Concat(TuningChecks.Positive($"{name}.pairs", Pairs))
            .Concat(TuningChecks.Positive($"{name}.width", Width));

    private IEnumerable<string> DirectionProblems(string name)
    {
        if (!(Vector3.Cross(Direction, Vector3.UnitY).Length() > 0))
        {
            yield return $"{name}.direction must point somewhere that is not straight up or down";
        }
    }
}
