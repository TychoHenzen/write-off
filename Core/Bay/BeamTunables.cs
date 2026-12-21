using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>
/// The jaws: a cluster of tractor beam emitters round the work area, read from <c>Data/beams.json</c>. Each emitter's
/// beam holds the clamp point still. Together the beams carry every loose piece that drifts out of the work area back
/// to its edge, and brake it in time to stop there rather than swing back through the wreck.
/// </summary>
public sealed record BeamTunables : ITunables
{
    /// <summary>The most the beams change a loose piece's velocity, in m/s^2.</summary>
    public required float Pull { get; init; }

    /// <summary>The fastest the beams carry a loose piece back, in m/s.</summary>
    public required float MaxSpeed { get; init; }

    /// <summary>
    /// How far the work area reaches past the wreck's bounds on every side, in metres. The beams leave a piece inside
    /// it alone, so a piece cut free keeps the drift it had until it leaves the work area.
    /// </summary>
    public required float RestMargin { get; init; }

    /// <summary>Where each emitter stands: its head, and the foot of its arm in the rock.</summary>
    public required IReadOnlyList<EmitterArm> Emitters { get; init; }

    /// <summary>How the beams take in a wreck released in the capture zone.</summary>
    public required DrawTunables Draw { get; init; }

    /// <summary>The work area round <paramref name="wreck"/>, the wreck's bounds as it docked.</summary>
    public Box WorkArea(Box wreck) => new(wreck.Center, wreck.Size + new Vector3(2 * RestMargin));

    /// <summary>
    /// Where each emitter's beam meets <paramref name="clamp"/>, the clamp point's bounds, at the point nearest
    /// the emitter's head.
    /// </summary>
    public IReadOnlyList<Vector3> HoldPoints(Box clamp) =>
        Emitters.Select(arm => clamp.ClosestPoint(arm.Head)).ToList();

    /// <summary>
    /// The acceleration, in m/s^2, the beams give a loose piece that moves as <paramref name="piece"/> says, for the
    /// next <paramref name="deltaSeconds"/>. Inside <paramref name="workArea"/> there is none. Outside it, the beams
    /// turn the piece's velocity toward one straight back to the area's edge, by at most <see cref="Pull"/>.
    /// </summary>
    public Vector3 PushOn(Box workArea, PieceMotion piece, float deltaSeconds)
    {
        if (workArea.Contains(piece.Center))
        {
            return Vector3.Zero;
        }

        var back = workArea.ClosestPoint(piece.Center) - piece.Center;
        var distance = back.Length();
        var change = (back * (ReturnSpeed(distance) / distance)) - piece.Velocity;
        return change.Length() > Pull * deltaSeconds ? Vector3.Normalize(change) * Pull : change / deltaSeconds;
    }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("pull", Pull)
            .Concat(TuningChecks.Positive("max_speed", MaxSpeed))
            .Concat(TuningChecks.Positive("rest_margin", RestMargin))
            .Concat(Emitters.Count > 0 ? [] : ["emitters must list at least one emitter"])
            .Concat(Emitters.SelectMany((arm, index) => arm.Problems($"emitters[{index}]")))
            .Concat(Draw.Problems("draw"));

    // Braking at half the pull from this speed stops a piece at the edge, which leaves the other half to turn it.
    private float ReturnSpeed(float distance) => MathF.Min(MaxSpeed, MathF.Sqrt(Pull * distance));
}
