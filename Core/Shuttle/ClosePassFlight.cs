using System.Numerics;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Shuttle;

/// <summary>The flight the shuttle makes in to a wreck for a close pass.</summary>
public sealed class ClosePassFlight
{
    private readonly ShuttleTunables _tunables;

    public ClosePassFlight(ShuttleTunables tunables) => _tunables = tunables;

    /// <summary>
    /// The pass of the wreck whose middle is at <paramref name="wreck"/>: the shuttle flies itself in only from within
    /// the approach reach, so the player flies the way out to the ring.
    /// </summary>
    public PassApproach Approach(Vector3 shuttle, Vector3 wreck) =>
        Vector3.Distance(shuttle, wreck) <= _tunables.ApproachReach
            ? new PassApproach(PassPoint(shuttle, wreck, _tunables.Standoff), "Flying in to pass the wreck")
            : new PassApproach(
                null,
                Wording.Invariant($"Fly within {_tunables.ApproachReach:0} m of the wreck to make a close pass"));

    /// <summary>
    /// The shuttle's place one tick of <paramref name="deltaSeconds"/> on, flying to <paramref name="passPoint"/> at
    /// the approach speed and stopping on it.
    /// </summary>
    public Vector3 Step(Vector3 shuttle, Vector3 passPoint, float deltaSeconds)
    {
        var left = passPoint - shuttle;
        var reach = _tunables.ApproachSpeed * deltaSeconds;
        return left.Length() <= reach ? passPoint : shuttle + (Vector3.Normalize(left) * reach);
    }

    // The pass point lies on the line from the wreck's middle out to the shuttle, at the standoff distance, so the
    // shuttle flies straight in from the side it is on and never through the wreck.
    private static Vector3 PassPoint(Vector3 shuttle, Vector3 wreck, float standoff)
    {
        var away = shuttle - wreck;
        var direction = away.LengthSquared() > 0 ? Vector3.Normalize(away) : Vector3.UnitZ;
        return wreck + (direction * standoff);
    }
}
