using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// The field in each drop point that slows what drifts in until it comes to rest, so a thrown piece stays put.
/// </summary>
public sealed record CatchField
{
    /// <summary>How fast the field takes a piece's speed away, as a share per second.</summary>
    public required float LinearDamp { get; init; }

    /// <summary>How fast the field takes a piece's spin away, as a share per second.</summary>
    public required float AngularDamp { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("catch.linear_damp", LinearDamp)
            .Concat(TuningChecks.Positive("catch.angular_damp", AngularDamp));
}
