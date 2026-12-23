using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Where a breaker goes: its box, the power cable it clips to, the wall it bolts to, and where its label is painted.
/// </summary>
internal sealed record BreakerSite
{
    public required Box Box { get; init; }

    public required string Cable { get; init; }

    public required string Wall { get; init; }

    public required Vector3 LabelAt { get; init; }

    public required SignFacing LabelFacing { get; init; }

    /// <summary>Which way the breaker's lever and panel look, or null for into the room.</summary>
    public PartFront? Front { get; init; }
}
