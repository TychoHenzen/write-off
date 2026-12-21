using System.Numerics;

namespace WriteOff.Core.Saves;

/// <summary>A body's place in its parent's frame, how it moves, in metres and radians per second.</summary>
public sealed record SavedBody
{
    public required Vector3 Position { get; init; }

    public required Quaternion Rotation { get; init; }

    public required Vector3 Linear { get; init; }

    public required Vector3 Angular { get; init; }

    /// <summary>Whether the engine had put the body to sleep.</summary>
    public required bool Asleep { get; init; }
}
