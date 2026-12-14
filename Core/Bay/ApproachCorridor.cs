using System.Numerics;

namespace WriteOff.Core.Bay;

/// <summary>
/// The approach corridor in front of the bay: two rails of guide lights that run out from the capture zone the way the
/// ring lies, so a pilot who flies home between them comes to the zone. Part of <c>Data/bay.json</c>.
/// </summary>
public sealed record ApproachCorridor
{
    /// <summary>The way the corridor runs out from the capture zone, toward the ring. Only its way counts.</summary>
    public Vector3 Direction { get; init; }

    /// <summary>How far the first pair of lights stands from the capture zone's center, in metres.</summary>
    public float Start { get; init; }

    /// <summary>How far apart the pairs of lights stand along the corridor, in metres.</summary>
    public float Spacing { get; init; }

    /// <summary>How many pairs of lights there are.</summary>
    public int Pairs { get; init; }

    /// <summary>How far apart the two rails stand, in metres.</summary>
    public float Width { get; init; }
}
