using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// Where a slice will run across a plate's face, from edge to edge, in metres in the ship's frame. <see cref="Facing"/>
/// is the unit direction out of that face, so a mark can lie flat on it.
/// </summary>
public sealed record SliceLine(Vector3 From, Vector3 To, Vector3 Facing)
{
    /// <summary>The line of <paramref name="cut"/> on the face of the plate toward <paramref name="aimed"/>.</summary>
    internal static SliceLine On(PlateCut cut, Vector3 aimed)
    {
        var half = cut.Halves.Front;
        var depth = half.FaceDepthToward(aimed);
        // The half's two corners nearest the cut's line are the ones on it.
        var ends = half.Outline.Corners
            .OrderBy(corner => MathF.Abs(cut.Halves.Line.Depth(corner)))
            .Take(2)
            .Select(corner => half.At(corner, depth))
            .ToList();
        return new SliceLine(ends[0], ends[1], half.Normal * MathF.Sign(depth));
    }
}
