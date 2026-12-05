using System.Numerics;

namespace WriteOff.Core.Bay;

/// <summary>
/// Where one tractor beam emitter stands: its head, and the foot of the arm that holds the head out from the rock,
/// both in metres in the bay's frame.
/// </summary>
public sealed record EmitterArm
{
    public required Vector3 Head { get; init; }

    public required Vector3 Foot { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        Head == Foot ? [$"{name} has its foot on its head, so it has no arm"] : [];
}
