using System.Numerics;

namespace WriteOff.Core.Shuttle;

/// <summary>The flight the shuttle makes in to a wreck for a close pass.</summary>
public sealed class ClosePassFlight
{
    private readonly ShuttleTunables _tunables;

    public ClosePassFlight(ShuttleTunables tunables) => _tunables = tunables;

    /// <summary>
    /// Where the shuttle makes its pass: on the line from the wreck's middle out to the shuttle, at the standoff
    /// distance, so it flies straight in from the side it is on and never through the wreck.
    /// </summary>
    public Vector3 PassPoint(Vector3 shuttle, Vector3 wreck)
    {
        var away = shuttle - wreck;
        var direction = away.LengthSquared() > 0 ? Vector3.Normalize(away) : Vector3.UnitZ;
        return wreck + (direction * _tunables.Standoff);
    }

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
}
