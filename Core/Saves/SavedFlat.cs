using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Saves;

/// <summary>
/// A part a hit crushed, and the transform that draws it flat: the three columns of its basis and its origin.
/// </summary>
public sealed record SavedFlat
{
    public required PartId Part { get; init; }

    public required Vector3 X { get; init; }

    public required Vector3 Y { get; init; }

    public required Vector3 Z { get; init; }

    public required Vector3 Origin { get; init; }
}
