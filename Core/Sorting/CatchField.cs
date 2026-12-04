using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// The field in each drop point. It draws in any piece that touches it, other than one the grapple holds, until the
/// piece's centre of mass is inside, where the survey counts it, and slows what drifts in until it comes to rest.
/// </summary>
public sealed record CatchField
{
    /// <summary>How hard the field draws in a piece whose centre of mass is still outside, in m/s^2.</summary>
    public required float Pull { get; init; }

    /// <summary>How fast the field takes a piece's speed away, as a share per second.</summary>
    public required float LinearDamp { get; init; }

    /// <summary>How fast the field takes a piece's spin away, as a share per second.</summary>
    public required float AngularDamp { get; init; }

    /// <summary>
    /// The acceleration on a piece that touches the field around <paramref name="box"/>, with its centre of mass at
    /// <paramref name="center"/>: toward the box's centre while the piece is outside, and none once it is in.
    /// </summary>
    public Vector3 PullOn(Box box, Vector3 center) =>
        // ASSUMPTION: a piece that touches a drop point belongs in it, so the field draws it in.
        box.Contains(center) ? Vector3.Zero : Vector3.Normalize(box.Center - center) * this.Pull;

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("catch.pull", Pull)
            .Concat(TuningChecks.Positive("catch.linear_damp", LinearDamp))
            .Concat(TuningChecks.Positive("catch.angular_damp", AngularDamp));
}
