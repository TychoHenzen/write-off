using System.Numerics;

namespace WriteOff.Core.Bay;

/// <summary>The tractor beams' push on a loose piece of the wreck.</summary>
public sealed record TractorPush
{
    /// <summary>How hard the beams push, in m/s^2.</summary>
    public required float Pull { get; init; }

    /// <summary>
    /// The acceleration, in m/s^2, on a loose piece at <paramref name="position"/> that moves at
    /// <paramref name="velocity"/>: toward <paramref name="centre"/>.
    /// </summary>
    public Vector3 PushOn(Vector3 centre, Vector3 position, Vector3 velocity) =>
        Vector3.Normalize(centre - position) * Pull;
}
