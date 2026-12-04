using System.Numerics;
using System.Text.Json.Serialization;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>The tractor beams' push on a loose piece of the wreck, read from <c>Data/beams.json</c>.</summary>
public sealed record TractorPush : ITunables
{
    /// <summary>How hard the beams push, in m/s^2.</summary>
    public required float Pull { get; init; }

    /// <summary>How near the keel's line the beams leave a piece alone, in metres.</summary>
    public float RestRadius { get; init; }

    /// <summary>How far from the keel's line the beams reach, in metres. The data file must give it.</summary>
    [JsonRequired]
    public float Reach { get; init; } = float.PositiveInfinity;

    /// <summary>The speed toward the centre from which the beams push no more, in m/s. The data file must give it.</summary>
    [JsonRequired]
    public float MaxSpeed { get; init; } = 1;

    /// <summary>
    /// The loose pieces the beams push: each of <paramref name="awake"/> but those in <paramref name="caught"/>, where a
    /// drop point's field decides where they go.
    /// </summary>
    public static IEnumerable<T> InReach<T>(IEnumerable<T> awake, IEnumerable<T> caught) => awake.Except(caught);

    /// <summary>
    /// The acceleration, in m/s^2, on a loose piece at <paramref name="position"/> that moves at
    /// <paramref name="velocity"/>: toward <paramref name="centre"/>, or none within <see cref="RestRadius"/> of the
    /// keel's line through it, beyond <see cref="Reach"/> of that line, or while the piece moves toward the centre at
    /// <see cref="MaxSpeed"/> or faster.
    /// </summary>
    public Vector3 PushOn(Vector3 centre, Vector3 position, Vector3 velocity)
    {
        var outward = position - centre;
        var inward = -Vector3.Normalize(outward);
        var pushed = BetweenRestAndReach(outward) && Vector3.Dot(velocity, inward) < MaxSpeed;
        return pushed ? inward * Pull : Vector3.Zero;
    }

    // Whether a piece offset by outward from the centre lies beyond RestRadius of the keel's line and within Reach of it.
    private bool BetweenRestAndReach(Vector3 outward)
    {
        // ASSUMPTION: the keel runs along Z, as the hauler's does, so a piece's distance from its line leaves out Z.
        var fromKeel = new Vector2(outward.X, outward.Y).Length();
        return fromKeel > RestRadius && fromKeel <= Reach;
    }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("pull", Pull)
            .Concat(TuningChecks.Positive("rest_radius", RestRadius))
            .Concat(TuningChecks.Positive("reach", Reach))
            .Concat(TuningChecks.Positive("max_speed", MaxSpeed));
}
